// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Text.Json;
using FediaMorge.Common.Helpers;
using FediaMorge.Music.Helpers.Playlists;

namespace FediaMorge.Music.Services;

/// <summary>
///     Keeps each saved playlist as "&lt;id&gt;.fmplaylist" in %APPDATA%\FediaMorge\Playlists. Naming files by id
///     (not by playlist name) makes renaming free and allows any characters in names.
/// </summary>
public sealed class PlaylistLibraryService : IPlaylistLibraryService
{
    private readonly FediaMorgePlaylistFormat _format = new();
    private readonly SemaphoreSlim _writeLock = new(1, 1);

    /// <summary>Creates a library in the default folder.</summary>
    public PlaylistLibraryService()
        : this(Path.Combine(AppPaths.RoamingDataDirectory, "Playlists"))
    {
    }

    /// <summary>Creates a library in <paramref name="directory" /> (used by tests).</summary>
    public PlaylistLibraryService(string directory)
    {
        Directory = directory;
    }

    /// <summary>The folder holding the playlist files.</summary>
    public string Directory { get; }

    /// <inheritdoc />
    public async Task<IReadOnlyList<Playlist>> LoadAllAsync(CancellationToken cancellationToken = default)
    {
        if (!System.IO.Directory.Exists(Directory)) return [];

        var playlists = new List<Playlist>();
        foreach (var path in System.IO.Directory.EnumerateFiles(Directory, "*" + FediaMorgePlaylistFormat.Extension))
        {
            try
            {
                var content = await File.ReadAllTextAsync(path, cancellationToken).ConfigureAwait(false);
                playlists.Add(_format.Read(content, null, Path.GetFileNameWithoutExtension(path)));
            }
            catch (Exception exception) when (exception is IOException or JsonException or InvalidDataException
                                                  or UnauthorizedAccessException)
            {
                // One damaged file must not hide the user's other playlists.
            }
        }

        return playlists.OrderBy(playlist => playlist.Name, StringComparer.CurrentCultureIgnoreCase).ToList();
    }

    /// <inheritdoc />
    public async Task SaveAsync(Playlist playlist, CancellationToken cancellationToken = default)
    {
        await _writeLock.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            System.IO.Directory.CreateDirectory(Directory);
            var path = PathFor(playlist.Id);
            var temporaryPath = path + ".tmp";
            await File.WriteAllTextAsync(temporaryPath, _format.Write(playlist), cancellationToken)
                .ConfigureAwait(false);
            File.Move(temporaryPath, path, true);
        }
        finally
        {
            _writeLock.Release();
        }
    }

    /// <inheritdoc />
    public void Delete(Guid playlistId)
    {
        OutputPathHelper.TryDelete(PathFor(playlistId));
    }

    private string PathFor(Guid playlistId)
    {
        return Path.Combine(Directory, playlistId.ToString("N") + FediaMorgePlaylistFormat.Extension);
    }
}
