// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Globalization;
using System.Runtime.InteropServices;
using Windows.Storage;
using Windows.Storage.FileProperties;
using FediaMorge.Music.Interfaces;
using FediaMorge.Music.Models;

namespace FediaMorge.Media.Services;

/// <summary>
///     Reads audio metadata from the Windows property system, and covers from the Explorer music thumbnail.
/// </summary>
public sealed class WindowsAudioTagReader : ISystemAudioTagReader
{
    private const uint CoverThumbnailSize = 512;

    /// <inheritdoc />
    public async Task<AudioTags> ReadAsync(string path, bool needsCover)
    {
        try
        {
            return await ReadPropertiesAsync(path, needsCover).ConfigureAwait(false);
        }
        catch (COMException)
        {
            return AudioTags.Empty; // Windows has no reader for this file
        }
    }

    private static async Task<AudioTags> ReadPropertiesAsync(string path, bool needsCover)
    {
        var file = await StorageFile.GetFileFromPathAsync(path);
        var music = await file.Properties.GetMusicPropertiesAsync();
        return new AudioTags
        {
            Title = music.Title,
            Artist = string.IsNullOrWhiteSpace(music.Artist) ? music.AlbumArtist : music.Artist,
            Album = music.Album,
            Year = music.Year > 0 ? music.Year.ToString(CultureInfo.InvariantCulture) : null,
            Genre = music.Genre.FirstOrDefault(),
            TrackNumber = music.TrackNumber > 0 ? music.TrackNumber.ToString(CultureInfo.InvariantCulture) : null,
            DurationSeconds = music.Duration > TimeSpan.Zero ? music.Duration.TotalSeconds : null,
            CoverArt = needsCover ? await ReadThumbnailCoverAsync(file) : null
        };
    }

    /// <summary>
    ///     The album art Windows extracts for Explorer; null when it would only be the generic file icon.
    /// </summary>
    private static async Task<byte[]?> ReadThumbnailCoverAsync(StorageFile file)
    {
        using var thumbnail = await file.GetThumbnailAsync(ThumbnailMode.MusicView, CoverThumbnailSize,
            ThumbnailOptions.UseCurrentScale);
        if (thumbnail is null || thumbnail.Type != ThumbnailType.Image || thumbnail.Size == 0) return null;

        using var stream = thumbnail.AsStreamForRead();
        using var copy = new MemoryStream();
        await stream.CopyToAsync(copy).ConfigureAwait(false);
        return copy.ToArray();
    }
}
