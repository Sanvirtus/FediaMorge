// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using static FediaMorge.Compression.Helpers.LzmaConstants;

namespace FediaMorge.Compression.Helpers;

/// <summary>
///     The LZMA range decoder: turns the compressed bytes back into bits, each decoded with an adaptive probability.
///     It reads either a block already in memory (an LZMA2 chunk) or a stream (plain LZMA).
/// </summary>
internal sealed class RangeDecoder
{
    private const int StreamBufferSize = 1 << 16;

    private byte[] _buffer = [];
    private uint _code;
    private int _limit;
    private int _position;
    private uint _range;
    private Stream? _source;

    /// <summary>True when the code ended at zero, as it does after a complete, undamaged block.</summary>
    public bool IsFinishedOk => _code == 0;

    /// <summary>Starts decoding the block <paramref name="buffer" />[<paramref name="offset" />..+<paramref name="count" />].</summary>
    public void Initialize(byte[] buffer, int offset, int count)
    {
        _buffer = buffer;
        _position = offset;
        _limit = offset + count;
        _source = null;
        Start();
    }

    /// <summary>Starts decoding bytes read from <paramref name="source" /> as needed.</summary>
    public void Initialize(Stream source)
    {
        _buffer = new byte[StreamBufferSize];
        _position = 0;
        _limit = 0;
        _source = source;
        Start();
    }

    /// <summary>Decodes one bit with the probability at <paramref name="probabilities" />[<paramref name="index" />].</summary>
    public int DecodeBit(ushort[] probabilities, int index)
    {
        var probability = probabilities[index];
        var bound = (_range >> ProbabilityBits) * probability;
        int bit;
        if (_code < bound)
        {
            _range = bound;
            probabilities[index] = (ushort)(probability + ((ProbabilityOne - probability) >> AdaptationShift));
            bit = 0;
        }
        else
        {
            _code -= bound;
            _range -= bound;
            probabilities[index] = (ushort)(probability - (probability >> AdaptationShift));
            bit = 1;
        }

        if (_range < RangeTop) Normalize();
        return bit;
    }

    /// <summary>Decodes <paramref name="count" /> bits that each have probability one half.</summary>
    public uint DecodeDirectBits(int count)
    {
        uint result = 0;
        for (var remaining = count; remaining > 0; remaining--)
        {
            _range >>= 1;
            var bit = _code >= _range ? 1u : 0u;
            if (bit != 0) _code -= _range;
            result = (result << 1) | bit;
            if (_range < RangeTop) Normalize();
        }

        return result;
    }

    /// <summary>Decodes a <paramref name="bitCount" />-bit symbol with a binary tree of probabilities, high bit first.</summary>
    public int DecodeTree(ushort[] probabilities, int offset, int bitCount)
    {
        var node = 1;
        for (var bit = 0; bit < bitCount; bit++) node = (node << 1) | DecodeBit(probabilities, offset + node);
        return node - (1 << bitCount);
    }

    /// <summary>Decodes a <paramref name="bitCount" />-bit symbol with a binary tree, low bit first.</summary>
    public int DecodeReverseTree(ushort[] probabilities, int offset, int bitCount)
    {
        var node = 1;
        var symbol = 0;
        for (var bit = 0; bit < bitCount; bit++)
        {
            var value = DecodeBit(probabilities, offset + node);
            node = (node << 1) | value;
            symbol |= value << bit;
        }

        return symbol;
    }

    private void Start()
    {
        _range = uint.MaxValue;
        if (ReadByte() != 0) throw new InvalidDataException("The compressed data is damaged (bad range coder start).");
        _code = 0;
        for (var index = 1; index < RangeCoderInitBytes; index++) _code = (_code << BitsPerByte) | ReadByte();
        if (_code == _range) throw new InvalidDataException("The compressed data is damaged (bad range coder start).");
    }

    private void Normalize()
    {
        _range <<= BitsPerByte;
        _code = (_code << BitsPerByte) | ReadByte();
    }

    private byte ReadByte()
    {
        if (_position == _limit) Refill();
        return _buffer[_position++];
    }

    private void Refill()
    {
        _limit = _source?.Read(_buffer, 0, _buffer.Length) ?? 0;
        _position = 0;
        if (_limit == 0) throw new InvalidDataException("The compressed data ends too early.");
    }
}
