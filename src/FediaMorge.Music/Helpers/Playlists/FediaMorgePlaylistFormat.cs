// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Text.Json;

namespace FediaMorge.Music.Helpers.Playlists;

/// <summary>
///     FediaMorge's own playlist format (.fmplaylist): indented JSON that keeps everything the player knows about
///     each entry (title, artist, album, genre, description, duration) for both files and radio streams.
/// </summary>
/// <example>
///     <code>
/// {
///   "format": "FediaMorge playlist",
///   "version": 1,
///   "name": "Evening",
///   "entries": [ { "location": "D:\\Music\\song.flac", "title": "Song", "artist": "Band", "kind": "File" } ]
/// }
/// </code>
/// </example>
public sealed class FediaMorgePlaylistFormat : IPlaylistFormat
{
    /// <summary>The native playlist extension.</summary>
    public const string Extension = ".fmplaylist";

    /// <inheritdoc />
    public string DisplayName => "FediaMorge playlist";

    /// <inheritdoc />
    public IReadOnlyList<string> Extensions { get; } = [Extension];

    /// <inheritdoc />
    public Playlist Read(string content, string? baseDirectory, string fallbackName)
    {
        var document = JsonSerializer.Deserialize<PlaylistDocument>(content, MusicJson.Options)
                       ?? throw new InvalidDataException("The playlist file is empty.");
        if (document.Version > PlaylistDocument.CurrentVersion)
        {
            throw new InvalidDataException(
                $"This playlist was saved by a newer FediaMorge (format version {document.Version}).");
        }

        var entries = document.Entries
            .Where(entry => !string.IsNullOrWhiteSpace(entry.Location))
            .Select(entry => entry with { Location = PlaylistLocation.Resolve(entry.Location, baseDirectory)! })
            .ToList();
        return new Playlist
        {
            Id = document.Id == Guid.Empty ? Guid.NewGuid() : document.Id,
            Name = string.IsNullOrWhiteSpace(document.Name) ? fallbackName : document.Name,
            Entries = entries
        };
    }

    /// <inheritdoc />
    public string Write(Playlist playlist)
    {
        return JsonSerializer.Serialize(
            new PlaylistDocument { Id = playlist.Id, Name = playlist.Name, Entries = playlist.Entries },
            MusicJson.Options);
    }
}
