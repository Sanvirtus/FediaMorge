// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Music.Interfaces;

/// <summary>Reads title, artist, album, year and cover art from audio files.</summary>
public interface IAudioTagService
{
    /// <summary>
    ///     Reads the tags of <paramref name="path" />: ID3v2/ID3v1 and FLAC Vorbis comments are parsed directly,
    ///     other formats (M4A, WMA, OGG…) through the operating system, where it can. Never throws for
    ///     unreadable files.
    /// </summary>
    Task<AudioTags> ReadAsync(string path, CancellationToken cancellationToken = default);
}
