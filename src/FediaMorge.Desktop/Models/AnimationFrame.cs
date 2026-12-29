// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Imaging.Models;

namespace FediaMorge.Desktop.Models;

/// <summary>One picture of an animated image.</summary>
/// <param name="Image">The whole picture.</param>
/// <param name="Duration">How long it shows.</param>
public sealed record AnimationFrame(RawImage Image, TimeSpan Duration);
