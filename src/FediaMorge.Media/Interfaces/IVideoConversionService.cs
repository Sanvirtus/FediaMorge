// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Media.Interfaces;

/// <summary>Inspects and converts video files with what the system has for it (Media Foundation or ffmpeg).</summary>
public interface IVideoConversionService
{
    /// <summary>Reads duration, video stream, audio tracks and readable subtitle tracks.</summary>
    Task<MediaInfo> InspectAsync(string path, CancellationToken cancellationToken = default);

    /// <summary>Converts a video, writing selected/translated subtitles as side-car .srt files.</summary>
    Task<ConversionResult> ConvertAsync(
        VideoConversionOptions options,
        IProgress<ConversionProgress>? progress = null,
        CancellationToken cancellationToken = default);
}
