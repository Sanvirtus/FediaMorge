// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Music.Interfaces;
using FediaMorge.Music.Models;

namespace FediaMorge.FFmpeg.Services;

/// <summary>Reads the tags, length and cover of the sound files Fedia Morge has no reader of its own for.</summary>
public sealed class FFmpegAudioTagReader : ISystemAudioTagReader
{
    /// <inheritdoc />
    public async Task<AudioTags> ReadAsync(string path, bool needsCover)
    {
        try
        {
            var media = await MediaProbe.ReadAsync(path).ConfigureAwait(false);
            return new AudioTags
            {
                Title = media.Tags.GetValueOrDefault("title"),
                Artist = media.Tags.GetValueOrDefault("artist") ?? media.Tags.GetValueOrDefault("album_artist"),
                Album = media.Tags.GetValueOrDefault("album"),
                Year = media.Tags.GetValueOrDefault("date"),
                Genre = media.Tags.GetValueOrDefault("genre"),
                TrackNumber = media.Tags.GetValueOrDefault("track"),
                DurationSeconds = media.Duration?.TotalSeconds,
                CoverArt = needsCover && media.CoverStreamIndex is { } index ? await ReadCoverAsync(path, index) : null
            };
        }
        catch (Exception exception) when (exception is FFmpegMissingException or ConversionException)
        {
            return AudioTags.Empty; // the player still shows the file name
        }
    }

    private static Task<byte[]> ReadCoverAsync(string path, int streamIndex)
    {
        return FFmpegProcess.RunAsync(FFmpegPrograms.ConverterPath,
        [
            .. InputArguments.Common, .. InputArguments.For(path), "-map", $"0:{streamIndex}", "-frames:v", "1",
            "-c", "copy", "-f", "image2pipe", "pipe:1"
        ], CancellationToken.None);
    }
}
