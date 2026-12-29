// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Subtitles.Enums;

/// <summary>Where a subtitle track comes from.</summary>
public enum SubtitleOrigin
{
    /// <summary>Embedded in the container (MKV or MP4).</summary>
    Embedded,

    /// <summary>A side-car file next to the video, e.g. <c>movie.en.srt</c>.</summary>
    SideCar
}
