// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Music.Helpers.Generation.Mixing;
using FediaMorge.Music.Models.Generation;

namespace FediaMorge.Music.Interfaces;

/// <summary>
///     Writes endless original music in dozens of genres, entirely offline and deterministically per seed.
/// </summary>
public interface IMusicGeneratorService
{
    /// <summary>Every genre, in gallery order.</summary>
    IReadOnlyList<MusicGenre> Genres { get; }

    /// <summary>The formats a song can be saved in: WAV, and what the encoder of the system can write.</summary>
    IReadOnlyList<MediaFormat> SaveFormats { get; }

    /// <summary>A fresh random seed.</summary>
    int NewSeed();

    /// <summary>
    ///     Composes the song for <paramref name="genreId" /> and <paramref name="seed" /> and describes it.
    /// </summary>
    /// <exception cref="ArgumentException">The genre does not exist.</exception>
    GeneratedSongInfo Describe(string genreId, int seed);

    /// <summary>A renderer that plays the song from <paramref name="startFrame" />.</summary>
    /// <exception cref="ArgumentException">The genre does not exist.</exception>
    SongRenderer CreateRenderer(GeneratedSongInfo song, long startFrame = 0);

    /// <summary>Square PNG cover art for the song.</summary>
    byte[] PaintCover(GeneratedSongInfo song, int size);

    /// <summary>
    ///     Renders the whole song and saves it as <paramref name="format" /> (one of <see cref="SaveFormats" />).
    /// </summary>
    Task SaveAsync(GeneratedSongInfo song, string path, MediaFormat format, IProgress<double>? progress = null,
        CancellationToken cancellationToken = default);
}
