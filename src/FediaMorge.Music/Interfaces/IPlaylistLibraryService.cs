// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Music.Interfaces;

/// <summary>The user's saved playlists, kept as .fmplaylist files in %APPDATA%\FediaMorge\Playlists.</summary>
public interface IPlaylistLibraryService
{
    /// <summary>Loads every saved playlist, sorted by name.</summary>
    Task<IReadOnlyList<Playlist>> LoadAllAsync(CancellationToken cancellationToken = default);

    /// <summary>Creates or overwrites the saved copy of <paramref name="playlist" />.</summary>
    Task SaveAsync(Playlist playlist, CancellationToken cancellationToken = default);

    /// <summary>Deletes a saved playlist (does nothing when it does not exist).</summary>
    void Delete(Guid playlistId);
}
