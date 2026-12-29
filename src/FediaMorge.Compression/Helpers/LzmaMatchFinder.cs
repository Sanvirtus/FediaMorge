// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Buffers.Binary;
using System.Numerics;

namespace FediaMorge.Compression.Helpers;

/// <summary>
///     Finds earlier occurrences of the bytes at a position: a sliding window over the input with, per four-byte hash,
///     a binary search tree of earlier positions ordered by the bytes that follow them (newest at the root), plus
///     "last seen" tables for two and three bytes so short, close matches are found too.
/// </summary>
/// <remarks>
///     Searching the tree for a position also inserts it as the new root, so the walk that finds matches keeps the tree
///     sorted. A deep search stays fast because every step halves what is left instead of trying candidates one by one.
///     Positions are absolute (counted from the start of the stream); the tables store them relative to a base that is
///     moved forward now and then, so gigabytes of input fit in 32-bit entries (0 means empty).
/// </remarks>
internal sealed class LzmaMatchFinder
{
    public const int Lookahead = 1 << 13;
    private const int MinimumHashBytes = 4;
    private const int Hash2Size = 1 << 16;
    private const int Hash2Mask = Hash2Size - 1;
    private const int Hash3Bits = 16;
    private const uint Hash3Mask = 0x00FFFFFF;
    private const int Hash4BitsMax = 20;
    private const int HashBitsTotal = 32;
    private const uint HashMultiplier = 2654435761u;
    private const int InputBlock = 1 << 22;
    private const long NormalizeLimit = 1L << 30;
    private const int Empty = 0;
    private readonly int _cyclicSize;
    private readonly int _depth;

    private readonly int _dictionarySize;
    private readonly int[] _hash2 = new int[Hash2Size];
    private readonly int[] _hash3 = new int[1 << Hash3Bits];
    private readonly int[] _hash4;
    private readonly int _hash4Shift;
    private readonly int _niceLength;
    private readonly int[] _tree;
    private int _bufferLength;
    private long _insertedUntil;
    private long _tableBase;

    public LzmaMatchFinder(LzmaEncoderSettings settings)
    {
        _dictionarySize = settings.DictionarySize;
        _cyclicSize = _dictionarySize + 1;
        _depth = settings.SearchDepth;
        _niceLength = settings.NiceLength;
        _tree = new int[2 * _cyclicSize];
        var hash4Bits = Math.Min(Hash4BitsMax, BitOperations.Log2((uint)_dictionarySize));
        _hash4 = new int[1 << hash4Bits];
        _hash4Shift = HashBitsTotal - hash4Bits;
        Buffer = new byte[_dictionarySize + InputBlock + Lookahead];
    }

    /// <summary>The window; byte at absolute position p is Buffer[p − <see cref="BufferBase" />].</summary>
    public byte[] Buffer { get; }

    public long BufferBase { get; private set; }

    /// <summary>The absolute position just after the last byte added.</summary>
    public long End => BufferBase + _bufferLength;

    /// <summary>
    ///     Adds input, first dropping history older than the dictionary before <paramref name="encodePosition" /> when the
    ///     window is full. Returns how many bytes fit.
    /// </summary>
    public int Append(ReadOnlySpan<byte> data, long encodePosition)
    {
        if (_bufferLength + data.Length > Buffer.Length)
        {
            var keepFrom = Math.Max(BufferBase, Math.Min(encodePosition, _insertedUntil) - _dictionarySize);
            var drop = (int)(keepFrom - BufferBase);
            Buffer.AsSpan(drop, _bufferLength - drop).CopyTo(Buffer);
            _bufferLength -= drop;
            BufferBase = keepFrom;
        }

        var count = Math.Min(data.Length, Buffer.Length - _bufferLength);
        data[..count].CopyTo(Buffer.AsSpan(_bufferLength));
        _bufferLength += count;
        return count;
    }

    /// <summary>
    ///     Lists matches at <paramref name="position" /> into <paramref name="lengths" />/<paramref name="distances" />, each
    ///     longer than the one before (distances zero-based), and returns their number.
    /// </summary>
    public int FindMatches(long position, int maxLength, int[] lengths, uint[] distances)
    {
        CatchUp(position);
        if (End - position < MinimumHashBytes)
        {
            if (position == _insertedUntil) _insertedUntil++;
            return 0;
        }

        var index = (int)(position - BufferBase);
        var (hash2, hash3, hash4) = Hashes(index);
        var lowest = Math.Max(BufferBase, position - _dictionarySize);
        var count = 0;
        var bestLength = 1;
        AddShortCandidate(Decode(_hash2[hash2]), position, lowest, maxLength, ref bestLength, ref count, lengths,
            distances);
        AddShortCandidate(Decode(_hash3[hash3]), position, lowest, maxLength, ref bestLength, ref count, lengths,
            distances);

        // A position behind the inserted ones (looked at again after a stored chunk) only gets the short candidates:
        // its tree holds newer positions too, which cannot be matched.
        if (position != _insertedUntil) return count;
        var limit = Math.Min(_niceLength, maxLength);
        var search = new LzmaTreeSearch(position, lowest, limit, bestLength, count);
        count = SearchTree(ref search, Decode(_hash4[hash4]), lengths, distances);
        SetHeads(position, hash2, hash3, hash4);
        if (count > 0 && lengths[count - 1] == limit && limit < maxLength)
            lengths[count - 1] = MatchLength(position, distances[count - 1], maxLength);
        return count;
    }

