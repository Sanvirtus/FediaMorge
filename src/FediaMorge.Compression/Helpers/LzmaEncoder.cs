// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using static FediaMorge.Compression.Helpers.LzmaConstants;

namespace FediaMorge.Compression.Helpers;

/// <summary>
///     Writes the decisions of a parser as LZMA symbols, keeping exactly the state the decoder will have: the
///     probabilities, the literal/match history state and the four latest distances.
/// </summary>
internal sealed class LzmaEncoder
{
    private readonly uint[] _repeats = new uint[RepeatCount];

    public LzmaEncoder(LzmaProperties properties)
    {
        Properties = properties;
        Prices = new LzmaPriceModel(Model, properties);
        ResetState();
    }

    public LzmaProperties Properties { get; }

    public LzmaProbabilities Model { get; } = new();

    public LzmaPriceModel Prices { get; }

    public RangeEncoder Range { get; } = new();

    public int State { get; private set; }

    /// <summary>The four latest distances (zero-based), latest first.</summary>
    public ReadOnlySpan<uint> Repeats => _repeats;

    /// <summary>Fresh probabilities, state and distances (an LZMA2 state reset).</summary>
    public void ResetState()
    {
        Model.Reset(Properties.LiteralContextBits + Properties.LiteralPositionBits);
        State = 0;
        Array.Clear(_repeats);
        Prices.Refresh();
    }

    /// <summary>
    ///     Codes <paramref name="decision" /> for the bytes at <paramref name="position" /> (Buffer[
    ///     <paramref name="index" />]).
    /// </summary>
    public void Encode(LzmaDecision decision, byte[] buffer, int index, long position)
    {
        var positionState = (int)position & ((1 << Properties.PositionBits) - 1);
        var isMatchIndex = (State << PositionBitsMax) + positionState;
        if (decision.Kind == LzmaDecisionKind.Literal)
        {
            Range.EncodeBit(Model.IsMatch, isMatchIndex, 0);
            EncodeLiteral(buffer, index, position);
            return;
        }

        Range.EncodeBit(Model.IsMatch, isMatchIndex, 1);
        switch (decision.Kind)
        {
            case LzmaDecisionKind.Match:
                Range.EncodeBit(Model.IsRepeat, State, 0);
                EncodeMatch(decision.Distance, decision.Length, positionState);
                break;
            case LzmaDecisionKind.ShortRepeat:
                Range.EncodeBit(Model.IsRepeat, State, 1);
                Range.EncodeBit(Model.IsRepeatG0, State, 0);
                Range.EncodeBit(Model.IsRepeat0Long, isMatchIndex, 0);
                State = NextAfterShortRepeat(State);
                break;
            default:
                Range.EncodeBit(Model.IsRepeat, State, 1);
                EncodeRepeat((int)decision.Distance, decision.Length, positionState, isMatchIndex);
                break;
        }
    }

    private void EncodeLiteral(byte[] buffer, int index, long position)
    {
        var previousByte = position == 0 ? 0 : buffer[index - 1];
        var literalPositionMask = (1 << Properties.LiteralPositionBits) - 1;
        var context = (((int)position & literalPositionMask) << Properties.LiteralContextBits)
                      + (previousByte >> (BitsPerByte - Properties.LiteralContextBits));
        var offset = LiteralCoderSize * context;
        var symbol = buffer[index];
        if (State < FirstStateAfterMatch) Range.EncodeTree(Model.Literal, offset, BitsPerByte, symbol);
        else EncodeMatchedLiteral(offset, symbol, buffer[index - (int)_repeats[0] - 1]);
        State = NextAfterLiteral(State);
    }

    /// <summary>A literal right after a match is coded relative to the byte the match would have continued with.</summary>
    private void EncodeMatchedLiteral(int offset, byte symbol, byte matchByte)
    {
        var node = 1;
        var matched = true;
        for (var bit = BitsPerByte - 1; bit >= 0; bit--)
        {
            var value = (symbol >> bit) & 1;
            if (matched)
            {
                var matchBit = (matchByte >> bit) & 1;
                Range.EncodeBit(Model.Literal, offset + ((1 + matchBit) << BitsPerByte) + node, value);
                matched = matchBit == value;
            }
            else Range.EncodeBit(Model.Literal, offset + node, value);

            node = (node << 1) | value;
        }
    }

    private void EncodeMatch(uint distance, int length, int positionState)
    {
        var lengthSymbol = length - MatchLengthMin;
        Model.Length.Encode(Range, lengthSymbol, positionState);
        Prices.OnLengthCoded();
        var slot = LzmaPriceModel.DistanceSlot(distance);
        Range.EncodeTree(Model.DistanceSlot, LengthToDistanceState(lengthSymbol) << DistanceSlotBits, DistanceSlotBits,
            slot);
        if (slot >= StartDistanceModel)
        {
            var footerBits = (slot >> 1) - 1;
            var slotBase = (2u | ((uint)slot & 1)) << footerBits;
            var reduced = distance - slotBase;
            if (slot < EndDistanceModel)
                Range.EncodeReverseTree(Model.DistanceSpecial, (int)slotBase - slot, footerBits, (int)reduced);
            else
            {
                Range.EncodeDirectBits(reduced >> AlignBits, footerBits - AlignBits);
                Range.EncodeReverseTree(Model.Align, 0, AlignBits, (int)(reduced & AlignMask));
            }
        }

        Prices.OnDistanceCoded();
        _repeats[3] = _repeats[2];
        _repeats[2] = _repeats[1];
        _repeats[1] = _repeats[0];
        _repeats[0] = distance;
        State = NextAfterMatch(State);
    }

    private void EncodeRepeat(int repeatIndex, int length, int positionState, int isMatchIndex)
    {
        if (repeatIndex == 0)
        {
            Range.EncodeBit(Model.IsRepeatG0, State, 0);
            Range.EncodeBit(Model.IsRepeat0Long, isMatchIndex, 1);
        }
        else
        {
            Range.EncodeBit(Model.IsRepeatG0, State, 1);
            if (repeatIndex == 1) Range.EncodeBit(Model.IsRepeatG1, State, 0);
            else
            {
                Range.EncodeBit(Model.IsRepeatG1, State, 1);
                Range.EncodeBit(Model.IsRepeatG2, State, repeatIndex - 2);
            }

            var distance = _repeats[repeatIndex];
            for (var slot = repeatIndex; slot > 0; slot--) _repeats[slot] = _repeats[slot - 1];
            _repeats[0] = distance;
        }

        Model.RepeatLength.Encode(Range, length - MatchLengthMin, positionState);
        Prices.OnLengthCoded();
        State = NextAfterRepeat(State);
    }
}
