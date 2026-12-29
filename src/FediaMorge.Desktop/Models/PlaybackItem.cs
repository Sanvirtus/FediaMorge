// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Desktop.Models;

/// <summary>Something for the player.</summary>
/// <param name="Title">The first line of the player.</param>
/// <param name="Details">The second line.</param>
/// <param name="Duration">The length, or null for a live stream.</param>
/// <param name="Open">Opens the sound from its beginning.</param>
public sealed record PlaybackItem(string Title, string Details, TimeSpan? Duration, Func<IPcmSource> Open)
{
    /// <summary>"Band · Album", or the one of the two that is known.</summary>
    public static string Describe(string? artist, string? album)
    {
        return string.Join(" · ", new[] { artist, album }.Where(part => !string.IsNullOrWhiteSpace(part)));
    }
}
