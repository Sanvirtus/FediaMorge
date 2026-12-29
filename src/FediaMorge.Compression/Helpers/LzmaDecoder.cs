// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using static FediaMorge.Compression.Helpers.LzmaConstants;

namespace FediaMorge.Compression.Helpers;

/// <summary>
///     Decodes LZMA symbols into an output window, written from the LZMA specification. Decoding can stop after any
///     number of bytes and resume later; a match cut short is finished on the next call.
/// </summary>
internal sealed class LzmaDecoder
{
    private readonly LzmaProbabilities _model = new();
    private int _pendingLength;
    private LzmaProperties _properties = LzmaProperties.Default;
    private uint _rep0;
    private uint _rep1;
    private uint _rep2;
    private uint _rep3;
    private int _state;

    /// <summary>Uses new lc/lp/pb (the probabilities must be reset afterwards).</summary>
    public void SetProperties(LzmaProperties properties)
    {
        _properties = properties;
    }

    /// <summary>Starts over with fresh probabilities, state and distances.</summary>
    public void ResetState()
    {
        _model.Reset(_properties.LiteralContextBits + _properties.LiteralPositionBits);
        _state = 0;
        _rep0 = _rep1 = _rep2 = _rep3 = 0;
        _pendingLength = 0;
    }

    /// <summary>
    ///     Decodes until <paramref name="byteCount" /> more bytes are in <paramref name="window" />. Returns true when the
    ///     end marker was found first (only valid when the stream may have one).
    /// </summary>
    public bool Decode(RangeDecoder decoder, LzmaOutputWindow window, int byteCount)
    {
        var target = window.TotalPosition + byteCount;
        CopyPending(window, target);
        var positionMask = (1 << _properties.PositionBits) - 1;
        while (window.TotalPosition < target)
        {
            var positionState = (int)window.TotalPosition & positionMask;
            if (decoder.DecodeBit(_model.IsMatch, (_state << PositionBitsMax) + positionState) == 0)
            {
                DecodeLiteral(decoder, window);
                continue;
            }

            int length;
            if (decoder.DecodeBit(_model.IsRepeat, _state) != 0)
            {
                if (window.TotalPosition == 0) throw Damaged();
                length = DecodeRepeat(decoder, window, positionState);
                if (length == 0) continue;
            }
            else
            {
                length = DecodeMatch(decoder, positionState);
                if (_rep0 == EndMarkerDistance) return true;
                if (!window.IsValidDistance(_rep0)) throw Damaged();
            }

            _pendingLength = length;
            CopyPending(window, target);
        }

        return false;
    }

    private void CopyPending(LzmaOutputWindow window, long target)
    {
        if (_pendingLength == 0) return;
        var count = (int)Math.Min(_pendingLength, target - window.TotalPosition);
        window.CopyMatch(_rep0, count);
        _pendingLength -= count;
    }

    private void DecodeLiteral(RangeDecoder decoder, LzmaOutputWindow window)
    {
        var previousByte = window.TotalPosition == 0 ? 0 : window.GetByte(0);
        var literalPositionMask = (1 << _properties.LiteralPositionBits) - 1;
        var context = (((int)window.TotalPosition & literalPositionMask) << _properties.LiteralContextBits)
                      + (previousByte >> (BitsPerByte - _properties.LiteralContextBits));
        var offset = LiteralCoderSize * context;
        var probabilities = _model.Literal;
        var symbol = 1;
        if (_state >= FirstStateAfterMatch)
        {
            int matchByte = window.GetByte(_rep0);
            do
            {
                var matchBit = (matchByte >> (BitsPerByte - 1)) & 1;
                matchByte <<= 1;
                var bit = decoder.DecodeBit(probabilities, offset + ((1 + matchBit) << BitsPerByte) + symbol);
                symbol = (symbol << 1) | bit;
                if (bit != matchBit) break;
            } while (symbol < ByteSymbols);
        }

        while (symbol < ByteSymbols) symbol = (symbol << 1) | decoder.DecodeBit(probabilities, offset + symbol);
        window.PutByte((byte)symbol);
        _state = NextAfterLiteral(_state);
    }

    /// <summary>Decodes a repeated distance; returns the match length, or 0 for a one-byte short repeat (already written).</summary>
    private int DecodeRepeat(RangeDecoder decoder, LzmaOutputWindow window, int positionState)
    {
        if (decoder.DecodeBit(_model.IsRepeatG0, _state) == 0)
        {
            if (decoder.DecodeBit(_model.IsRepeat0Long, (_state << PositionBitsMax) + positionState) == 0)
            {
                _state = NextAfterShortRepeat(_state);
                window.PutByte(window.GetByte(_rep0));
                return 0;
            }
        }
        else
        {
            uint distance;
            if (decoder.DecodeBit(_model.IsRepeatG1, _state) == 0) distance = _rep1;
            else
            {
                if (decoder.DecodeBit(_model.IsRepeatG2, _state) == 0) distance = _rep2;
                else
                {
                    distance = _rep3;
                    _rep3 = _rep2;
                }

                _rep2 = _rep1;
            }

            _rep1 = _rep0;
            _rep0 = distance;
        }

        _state = NextAfterRepeat(_state);
        return MatchLengthMin + _model.RepeatLength.Decode(decoder, positionState);
    }

    private int DecodeMatch(RangeDecoder decoder, int positionState)
    {
        _rep3 = _rep2;
        _rep2 = _rep1;
        _rep1 = _rep0;
        var lengthSymbol = _model.Length.Decode(decoder, positionState);
        _state = NextAfterMatch(_state);
        _rep0 = DecodeDistance(decoder, lengthSymbol);
        return MatchLengthMin + lengthSymbol;
    }

    private uint DecodeDistance(RangeDecoder decoder, int lengthSymbol)
    {
        var slot = decoder.DecodeTree(_model.DistanceSlot, LengthToDistanceState(lengthSymbol) << DistanceSlotBits,
            DistanceSlotBits);
        if (slot < StartDistanceModel) return (uint)slot;
        var directBits = (slot >> 1) - 1;
        var distance = (uint)(2 | (slot & 1)) << directBits;
        if (slot < EndDistanceModel)
            return distance + (uint)decoder.DecodeReverseTree(_model.DistanceSpecial, (int)distance - slot, directBits);
        distance += decoder.DecodeDirectBits(directBits - AlignBits) << AlignBits;
        return distance + (uint)decoder.DecodeReverseTree(_model.Align, 0, AlignBits);
    }

    private static InvalidDataException Damaged()
    {
        return new InvalidDataException("The compressed data is damaged.");
    }
}
