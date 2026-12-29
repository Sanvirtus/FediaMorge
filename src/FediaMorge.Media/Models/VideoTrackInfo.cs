// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Media.Models;

/// <summary>The video stream that will be converted (FediaMorge always uses the first video stream).</summary>
/// <param name="StreamIndex">Media Foundation stream index.</param>
/// <param name="Codec">Codec name, e.g. "H264".</param>
/// <param name="Width">Frame width in pixels.</param>
/// <param name="Height">Frame height in pixels.</param>
/// <param name="FrameRate">Frames per second.</param>
public sealed record VideoTrackInfo(int StreamIndex, string Codec, int Width, int Height, double FrameRate);
