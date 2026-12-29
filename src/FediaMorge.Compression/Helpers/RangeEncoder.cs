// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using static FediaMorge.Compression.Helpers.LzmaConstants;

namespace FediaMorge.Compression.Helpers;

/// <summary>
///     The LZMA range encoder: packs bits, each with an adaptive probability, into bytes. It writes into a growing
///     block in memory so an LZMA2 chunk can be measured (and dropped) before it is written out.
/// </summary>
internal sealed class RangeEncoder
{
    private const int TopByteShift = 24;
    private const int CarryShift = 32;
    private const uint CarryCheck = 0xFF000000u;
    private const int InitialCapacity = 1 << 17;

    private byte[] _buffer = new byte[InitialCapacity];
    private byte _cache;
    private long _cacheSize;
    private int _length;
    private ulong _low;
    private uint _range;

    public RangeEncoder()
    {
        Reset();
    }

    /// <summary>The bytes written so far (valid after <see cref="Flush" />).</summary>
    public ReadOnlySpan<byte> Output => _buffer.AsSpan(0, _length);

    /// <summary>How many bytes the block would take if flushed now.</summary>
    public long PendingSize => _length + _cacheSize + RangeCoderInitBytes - 1;

    /// <summary>Starts a new block.</summary>
    public void Reset()
    {
        _length = 0;
        _low = 0;
        _range = uint.MaxValue;
        _cache = 0;
        _cacheSize = 1;
    }

    /// <summary>
    ///     Encodes <paramref name="bit" /> with the probability at <paramref name="probabilities" />[
    ///     <paramref name="index" />].
    /// </summary>
    public void EncodeBit(ushort[] probabilities, int index, int bit)
    {
        var probability = probabilities[index];
        var bound = (_range >> ProbabilityBits) * probability;
        if (bit == 0)
        {
            _range = bound;
            probabilities[index] = (ushort)(probability + ((ProbabilityOne - probability) >> AdaptationShift));
        }
        else
        {
            _low += bound;
            _range -= bound;
            probabilities[index] = (ushort)(probability - (probability >> AdaptationShift));
        }

        while (_range < RangeTop)
        {
            _range <<= BitsPerByte;
            ShiftLow();
        }
    }

    /// <summary>
    ///     Encodes the low <paramref name="count" /> bits of <paramref name="value" /> at probability one half, high bit
    ///     first.
    /// </summary>
    public void EncodeDirectBits(uint value, int count)
    {
        for (var remaining = count - 1; remaining >= 0; remaining--)
        {
            _range >>= 1;
            if (((value >> remaining) & 1) != 0) _low += _range;
            if (_range >= RangeTop) continue;
            _range <<= BitsPerByte;
            ShiftLow();
        }
    }

    /// <summary>Encodes a <paramref name="bitCount" />-bit symbol with a binary tree, high bit first.</summary>
    public void EncodeTree(ushort[] probabilities, int offset, int bitCount, int symbol)
    {
        var node = 1;
        for (var bit = bitCount - 1; bit >= 0; bit--)
        {
            var value = (symbol >> bit) & 1;
            EncodeBit(probabilities, offset + node, value);
            node = (node << 1) | value;
        }
    }

    /// <summary>Encodes a <paramref name="bitCount" />-bit symbol with a binary tree, low bit first.</summary>
    public void EncodeReverseTree(ushort[] probabilities, int offset, int bitCount, int symbol)
    {
        var node = 1;
        for (var bit = 0; bit < bitCount; bit++)
        {
            var value = (symbol >> bit) & 1;
            EncodeBit(probabilities, offset + node, value);
            node = (node << 1) | value;
        }
    }

    /// <summary>Writes out the remaining state; the block is complete afterwards.</summary>
    public void Flush()
    {
        for (var index = 0; index < RangeCoderInitBytes; index++) ShiftLow();
    }

    /// <summary>Emits the top byte of the low end, holding back 0xFF bytes until a possible carry is known.</summary>
    private void ShiftLow()
    {
        if ((uint)_low < CarryCheck || _low >> CarryShift != 0)
        {
            var carry = (byte)(_low >> CarryShift);
            var pending = _cache;
            do
            {
                WriteByte((byte)(pending + carry));
                pending = byte.MaxValue;
            } while (--_cacheSize != 0);

            _cache = (byte)((uint)_low >> TopByteShift);
        }

        _cacheSize++;
        _low = (uint)_low << BitsPerByte;
    }

    private void WriteByte(byte value)
    {
        if (_length == _buffer.Length) Array.Resize(ref _buffer, _buffer.Length * 2);
        _buffer[_length++] = value;
    }
}
