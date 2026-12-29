// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Numerics;
using static FediaMorge.Compression.Helpers.LzmaBitPrices;
using static FediaMorge.Compression.Helpers.LzmaConstants;

namespace FediaMorge.Compression.Helpers;

/// <summary>
///     What each kind of LZMA symbol would cost right now, from the encoder's current probabilities. Length and
///     distance prices are cached in tables and refreshed after a number of matches, as recomputing them per use
///     would cost more than the parsing itself.
/// </summary>
internal sealed class LzmaPriceModel(LzmaProbabilities model, LzmaProperties properties)
{
    private const int RefreshInterval = 128;
    private readonly int[] _alignPrices = new int[AlignSize];
    private readonly int[] _distancePrices = new int[LengthToDistanceStates * FullDistances];

    private readonly int[] _lengthPrices = new int[PositionStatesMax * LengthSymbols];
    private readonly int[] _repeatLengthPrices = new int[PositionStatesMax * LengthSymbols];
    private readonly int[] _slotPrices = new int[LengthToDistanceStates * DistanceSlots];
    private int _distanceCountdown;
    private int _lengthCountdown;

    /// <summary>Recomputes every cached table (after a reset).</summary>
    public void Refresh()
    {
        RefreshLengths();
        RefreshDistances();
    }

    /// <summary>Called after each coded length; refreshes the length tables now and then.</summary>
    public void OnLengthCoded()
    {
        if (--_lengthCountdown <= 0) RefreshLengths();
    }

    /// <summary>Called after each coded distance; refreshes the distance tables now and then.</summary>
    public void OnDistanceCoded()
    {
        if (--_distanceCountdown <= 0) RefreshDistances();
    }

    public int IsMatchPrice(int state, int positionState, int bit)
    {
        return Price(model.IsMatch[(state << PositionBitsMax) + positionState], bit);
    }

    /// <summary>A one-byte copy from the latest distance.</summary>
    public int ShortRepeatPrice(int state, int positionState)
    {
        return IsMatchPrice(state, positionState, 1) + PriceOfOne(model.IsRepeat[state]) +
               PriceOfZero(model.IsRepeatG0[state])
               + PriceOfZero(model.IsRepeat0Long[(state << PositionBitsMax) + positionState]);
    }

    /// <summary>Everything before the length of a repeat of distance <paramref name="index" />.</summary>
    public int RepeatPrefixPrice(int index, int state, int positionState)
    {
        var price = IsMatchPrice(state, positionState, 1) + PriceOfOne(model.IsRepeat[state]);
        if (index == 0)
        {
            return price + PriceOfZero(model.IsRepeatG0[state]) +
                   PriceOfOne(model.IsRepeat0Long[(state << PositionBitsMax) + positionState]);
        }

        price += PriceOfOne(model.IsRepeatG0[state]);
        if (index == 1) return price + PriceOfZero(model.IsRepeatG1[state]);
        return price + PriceOfOne(model.IsRepeatG1[state]) + Price(model.IsRepeatG2[state], index - 2);
    }

    /// <summary>Everything before the length of a match at a new distance.</summary>
    public int MatchPrefixPrice(int state, int positionState)
    {
        return IsMatchPrice(state, positionState, 1) + PriceOfZero(model.IsRepeat[state]);
    }

    public int LengthPrice(int positionState, int lengthSymbol)
    {
        return _lengthPrices[positionState * LengthSymbols + lengthSymbol];
    }

    public int RepeatLengthPrice(int positionState, int lengthSymbol)
    {
        return _repeatLengthPrices[positionState * LengthSymbols + lengthSymbol];
    }

    /// <summary>
    ///     The price of a zero-based <paramref name="distance" /> for a match of length symbol
    ///     <paramref name="lengthSymbol" />.
    /// </summary>
    public int DistancePrice(uint distance, int lengthSymbol)
    {
        var lengthState = LengthToDistanceState(lengthSymbol);
        if (distance < FullDistances) return _distancePrices[lengthState * FullDistances + (int)distance];
        return _slotPrices[lengthState * DistanceSlots + DistanceSlot(distance)] + _alignPrices[distance & AlignMask];
    }

