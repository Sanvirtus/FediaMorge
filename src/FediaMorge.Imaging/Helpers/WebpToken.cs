// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Imaging.Helpers;

/// <summary>An LZ77 token: either a literal ARGB pixel or a backward reference.</summary>
/// <param name="IsCopy">True for a backward reference.</param>
/// <param name="Value">The literal pixel (ARGB) when <paramref name="IsCopy" /> is false.</param>
/// <param name="Length">Number of pixels to copy.</param>
/// <param name="DistanceCode">VP8L distance code (1/2 = above/left plane codes, otherwise distance + 120).</param>
internal readonly record struct WebpToken(bool IsCopy, uint Value, int Length, int DistanceCode)
{
    public static WebpToken Literal(uint argb)
    {
        return new WebpToken(false, argb, 0, 0);
    }
}
