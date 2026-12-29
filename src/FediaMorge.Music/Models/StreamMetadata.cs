// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Music.Models;

/// <summary>What an Icecast/Shoutcast radio stream announces about itself.</summary>
public sealed record StreamMetadata
{
    /// <summary>Station name from the icy-name header.</summary>
    public string? StationName { get; init; }

    /// <summary>Genre from the icy-genre header.</summary>
    public string? Genre { get; init; }

    /// <summary>Bit rate in kbit/s from the icy-br header.</summary>
    public int? BitrateKilobits { get; init; }

    /// <summary>The "StreamTitle" of the song on air, usually "Artist - Title".</summary>
    public string? NowPlaying { get; init; }
}
