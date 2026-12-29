// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Imaging.Models;

/// <summary>Options for still image conversion.</summary>
public sealed record ImageConversionOptions
{
    /// <summary>Quality for lossy encoders (JPEG, HEIC, AVIF, JPEG XR), 1–100.</summary>
    public int Quality { get; init; } = 90;
}
