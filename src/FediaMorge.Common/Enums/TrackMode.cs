// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Common.Enums;

/// <summary>How a class of tracks (audio or subtitles) is carried into the output.</summary>
public enum TrackMode
{
    /// <summary>Keep every track of this type.</summary>
    All,

    /// <summary>Keep only explicitly selected tracks.</summary>
    Selected,

    /// <summary>Strip every track of this type.</summary>
    None
}
