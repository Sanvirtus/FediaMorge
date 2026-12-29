// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Music.Models.Generation;

/// <summary>What the generator wrote: enough to show it, save it, and write it again from the same seed.</summary>
/// <param name="Genre">The genre.</param>
/// <param name="Seed">The seed; the same genre and seed always give the same song.</param>
/// <param name="Title">A generated title.</param>
/// <param name="BeatsPerMinute">The tempo.</param>
/// <param name="Key">The key, e.g. "F# minor" or "D dorian".</param>
/// <param name="Instruments">The instruments playing, lead first.</param>
/// <param name="TotalFrames">Length in sample frames at <see cref="SampleRate" />, including the reverb tail.</param>
/// <param name="SampleRate">Frames per second.</param>
public sealed record GeneratedSongInfo(
    MusicGenre Genre,
    int Seed,
    string Title,
    float BeatsPerMinute,
    string Key,
    IReadOnlyList<string> Instruments,
    long TotalFrames,
    int SampleRate)
{
    /// <summary>The song's length.</summary>
    public TimeSpan Duration => TimeSpan.FromSeconds(TotalFrames / (double)SampleRate);
}
