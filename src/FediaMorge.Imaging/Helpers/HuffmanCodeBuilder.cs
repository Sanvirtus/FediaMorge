// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Imaging.Helpers;

/// <summary>Builds length-limited canonical prefix (Huffman) codes.</summary>
internal static class HuffmanCodeBuilder
{
    /// <summary>Longest code length allowed by VP8L (and DEFLATE).</summary>
    public const int MaxCodeLength = 15;

    /// <summary>
    ///     Optimal length-limited code lengths via the package-merge algorithm. The resulting code is always complete
    ///     when at least two symbols occur.
    /// </summary>
    public static int[] PackageMerge(int[] histogram, int maxLength)
    {
        var usedSymbols = Enumerable.Range(0, histogram.Length)
            .Where(symbol => histogram[symbol] > 0)
            .OrderBy(symbol => histogram[symbol])
            .ToArray();
        var codeLengths = new int[histogram.Length];
        if (usedSymbols.Length == 0) return codeLengths;
        if (usedSymbols.Length == 1)
        {
            codeLengths[usedSymbols[0]] = 1;
            return codeLengths;
        }

        if (1 << maxLength < usedSymbols.Length)
            throw new InvalidOperationException("Too many symbols for the length limit.");

        // Each level packages pairs of the previous list and merges them with fresh leaves;
        // after (maxLength − 1) levels the cheapest 2n − 2 items determine every code length.
        var leaves = usedSymbols.Select(symbol => new PackageMergeNode(histogram[symbol], symbol, null, null)).ToList();
        var currentList = leaves;
        for (var level = 1; level < maxLength; level++)
            currentList = MergeByWeight(leaves, PackagePairs(currentList));

        CountLeafOccurrences(currentList.Take(2 * usedSymbols.Length - 2), codeLengths);
        return codeLengths;
    }

    /// <summary>Canonical code assignment (as in DEFLATE), returned bit-reversed for LSB-first writing.</summary>
    public static uint[] CanonicalReversedCodes(int[] codeLengths)
    {
        var symbolsPerLength = new int[MaxCodeLength + 1];
        foreach (var length in codeLengths.Where(length => length > 0)) symbolsPerLength[length]++;

        // First code of each length = (first code of previous length + its symbol count) shifted left by one.
        var nextCodeForLength = new uint[MaxCodeLength + 2];
        uint code = 0;
        for (var length = 1; length <= MaxCodeLength; length++)
        {
            code = (code + (uint)symbolsPerLength[length - 1]) << 1;
            nextCodeForLength[length] = code;
        }

        var reversedCodes = new uint[codeLengths.Length];
        for (var symbol = 0; symbol < codeLengths.Length; symbol++)
        {
            var length = codeLengths[symbol];
            if (length > 0) reversedCodes[symbol] = ReverseBits(nextCodeForLength[length]++, length);
        }

        return reversedCodes;
    }

    private static List<PackageMergeNode> PackagePairs(List<PackageMergeNode> items)
    {
        var packages = new List<PackageMergeNode>(items.Count / 2);
        for (var pairStart = 0; pairStart + 1 < items.Count; pairStart += 2)
        {
            var first = items[pairStart];
            var second = items[pairStart + 1];
            packages.Add(new PackageMergeNode(first.Weight + second.Weight, -1, first, second));
        }

        return packages;
    }

    private static List<PackageMergeNode> MergeByWeight(List<PackageMergeNode> leaves, List<PackageMergeNode> packages)
    {
        var merged = new List<PackageMergeNode>(leaves.Count + packages.Count);
        int leafIndex = 0, packageIndex = 0;
        while (leafIndex < leaves.Count || packageIndex < packages.Count)
        {
            var takeLeaf = packageIndex >= packages.Count ||
                           (leafIndex < leaves.Count && leaves[leafIndex].Weight <= packages[packageIndex].Weight);
            merged.Add(takeLeaf ? leaves[leafIndex++] : packages[packageIndex++]);
        }

        return merged;
    }

    /// <summary>Each occurrence of a symbol among the selected items adds one bit to its code length.</summary>
    private static void CountLeafOccurrences(IEnumerable<PackageMergeNode> selectedItems, int[] codeLengths)
    {
        var pending = new Stack<PackageMergeNode>(selectedItems);
        while (pending.Count > 0)
        {
            var node = pending.Pop();
            if (node.Symbol >= 0)
            {
                codeLengths[node.Symbol]++;
                continue;
            }

            pending.Push(node.Left!);
            pending.Push(node.Right!);
        }
    }

    /// <summary>Mirrors the lowest <paramref name="bitCount" /> bits (MSB-first code → LSB-first stream).</summary>
    private static uint ReverseBits(uint value, int bitCount)
    {
        uint reversed = 0;
        for (var bit = 0; bit < bitCount; bit++)
        {
            reversed = (reversed << 1) | (value & 1);
            value >>= 1;
        }

        return reversed;
    }
}
