// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Imaging.Helpers;

/// <summary>Writes a VP8L entropy-coded image: five prefix codes followed by the coded pixels.</summary>
internal static class WebpImageWriter
{
    private const int GreenAndLengthCode = 0;
    private const int RedCode = 1;
    private const int BlueCode = 2;
    private const int AlphaCode = 3;
    private const int DistanceCode = 4;

    /// <summary>Writes an image; the main image uses backward references and carries the meta-prefix bit.</summary>
    public static void Write(LsbBitWriter writer, uint[] argbPixels, int width, bool isMainImage)
    {
        writer.Write(0, 1); // no color cache
        if (isMainImage) writer.Write(0, 1); // a single prefix-code group for the whole image

        var tokens = isMainImage
            ? WebpBackwardReferences.Find(argbPixels, width)
            : argbPixels.Select(WebpToken.Literal).ToList();
        var codes = BuildHistograms(tokens).Select(histogram => WebpPrefixCodeWriter.Write(writer, histogram))
            .ToArray();
        foreach (var token in tokens) WriteToken(writer, token, codes);
    }

    /// <summary>Symbol frequencies for the five codes: green+length, red, blue, alpha, distance.</summary>
    private static int[][] BuildHistograms(List<WebpToken> tokens)
    {
        int[][] histograms =
        [
            new int[WebpFormat.ChannelAlphabetSize + WebpFormat.LengthPrefixCodeCount],
            new int[WebpFormat.ChannelAlphabetSize],
            new int[WebpFormat.ChannelAlphabetSize],
            new int[WebpFormat.ChannelAlphabetSize],
            new int[WebpFormat.DistancePrefixCodeCount]
        ];

        foreach (var token in tokens)
        {
            if (token.IsCopy)
            {
                histograms[GreenAndLengthCode][
                    WebpFormat.ChannelAlphabetSize + WebpBackwardReferences.PrefixEncode(token.Length, out _, out _)]++;
                histograms[DistanceCode][WebpBackwardReferences.PrefixEncode(token.DistanceCode, out _, out _)]++;
                continue;
            }

            histograms[GreenAndLengthCode][PixelLayout.Green(token.Value)]++;
            histograms[RedCode][PixelLayout.Red(token.Value)]++;
            histograms[BlueCode][PixelLayout.Blue(token.Value)]++;
            histograms[AlphaCode][PixelLayout.Alpha(token.Value)]++;
        }

        return histograms;
    }

    /// <summary>
    ///     Literals are written green, red, blue, alpha; copies as length symbol + extra bits, distance symbol + extra
    ///     bits.
    /// </summary>
    private static void WriteToken(LsbBitWriter writer, WebpToken token, WebpPrefixCode[] codes)
    {
        if (!token.IsCopy)
        {
            codes[GreenAndLengthCode].Write(writer, (int)PixelLayout.Green(token.Value));
            codes[RedCode].Write(writer, (int)PixelLayout.Red(token.Value));
            codes[BlueCode].Write(writer, (int)PixelLayout.Blue(token.Value));
            codes[AlphaCode].Write(writer, (int)PixelLayout.Alpha(token.Value));
            return;
        }

        var lengthSymbol =
            WebpBackwardReferences.PrefixEncode(token.Length, out var lengthExtraBits, out var lengthExtraValue);
        codes[GreenAndLengthCode].Write(writer, WebpFormat.ChannelAlphabetSize + lengthSymbol);
        writer.Write((uint)lengthExtraValue, lengthExtraBits);

        var distanceSymbol = WebpBackwardReferences.PrefixEncode(token.DistanceCode, out var distanceExtraBits,
            out var distanceExtraValue);
        codes[DistanceCode].Write(writer, distanceSymbol);
        writer.Write((uint)distanceExtraValue, distanceExtraBits);
    }
}
