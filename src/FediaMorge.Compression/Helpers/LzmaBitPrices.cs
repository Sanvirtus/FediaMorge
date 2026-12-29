// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using static FediaMorge.Compression.Helpers.LzmaConstants;

namespace FediaMorge.Compression.Helpers;

/// <summary>
///     What coding a bit costs, in sixteenths of a bit: −log2 of its probability, read from a table indexed by the
///     probability's top seven bits.
/// </summary>
internal static class LzmaBitPrices
{
    /// <summary>Prices are in 1/16 bit.</summary>
    public const int PriceShift = 4;

    /// <summary>A bit at probability one half costs exactly one bit.</summary>
    public const int DirectBitPrice = 1 << PriceShift;

    private const int ReducingBits = 4;
    private const int TableSize = ProbabilityOne >> ReducingBits;

    private static readonly int[] Prices = BuildTable();

    /// <summary>The price of coding <paramref name="bit" /> when the probability of a zero is <paramref name="probability" />.</summary>
    public static int Price(ushort probability, int bit)
    {
        return Prices[(bit == 0 ? probability : ProbabilityOne - probability) >> ReducingBits];
    }

    public static int PriceOfZero(ushort probability)
    {
        return Prices[probability >> ReducingBits];
    }

    public static int PriceOfOne(ushort probability)
    {
        return Prices[(ProbabilityOne - probability) >> ReducingBits];
    }

    /// <summary>The price of a symbol coded with a binary tree, high bit first.</summary>
    public static int TreePrice(ushort[] probabilities, int offset, int bitCount, int symbol)
    {
        var price = 0;
        var node = 1;
        for (var bit = bitCount - 1; bit >= 0; bit--)
        {
            var value = (symbol >> bit) & 1;
            price += Price(probabilities[offset + node], value);
            node = (node << 1) | value;
        }

        return price;
    }

    /// <summary>The price of a symbol coded with a binary tree, low bit first.</summary>
    public static int ReverseTreePrice(ushort[] probabilities, int offset, int bitCount, int symbol)
    {
        var price = 0;
        var node = 1;
        for (var bit = 0; bit < bitCount; bit++)
        {
            var value = (symbol >> bit) & 1;
            price += Price(probabilities[offset + node], value);
            node = (node << 1) | value;
        }

        return price;
    }

    private static int[] BuildTable()
    {
        const double HalfStep = 0.5;
        var table = new int[TableSize];
        for (var index = 0; index < TableSize; index++)
        {
            var probability = (index + HalfStep) / TableSize;
            table[index] = (int)Math.Round(-Math.Log2(probability) * DirectBitPrice);
        }

        return table;
    }
}
