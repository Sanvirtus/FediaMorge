// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Common.Enums;

/// <summary>Broad category of a media file.</summary>
public enum MediaKind
{
    /// <summary>The file type is not supported.</summary>
    Unknown,

    /// <summary>A still image.</summary>
    Image,

    /// <summary>A video file.</summary>
    Video,

    /// <summary>An audio file (music player).</summary>
    Audio,

    /// <summary>A playlist file (.m3u, .m3u8, .pls, .fmplaylist).</summary>
    Playlist
}
