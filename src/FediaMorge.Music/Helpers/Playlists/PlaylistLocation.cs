// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Music.Helpers.Playlists;

/// <summary>Normalizes the locations and titles written in playlist files.</summary>
internal static class PlaylistLocation
{
    private const string FileUriPrefix = "file:";
    private const string ArtistTitleSeparator = " - ";
    private const char ByteOrderMark = '﻿';

    /// <summary>
    ///     Turns a location from a playlist into an absolute path or stream address: file:// URIs become paths and
    ///     relative paths are resolved against the playlist's folder. Returns null for blank lines.
    /// </summary>
    public static string? Resolve(string location, string? baseDirectory)
    {
        var trimmed = location.Trim();
        if (trimmed.Length == 0) return null;
        if (PlaylistEntry.IsStreamAddress(trimmed)) return trimmed;
        if (trimmed.StartsWith(FileUriPrefix, StringComparison.OrdinalIgnoreCase) &&
            Uri.TryCreate(trimmed, UriKind.Absolute, out var fileUri))
            return fileUri.LocalPath;
        if (Path.IsPathRooted(trimmed) || baseDirectory is null) return trimmed;
        return Path.GetFullPath(Path.Combine(baseDirectory, trimmed));
    }

    /// <summary>Splits "Artist - Title" (the usual playlist and stream convention) into its parts.</summary>
    public static (string? Artist, string? Title) SplitArtistAndTitle(string? text)
    {
        if (string.IsNullOrWhiteSpace(text)) return (null, null);
        var separatorIndex = text.IndexOf(ArtistTitleSeparator, StringComparison.Ordinal);
        return separatorIndex <= 0
            ? (null, text.Trim())
            : (text[..separatorIndex].Trim(), text[(separatorIndex + ArtistTitleSeparator.Length)..].Trim());
    }

    /// <summary>"Artist - Title", or just the title when the artist is unknown.</summary>
    public static string JoinArtistAndTitle(PlaylistEntry entry)
    {
        return string.IsNullOrWhiteSpace(entry.Artist)
            ? entry.DisplayTitle
            : entry.Artist + ArtistTitleSeparator + entry.DisplayTitle;
    }

    /// <summary>Removes a byte-order mark and surrounding white space from a line.</summary>
    public static string CleanLine(string line)
    {
        return line.Trim().TrimStart(ByteOrderMark);
    }
}
