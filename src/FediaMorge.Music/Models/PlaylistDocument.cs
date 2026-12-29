// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Music.Models;

/// <summary>
///     The JSON shape of a FediaMorge playlist (.fmplaylist): a small header that identifies the file, then the
///     playlist itself. Kept separate from <see cref="Playlist" /> so the file format can evolve on its own.
/// </summary>
public sealed class PlaylistDocument
{
    /// <summary>The value of <see cref="Format" /> in every FediaMorge playlist.</summary>
    public const string FormatName = "FediaMorge playlist";

    /// <summary>The current <see cref="Version" />.</summary>
    public const int CurrentVersion = 1;

    /// <summary>Identifies the file type for people opening it in a text editor.</summary>
    public string Format { get; set; } = FormatName;

    /// <summary>File format version.</summary>
    public int Version { get; set; } = CurrentVersion;

    /// <summary>Playlist identity.</summary>
    public Guid Id { get; set; }

    /// <summary>Playlist name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Tracks and streams, in playing order.</summary>
    public List<PlaylistEntry> Entries { get; set; } = [];
}
