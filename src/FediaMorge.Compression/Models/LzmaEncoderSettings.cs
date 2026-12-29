// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Numerics;

namespace FediaMorge.Compression.Models;

/// <summary>How an LZMA2 encoder searches: dictionary, match search effort and parsing.</summary>
/// <param name="DictionarySize">How far back matches may reach (2ⁿ or 3·2ⁿ, the sizes LZMA2 can declare).</param>
/// <param name="NiceLength">A match this long is taken without looking for better choices.</param>
/// <param name="SearchDepth">How many earlier positions are compared per position.</param>
/// <param name="UseOptimalParsing">Price-based search for the cheapest sequence (slow, small) instead of greedy choices.</param>
public sealed record LzmaEncoderSettings(int DictionarySize, int NiceLength, int SearchDepth, bool UseOptimalParsing)
{
    private const int MinimumDictionary = 1 << 16;

    /// <summary>The settings for a compression level ("store" is not LZMA and is handled by the caller).</summary>
    public static LzmaEncoderSettings For(ArchiveCompressionLevel level)
    {
        return level switch
        {
            ArchiveCompressionLevel.Fastest => new LzmaEncoderSettings(1 << 22, 32, 8, false),
            ArchiveCompressionLevel.Normal => new LzmaEncoderSettings(1 << 24, 32, 24, true),
            ArchiveCompressionLevel.Maximum => new LzmaEncoderSettings(1 << 25, 64, 48, true),
            _ => new LzmaEncoderSettings(1 << 26, 128, 256, true)
        };
    }

    /// <summary>The same settings with the dictionary no larger than the data needs (less memory for small inputs).</summary>
    public LzmaEncoderSettings FitTo(long dataSize)
    {
        var needed = (int)Math.Min(DictionarySize, Math.Max(MinimumDictionary, dataSize));
        var powerOfTwo = (int)BitOperations.RoundUpToPowerOf2((uint)needed);
        var threeQuarters = powerOfTwo / 4 * 3;
        return this with { DictionarySize = threeQuarters >= needed ? threeQuarters : powerOfTwo };
    }
}
