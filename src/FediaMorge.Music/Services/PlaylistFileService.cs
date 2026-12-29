// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Text;
using FediaMorge.Music.Helpers.Playlists;

namespace FediaMorge.Music.Services;

/// <summary>Imports and exports playlist files, choosing the format from the file extension.</summary>
public sealed class PlaylistFileService : IPlaylistFileService
{
    /// <summary>UTF-8 without a byte-order mark: what M3U8 players expect, and readable everywhere.</summary>
    private static readonly Encoding FileEncoding = new UTF8Encoding(false);

    /// <inheritdoc />
    public IReadOnlyList<IPlaylistFormat> Formats { get; } =
        [new FediaMorgePlaylistFormat(), new M3uPlaylistFormat(), new PlsPlaylistFormat()];

    /// <inheritdoc />
    public IPlaylistFormat? FindFormat(string path)
    {
        var extension = Path.GetExtension(path);
        return Formats.FirstOrDefault(format =>
            format.Extensions.Contains(extension, StringComparer.OrdinalIgnoreCase));
    }

    /// <inheritdoc />
    public async Task<Playlist> ImportAsync(string path, CancellationToken cancellationToken = default)
    {
        var format = FindFormat(path) ??
                     throw new NotSupportedException($"\"{Path.GetFileName(path)}\" is not a playlist file.");
        var content =
            await File.ReadAllTextAsync(path, cancellationToken).ConfigureAwait(false); // detects UTF-8/UTF-16 BOMs
        return format.Read(content, Path.GetDirectoryName(Path.GetFullPath(path)),
            Path.GetFileNameWithoutExtension(path));
    }

    /// <inheritdoc />
    public async Task ExportAsync(Playlist playlist, string path, CancellationToken cancellationToken = default)
    {
        var format = FindFormat(path) ??
                     throw new NotSupportedException($"\"{Path.GetFileName(path)}\" is not a playlist file.");
        await File.WriteAllTextAsync(path, format.Write(playlist), FileEncoding, cancellationToken)
            .ConfigureAwait(false);
    }
}