    /// <summary>How many bytes at <paramref name="position" /> repeat those at zero-based <paramref name="distance" /> back.</summary>
    public int MatchLength(long position, uint distance, int maxLength)
    {
        var index = (int)(position - BufferBase);
        return CommonLength(index, index - (int)distance - 1, maxLength);
    }

    /// <summary>Adds every position before <paramref name="position" /> that was not searched to the trees.</summary>
    public void CatchUp(long position)
    {
        while (_insertedUntil < position)
        {
            var available = End - _insertedUntil;
            if (available < MinimumHashBytes)
            {
                _insertedUntil++;
                continue;
            }

            var (hash2, hash3, hash4) = Hashes((int)(_insertedUntil - BufferBase));
            var limit = (int)Math.Min(_niceLength, available);
            var search = new LzmaTreeSearch(_insertedUntil, Math.Max(BufferBase, _insertedUntil - _dictionarySize),
                limit, int.MaxValue, 0);
            SearchTree(ref search, Decode(_hash4[hash4]), [], []);
            SetHeads(_insertedUntil, hash2, hash3, hash4);
        }
    }

    /// <summary>
    ///     Walks the tree from <paramref name="candidate" /> towards the bytes at the search position, recording longer
    ///     matches, and makes the position the new root: the walked path is split into its two subtrees.
    /// </summary>
    private int SearchTree(ref LzmaTreeSearch search, long candidate, int[] lengths, uint[] distances)
    {
        var index = (int)(search.Position - BufferBase);
        var cyclic = (int)(search.Position % _cyclicSize);
        var smallerSlot = 2 * cyclic;
        var largerSlot = smallerSlot + 1;
        int smallerLength = 0, largerLength = 0;
        for (var steps = _depth; steps > 0 && candidate >= search.Lowest; steps--)
        {
            var delta = search.Position - candidate;
            var pair = PairOf(cyclic, delta);
            var candidateIndex = (int)(candidate - BufferBase);
            var length = Math.Min(smallerLength, largerLength);
            if (Buffer[candidateIndex + length] == Buffer[index + length])
            {
                length += CommonLength(index + length, candidateIndex + length, search.Limit - length);
                if (length > search.BestLength)
                {
                    search.BestLength = length;
                    lengths[search.Count] = length;
                    distances[search.Count++] = (uint)(delta - 1);
                }

                if (length == search.Limit)
                {
                    (_tree[smallerSlot], _tree[largerSlot]) = (_tree[pair], _tree[pair + 1]);
                    return search.Count;
                }
            }

            var stored = (int)(candidate - _tableBase + 1);
            if (Buffer[candidateIndex + length] < Buffer[index + length])
            {
                _tree[smallerSlot] = stored;
                smallerSlot = pair + 1;
                smallerLength = length;
                candidate = Decode(_tree[smallerSlot]);
            }
            else
            {
                _tree[largerSlot] = stored;
                largerSlot = pair;
                largerLength = length;
                candidate = Decode(_tree[largerSlot]);
            }
        }

        _tree[smallerSlot] = _tree[largerSlot] = Empty;
        return search.Count;
    }

    /// <summary>
    ///     The first of the two child slots of the node <paramref name="delta" /> positions before slot
    ///     <paramref name="cyclic" />.
    /// </summary>
    private int PairOf(int cyclic, long delta)
    {
        var candidateCyclic = cyclic - (int)delta;
        return 2 * (candidateCyclic < 0 ? candidateCyclic + _cyclicSize : candidateCyclic);
    }

    /// <summary>Adds the latest position with the same first two or three bytes when it gives a longer match.</summary>
    private void AddShortCandidate(long candidate, long position, long lowest, int maxLength, ref int bestLength,
        ref int count,
        int[] lengths, uint[] distances)
    {
        if (candidate < lowest || candidate >= position) return;
        var index = (int)(position - BufferBase);
        var length = CommonLength(index, (int)(candidate - BufferBase), maxLength);
        if (length <= bestLength) return;
        bestLength = length;
        lengths[count] = length;
        distances[count++] = (uint)(position - candidate - 1);
    }

    private (int Hash2, int Hash3, int Hash4) Hashes(int index)
    {
        var value = BinaryPrimitives.ReadUInt32LittleEndian(Buffer.AsSpan(index));
        return ((int)(value & Hash2Mask), (int)(((value & Hash3Mask) * HashMultiplier) >> (HashBitsTotal - Hash3Bits)),
            (int)((value * HashMultiplier) >> _hash4Shift));
    }

    private void SetHeads(long position, int hash2, int hash3, int hash4)
    {
        if (position - _tableBase >= NormalizeLimit) Normalize(position);
        var stored = (int)(position - _tableBase + 1);
        _hash4[hash4] = stored;
        _hash3[hash3] = stored;
        _hash2[hash2] = stored;
        _insertedUntil = position + 1;
    }

    private int CommonLength(int index, int candidateIndex, int maxLength)
    {
        return Buffer.AsSpan(index, maxLength).CommonPrefixLength(Buffer.AsSpan(candidateIndex, maxLength));
    }

    private long Decode(int stored)
    {
        return stored == Empty ? long.MinValue : _tableBase + stored - 1;
    }

    /// <summary>Moves the table base forward, forgetting positions beyond the dictionary.</summary>
    private void Normalize(long position)
    {
        var newBase = position - _dictionarySize - 1;
        var shift = (int)(newBase - _tableBase);
        foreach (var table in new[] { _tree, _hash2, _hash3, _hash4 })
        {
            for (var slot = 0; slot < table.Length; slot++)
                table[slot] = table[slot] > shift ? table[slot] - shift : Empty;
        }

        _tableBase = newBase;
    }
}
