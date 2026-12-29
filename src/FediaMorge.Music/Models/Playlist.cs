// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Music.Models;

/// <summary>A named, ordered list of tracks and streams.</summary>
public sealed class Playlist
{
    /// <summary>Stable identity, used as the file name in the playlist library.</summary>
    public Guid Id { get; init; } = Guid.NewGuid();

    /// <summary>Name shown to the user.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>The entries in playing order.</summary>
    public List<PlaylistEntry> Entries { get; init; } = [];
}
