// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Music.Interfaces;

/// <summary>Reads and writes one playlist file format.</summary>
public interface IPlaylistFormat
{
    /// <summary>Name shown in save dialogs, e.g. "M3U playlist".</summary>
    string DisplayName { get; }

    /// <summary>File extensions including the dot; the first one is used when saving.</summary>
    IReadOnlyList<string> Extensions { get; }

    /// <summary>
    ///     Parses <paramref name="content" />. Relative paths are resolved against <paramref name="baseDirectory" />;
    ///     <paramref name="fallbackName" /> names the playlist when the file does not.
    /// </summary>
    Playlist Read(string content, string? baseDirectory, string fallbackName);

    /// <summary>Serializes <paramref name="playlist" />.</summary>
    string Write(Playlist playlist);
}