    /// <summary>The price of coding the byte <paramref name="symbol" /> as a literal.</summary>
    public int LiteralPrice(int state, long position, byte previousByte, byte matchByte, byte symbol)
    {
        var literalPositionMask = (1 << properties.LiteralPositionBits) - 1;
        var context = (((int)position & literalPositionMask) << properties.LiteralContextBits)
                      + (previousByte >> (BitsPerByte - properties.LiteralContextBits));
        var offset = LiteralCoderSize * context;
        if (state < FirstStateAfterMatch) return TreePrice(model.Literal, offset, BitsPerByte, symbol);

        var price = 0;
        var node = 1;
        var matched = true;
        for (var bit = BitsPerByte - 1; bit >= 0; bit--)
        {
            var value = (symbol >> bit) & 1;
            if (matched)
            {
                var matchBit = (matchByte >> bit) & 1;
                price += Price(model.Literal[offset + ((1 + matchBit) << BitsPerByte) + node], value);
                matched = matchBit == value;
            }
            else price += Price(model.Literal[offset + node], value);

            node = (node << 1) | value;
        }

        return price;
    }

    /// <summary>The slot of a zero-based distance: 0–3 as is, then two slots per power of two.</summary>
    public static int DistanceSlot(uint distance)
    {
        if (distance < StartDistanceModel) return (int)distance;
        var highBit = BitOperations.Log2(distance);
        return (highBit << 1) | (int)((distance >> (highBit - 1)) & 1);
    }

    private void RefreshLengths()
    {
        var positionStates = 1 << properties.PositionBits;
        for (var positionState = 0; positionState < positionStates; positionState++)
        {
            FillLengthPrices(model.Length, positionState, _lengthPrices);
            FillLengthPrices(model.RepeatLength, positionState, _repeatLengthPrices);
        }

        _lengthCountdown = RefreshInterval;
    }

    private static void FillLengthPrices(LzmaLengthModel length, int positionState, int[] prices)
    {
        var probabilities = length.Probabilities;
        var lowChoice = PriceOfZero(probabilities[LzmaLengthModel.ChoiceIndex]);
        var midChoice = PriceOfOne(probabilities[LzmaLengthModel.ChoiceIndex]) +
                        PriceOfZero(probabilities[LzmaLengthModel.Choice2Index]);
        var highChoice = PriceOfOne(probabilities[LzmaLengthModel.ChoiceIndex]) +
                         PriceOfOne(probabilities[LzmaLengthModel.Choice2Index]);
        var start = positionState * LengthSymbols;
        for (var symbol = 0; symbol < LengthSymbols; symbol++)
        {
            prices[start + symbol] = symbol < LengthLowSymbols
                ? lowChoice + TreePrice(probabilities, LzmaLengthModel.LowOffset + positionState * LengthLowSymbols,
                    LengthLowBits, symbol)
                : symbol < LengthLowSymbols + LengthMidSymbols
                    ? midChoice + TreePrice(probabilities, LzmaLengthModel.MidOffset + positionState * LengthMidSymbols,
                        LengthMidBits, symbol - LengthLowSymbols)
                    : highChoice + TreePrice(probabilities, LzmaLengthModel.HighOffset, LengthHighBits,
                        symbol - LengthLowSymbols - LengthMidSymbols);
        }
    }

    private void RefreshDistances()
    {
        for (var lengthState = 0; lengthState < LengthToDistanceStates; lengthState++)
        {
            for (var slot = 0; slot < DistanceSlots; slot++)
            {
                var directBits = slot >= EndDistanceModel ? (slot >> 1) - 1 - AlignBits : 0;
                _slotPrices[lengthState * DistanceSlots + slot] =
                    TreePrice(model.DistanceSlot, lengthState << DistanceSlotBits, DistanceSlotBits, slot) +
                    directBits * DirectBitPrice;
            }

            for (uint distance = 0; distance < FullDistances; distance++)
            {
                var slot = DistanceSlot(distance);
                var price = _slotPrices[lengthState * DistanceSlots + slot];
                if (slot >= StartDistanceModel)
                {
                    var footerBits = (slot >> 1) - 1;
                    var slotBase = (2u | ((uint)slot & 1)) << footerBits;
                    price += ReverseTreePrice(model.DistanceSpecial, (int)slotBase - slot, footerBits,
                        (int)(distance - slotBase));
                }

                _distancePrices[lengthState * FullDistances + (int)distance] = price;
            }
        }

        for (var symbol = 0; symbol < AlignSize; symbol++)
            _alignPrices[symbol] = ReverseTreePrice(model.Align, 0, AlignBits, symbol);
        _distanceCountdown = RefreshInterval;
    }
}
