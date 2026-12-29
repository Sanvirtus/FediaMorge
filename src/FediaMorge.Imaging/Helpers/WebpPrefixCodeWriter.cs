// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Imaging.Helpers;

/// <summary>Builds prefix codes from histograms and writes their description to a VP8L bitstream.</summary>
internal static class WebpPrefixCodeWriter
{
    private const int LongZeroRunMinimum = 11;
    private const int LongZeroRunMaximum = 138;
    private const int LongZeroRunExtraBits = 7;
    private const int ShortZeroRunMinimum = 3;
    private const int ShortZeroRunExtraBits = 3;
    private const int SimpleCodeMaxSymbols = 2;
    private const int EightBitSymbol = 8;

    /// <summary>Builds a prefix code for <paramref name="histogram" />, writes its description and returns it.</summary>
    public static WebpPrefixCode Write(LsbBitWriter writer, int[] histogram)
    {
        var usedSymbols = Enumerable.Range(0, histogram.Length).Where(symbol => histogram[symbol] > 0).ToList();
        var fitsSimpleCode = usedSymbols.Count <= SimpleCodeMaxSymbols &&
                             usedSymbols.All(symbol => symbol < WebpFormat.ChannelAlphabetSize);
        if (fitsSimpleCode) return WriteSimpleCode(writer, histogram.Length, usedSymbols);

        var codeLengths = usedSymbols.Count == 1
            ? SingleSymbolLengths(histogram.Length, usedSymbols[0])
            : HuffmanCodeBuilder.PackageMerge(histogram, HuffmanCodeBuilder.MaxCodeLength);
        WriteNormalCode(writer, codeLengths);
        return WebpPrefixCode.FromLengths(codeLengths, usedSymbols.Count == 1);
    }

    /// <summary>"Simple" code: one or two symbols below 256 stored directly; a lone symbol costs zero bits.</summary>
    private static WebpPrefixCode WriteSimpleCode(LsbBitWriter writer, int alphabetSize, List<int> usedSymbols)
    {
        if (usedSymbols.Count == 0) usedSymbols.Add(0);
        writer.Write(1, 1); // simple code
        writer.Write((uint)(usedSymbols.Count - 1), 1);

        // The first symbol is stored in 1 bit when it is 0 or 1, otherwise in 8 bits.
        var firstSymbolNeedsEightBits = usedSymbols[0] > 1;
        writer.Write(firstSymbolNeedsEightBits ? 1u : 0u, 1);
        writer.Write((uint)usedSymbols[0], firstSymbolNeedsEightBits ? EightBitSymbol : 1);
        if (usedSymbols.Count == SimpleCodeMaxSymbols) writer.Write((uint)usedSymbols[1], EightBitSymbol);

        var codeLengths = new int[alphabetSize];
        foreach (var symbol in usedSymbols) codeLengths[symbol] = usedSymbols.Count == 1 ? 0 : 1;
        return WebpPrefixCode.FromLengths(codeLengths, usedSymbols.Count == 1);
    }

    /// <summary>Decoders treat a lone symbol with a non-zero length as a 0-bit code.</summary>
    private static int[] SingleSymbolLengths(int alphabetSize, int symbol)
    {
        var codeLengths = new int[alphabetSize];
        codeLengths[symbol] = 1;
        return codeLengths;
    }

    /// <summary>"Normal" code: code lengths, themselves compressed with a code-length code.</summary>
    private static void WriteNormalCode(LsbBitWriter writer, int[] codeLengths)
    {
        var encodedLengths = RunLengthEncode(codeLengths);
        var histogram = new int[WebpFormat.CodeLengthAlphabetSize];
        foreach (var (symbol, _, _) in encodedLengths) histogram[symbol]++;

        var usedCount = histogram.Count(count => count > 0);
        var lengthCodeLengths = usedCount == 1
            ? SingleSymbolLengths(WebpFormat.CodeLengthAlphabetSize, Array.FindIndex(histogram, count => count > 0))
            : HuffmanCodeBuilder.PackageMerge(histogram, WebpFormat.MaxCodeLengthCodeLength);
        var lengthCode = WebpPrefixCode.FromLengths(lengthCodeLengths, usedCount == 1);

        WriteCodeLengthCode(writer, lengthCodeLengths);
        foreach (var (symbol, extraValue, extraBitCount) in encodedLengths)
        {
            lengthCode.Write(writer, symbol);
            writer.Write((uint)extraValue, extraBitCount);
        }
    }

    private static void WriteCodeLengthCode(LsbBitWriter writer, int[] lengthCodeLengths)
    {
        // Trailing zero lengths (in storage order) are omitted, but at least four are always written.
        var storedCount = WebpFormat.CodeLengthAlphabetSize;
        while (storedCount > WebpFormat.MinCodeLengthCodeCount &&
               lengthCodeLengths[WebpFormat.CodeLengthCodeOrder[storedCount - 1]] == 0)
            storedCount--;

        writer.Write(0, 1); // normal code
        writer.Write((uint)(storedCount - WebpFormat.MinCodeLengthCodeCount), WebpFormat.CodeLengthCodeCountBits);
        for (var position = 0; position < storedCount; position++)
        {
            writer.Write((uint)lengthCodeLengths[WebpFormat.CodeLengthCodeOrder[position]],
                WebpFormat.CodeLengthCodeLengthBits);
        }

        writer.Write(0, 1); // no max_symbol: all symbols of the alphabet follow
    }

    /// <summary>Encodes code lengths as literals 0–15 and zero-run codes 17 (3–10 zeros) / 18 (11–138 zeros).</summary>
    private static List<(int Symbol, int ExtraValue, int ExtraBitCount)> RunLengthEncode(int[] codeLengths)
    {
        var encoded = new List<(int, int, int)>();
        for (var position = 0; position < codeLengths.Length;)
        {
            if (codeLengths[position] != 0)
            {
                encoded.Add((codeLengths[position++], 0, 0));
                continue;
            }

            var zeroRun = 1;
            while (position + zeroRun < codeLengths.Length && codeLengths[position + zeroRun] == 0 &&
                   zeroRun < LongZeroRunMaximum) zeroRun++;

            if (zeroRun >= LongZeroRunMinimum)
                encoded.Add((WebpFormat.RepeatLongZeroRunCode, zeroRun - LongZeroRunMinimum, LongZeroRunExtraBits));
            else if (zeroRun >= ShortZeroRunMinimum)
                encoded.Add((WebpFormat.RepeatShortZeroRunCode, zeroRun - ShortZeroRunMinimum, ShortZeroRunExtraBits));
            else encoded.AddRange(Enumerable.Repeat((0, 0, 0), zeroRun));
            position += zeroRun;
        }

        return encoded;
    }
}
