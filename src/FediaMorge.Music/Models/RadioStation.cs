// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Music.Models;

/// <summary>A saved internet radio station.</summary>
public sealed record RadioStation
{
    /// <summary>Stable identity, so edits and deletions find the right station.</summary>
    public Guid Id { get; init; } = Guid.NewGuid();

    /// <summary>Station name shown to the user.</summary>
    public required string Name { get; init; }

    /// <summary>Stream address: a direct stream or a .pls / .m3u link.</summary>
    public required string StreamAddress { get; init; }

    /// <summary>Music genre, e.g. "Ambient".</summary>
    public string? Genre { get; init; }

    /// <summary>Free-text description.</summary>
    public string? Description { get; init; }

    /// <summary>The station as a playlist entry.</summary>
    public PlaylistEntry ToPlaylistEntry()
    {
        return new PlaylistEntry { Location = StreamAddress, Title = Name, Genre = Genre, Description = Description };
    }
}
