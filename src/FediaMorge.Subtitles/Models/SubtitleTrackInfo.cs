// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Subtitles.Models;

/// <summary>A text subtitle track FediaMorge can read.</summary>
/// <param name="Id">Stable id used in <c>TrackSelection</c> (FediaMorge.Media).</param>
/// <param name="Origin">Embedded or side-car.</param>
/// <param name="Codec">Friendly codec name ("SRT", "ASS", "MP4 text").</param>
/// <param name="Language">ISO 639-1 language code when known.</param>
/// <param name="Name">Track title, if any.</param>
/// <param name="IsDefault">Whether the container marks the track as default.</param>
/// <param name="ContainerTrackNumber">Track number inside the container (embedded tracks only).</param>
/// <param name="FilePath">Path of the side-car file (side-car tracks only).</param>
public sealed record SubtitleTrackInfo(
    int Id,
    SubtitleOrigin Origin,
    string Codec,
    string? Language,
    string? Name,
    bool IsDefault,
    long ContainerTrackNumber = 0,
    string? FilePath = null)
{
    /// <summary>Short human readable label.</summary>
    public string Describe()
    {
        var parts = new List<string>
        {
            Origin == SubtitleOrigin.SideCar ? Path.GetFileName(FilePath ?? string.Empty) : $"#{Id + 1}"
        };
        if (!string.IsNullOrWhiteSpace(Language) && Language != "und") parts.Add(Language);
        if (!string.IsNullOrWhiteSpace(Name)) parts.Add(Name);
        parts.Add(Codec);
        return string.Join(" · ", parts);
    }

    /// <inheritdoc />
    public override string ToString()
    {
        return Describe();
    }
}
