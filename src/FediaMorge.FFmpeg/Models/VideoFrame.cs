// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.FFmpeg.Models;

/// <summary>One decoded picture of a video.</summary>
/// <param name="Time">When it is shown.</param>
/// <param name="Pixels">BGRA pixels, top-down; the array is used again after the frame was given back.</param>
public sealed record VideoFrame(TimeSpan Time, byte[] Pixels);
