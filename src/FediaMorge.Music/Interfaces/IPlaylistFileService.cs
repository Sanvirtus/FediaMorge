// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Music.Interfaces;

/// <summary>Imports and exports playlists as .m3u, .m3u8, .pls or FediaMorge's own .fmplaylist files.</summary>
public interface IPlaylistFileService
{
    /// <summary>Every supported format; the native format comes first.</summary>
    IReadOnlyList<IPlaylistFormat> Formats { get; }

    /// <summary>The format for a file extension, or null when it is not a playlist.</summary>
    IPlaylistFormat? FindFormat(string path);

    /// <summary>Reads a playlist file.</summary>
    Task<Playlist> ImportAsync(string path, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Writes <paramref name="playlist" /> in the format implied by the extension of <paramref name="path" />.
    /// </summary>
    Task ExportAsync(Playlist playlist, string path, CancellationToken cancellationToken = default);
}
