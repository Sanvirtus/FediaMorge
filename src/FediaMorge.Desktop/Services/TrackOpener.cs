// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Desktop.Models;
using FediaMorge.FFmpeg.Helpers;
using FediaMorge.FFmpeg.Services;
using FediaMorge.Music.Enums;
using FediaMorge.Music.Models;

namespace FediaMorge.Desktop.Services;

/// <summary>Turns a playlist entry or a radio station into something the player can play.</summary>
public sealed class TrackOpener(IStreamAddressResolver streamAddresses)
{
    /// <summary>Checks the file or address and prepares it.</summary>
    /// <exception cref="FFmpeg.Models.FFmpegMissingException">ffmpeg is not installed.</exception>
    public async Task<PlaybackItem> OpenAsync(PlaylistEntry entry)
    {
        _ = FFmpegPrograms.ConverterPath; // says at once when it is missing
        if (entry.Kind == PlaylistEntryKind.Stream)
        {
            var address = await streamAddresses.ResolveAsync(new Uri(entry.Location));
            var about = entry.Genre ?? entry.Location;
            return new PlaybackItem(entry.DisplayTitle, about, null,
                () => new FFmpegPcmSource(address.AbsoluteUri, null));
        }

        if (!File.Exists(entry.Location)) throw new FileNotFoundException(entry.Location);
        var media = await MediaProbe.ReadAsync(entry.Location);
        var duration = media.Duration ?? TimeSpan.FromSeconds(entry.DurationSeconds ?? 0);
        return new PlaybackItem(entry.DisplayTitle, PlaybackItem.Describe(entry.Artist, entry.Album), duration,
            () => new FFmpegPcmSource(entry.Location, duration));
    }
}
