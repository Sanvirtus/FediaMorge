// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Music.Models;

/// <summary>Metadata read from an audio file's tags.</summary>
public sealed record AudioTags
{
    /// <summary>Tags with every field empty.</summary>
    public static AudioTags Empty { get; } = new();

    public string? Title { get; init; }

    public string? Artist { get; init; }

    public string? Album { get; init; }

    /// <summary>Release year (or full date) as written in the tag.</summary>
    public string? Year { get; init; }

    public string? Genre { get; init; }

    /// <summary>Track number as written in the tag, e.g. "3" or "3/12".</summary>
    public string? TrackNumber { get; init; }

    /// <summary>Length in seconds, when known.</summary>
    public double? DurationSeconds { get; init; }

    /// <summary>Embedded cover picture (JPEG/PNG bytes), or null.</summary>
    public byte[]? CoverArt { get; init; }

    /// <summary>Fills every empty field of this instance from <paramref name="fallback" />.</summary>
    public AudioTags MergeWith(AudioTags fallback)
    {
        return new AudioTags
        {
            Title = Pick(Title, fallback.Title),
            Artist = Pick(Artist, fallback.Artist),
            Album = Pick(Album, fallback.Album),
            Year = Pick(Year, fallback.Year),
            Genre = Pick(Genre, fallback.Genre),
            TrackNumber = Pick(TrackNumber, fallback.TrackNumber),
            DurationSeconds = DurationSeconds ?? fallback.DurationSeconds,
            CoverArt = CoverArt ?? fallback.CoverArt
        };
    }

    private static string? Pick(string? preferred, string? fallback)
    {
        return string.IsNullOrWhiteSpace(preferred) ? fallback : preferred;
    }
}
