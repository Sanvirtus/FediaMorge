// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Imaging.Helpers;

/// <summary>A prefix code ready for writing symbols. A single-symbol code costs zero bits per symbol.</summary>
/// <param name="lengths">Code length of every symbol.</param>
/// <param name="reversedCodes">Bit-reversed canonical codes.</param>
/// <param name="zeroBits">True when the code has exactly one symbol (decoders read no bits for it).</param>
internal sealed class WebpPrefixCode(int[] lengths, uint[] reversedCodes, bool zeroBits)
{
    /// <summary>Writes <paramref name="symbol" />.</summary>
    public void Write(LsbBitWriter writer, int symbol)
    {
        if (zeroBits) return;
        writer.Write(reversedCodes[symbol], lengths[symbol]);
    }

    /// <summary>Creates a code from code lengths.</summary>
    public static WebpPrefixCode FromLengths(int[] lengths, bool zeroBits)
    {
        return new WebpPrefixCode(lengths, HuffmanCodeBuilder.CanonicalReversedCodes(lengths), zeroBits);
    }
}
