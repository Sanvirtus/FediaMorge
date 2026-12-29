// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Subtitles.Enums;

/// <summary>Subtitle file formats FediaMorge reads and writes.</summary>
public enum SubtitleFormat
{
    /// <summary>SubRip (.srt).</summary>
    Srt,

    /// <summary>WebVTT (.vtt).</summary>
    WebVtt,

    /// <summary>Advanced SubStation Alpha (.ass / .ssa); read only.</summary>
    Ass
}
