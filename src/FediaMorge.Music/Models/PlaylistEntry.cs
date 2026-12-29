// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Text.Json.Serialization;

namespace FediaMorge.Music.Models;

/// <summary>One item of a playlist: a local audio file or an internet stream, with optional display metadata.</summary>
public sealed record PlaylistEntry
{
    /// <summary>Absolute file path, or the http(s) address of a stream.</summary>
    public required string Location { get; init; }

    /// <summary>Track or station title; null when unknown (the file name is shown instead).</summary>
    public string? Title { get; init; }

    /// <summary>Performing artist.</summary>
    public string? Artist { get; init; }

    /// <summary>Album name.</summary>
    public string? Album { get; init; }

    /// <summary>Genre (mostly used by radio stations).</summary>
    public string? Genre { get; init; }

    /// <summary>Free-text description (mostly used by radio stations).</summary>
    public string? Description { get; init; }

    /// <summary>Length in seconds; null for live streams or when unknown.</summary>
    public double? DurationSeconds { get; init; }

    /// <summary>Whether the entry is a file or a stream (derived from <see cref="Location" />).</summary>
    public PlaylistEntryKind Kind => IsStreamAddress(Location) ? PlaylistEntryKind.Stream : PlaylistEntryKind.File;

    /// <summary>The title, or a readable name derived from the location.</summary>
    [JsonIgnore]
    public string DisplayTitle => !string.IsNullOrWhiteSpace(Title) ? Title : DeriveName(Location);

    /// <summary>True for http:// and https:// addresses.</summary>
    public static bool IsStreamAddress(string location)
    {
        return location.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
               location.StartsWith("https://", StringComparison.OrdinalIgnoreCase);
    }

    private static string DeriveName(string location)
    {
        return IsStreamAddress(location) && Uri.TryCreate(location, UriKind.Absolute, out var address)
            ? address.Host + address.AbsolutePath.TrimEnd('/')
            : Path.GetFileNameWithoutExtension(location);
    }
}
