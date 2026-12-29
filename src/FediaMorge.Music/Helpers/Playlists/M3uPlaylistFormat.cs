// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Globalization;
using System.Text;

namespace FediaMorge.Music.Helpers.Playlists;

/// <summary>
///     Extended M3U (.m3u / .m3u8): "#EXTM3U", optional "#PLAYLIST:name", and "#EXTINF:seconds,Artist - Title"
///     before each location. Plain M3U files (just locations) are read too. Files are written as UTF-8.
/// </summary>
public sealed class M3uPlaylistFormat : IPlaylistFormat
{
    private const string HeaderTag = "#EXTM3U";
    private const string PlaylistNameTag = "#PLAYLIST:";
    private const string TrackInfoTag = "#EXTINF:";
    private const char CommentMarker = '#';
    private const int UnknownDuration = -1;

    /// <inheritdoc />
    public string DisplayName => "M3U playlist";

    /// <inheritdoc />
    public IReadOnlyList<string> Extensions { get; } = [".m3u8", ".m3u"];

    /// <inheritdoc />
    public Playlist Read(string content, string? baseDirectory, string fallbackName)
    {
        var playlist = new Playlist { Name = fallbackName };
        string? pendingInfo = null;
        foreach (var rawLine in content.Split('\n'))
        {
            var line = PlaylistLocation.CleanLine(rawLine);
            if (line.StartsWith(PlaylistNameTag, StringComparison.OrdinalIgnoreCase))
                playlist.Name = line[PlaylistNameTag.Length..].Trim();
            else if (line.StartsWith(TrackInfoTag, StringComparison.OrdinalIgnoreCase))
                pendingInfo = line[TrackInfoTag.Length..];
            else if (line.Length > 0 && line[0] != CommentMarker &&
                     PlaylistLocation.Resolve(line, baseDirectory) is { } location)
            {
                playlist.Entries.Add(CreateEntry(location, pendingInfo));
                pendingInfo = null;
            }
        }

        return playlist;
    }

    /// <inheritdoc />
    public string Write(Playlist playlist)
    {
        var builder = new StringBuilder().AppendLine(HeaderTag);
        if (!string.IsNullOrWhiteSpace(playlist.Name)) builder.Append(PlaylistNameTag).AppendLine(playlist.Name);
        foreach (var entry in playlist.Entries)
        {
            var seconds = entry.DurationSeconds is { } duration ? (int)Math.Round(duration) : UnknownDuration;
            builder.Append(TrackInfoTag).Append(seconds.ToString(CultureInfo.InvariantCulture)).Append(',')
                .AppendLine(PlaylistLocation.JoinArtistAndTitle(entry));
            builder.AppendLine(entry.Location);
        }

        return builder.ToString();
    }

    /// <summary>Builds an entry from "#EXTINF:seconds[ attributes],Artist - Title".</summary>
    private static PlaylistEntry CreateEntry(string location, string? trackInfo)
    {
        if (trackInfo is null) return new PlaylistEntry { Location = location };

        var commaIndex = trackInfo.IndexOf(',');
        var durationText = (commaIndex < 0 ? trackInfo : trackInfo[..commaIndex]).Trim().Split(' ')[0];
        var (artist, title) =
            PlaylistLocation.SplitArtistAndTitle(commaIndex < 0 ? null : trackInfo[(commaIndex + 1)..]);
        var hasDuration =
            double.TryParse(durationText, NumberStyles.Float, CultureInfo.InvariantCulture, out var seconds) &&
            seconds > 0;
        return new PlaylistEntry
            { Location = location, Artist = artist, Title = title, DurationSeconds = hasDuration ? seconds : null };
    }
}
