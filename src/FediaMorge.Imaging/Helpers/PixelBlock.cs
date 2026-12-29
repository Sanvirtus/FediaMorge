// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Imaging.Helpers;

/// <summary>A rectangular block of pixels: [Left, Right) × [Top, Bottom).</summary>
/// <param name="Left">First column (inclusive).</param>
/// <param name="Top">First row (inclusive).</param>
/// <param name="Right">Last column (exclusive).</param>
/// <param name="Bottom">Last row (exclusive).</param>
internal readonly record struct PixelBlock(int Left, int Top, int Right, int Bottom);
