// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Common.Helpers;

namespace FediaMorge.Media.Services;

/// <summary>
///     One-call conversion for the Explorer context menu: chooses the image or video pipeline from the file type and
///     applies the user's default settings (all audio tracks kept, subtitles exported as side-car files).
/// </summary>
public sealed class MediaConversionService(
    ISettingsService settings,
    IImageConversionService images,
    IVideoConversionService videos) : IMediaConversionService
{
    /// <inheritdoc />
    public Task<ConversionResult> ConvertAsync(
        string inputPath,
        string formatId,
        IProgress<ConversionProgress>? progress = null,
        ConversionPauseSignal? pauseSignal = null,
        CancellationToken cancellationToken = default)
    {
        if (!File.Exists(inputPath)) throw new ConversionException($"\"{inputPath}\" does not exist.");

        var kind = MediaFormats.DetectKind(inputPath);
        var target = MediaFormats.Find(kind, formatId)
                     ?? throw new ConversionException(
                         $"\"{formatId}\" is not a valid target for {Path.GetFileName(inputPath)}.");

        return kind == MediaKind.Image
            ? images.ConvertAsync(inputPath, target, null,
                new ImageConversionOptions { Quality = settings.Current.ImageQuality }, progress, cancellationToken)
            : videos.ConvertAsync(CreateVideoOptions(inputPath, target) with { PauseSignal = pauseSignal }, progress,
                cancellationToken);
    }

    private VideoConversionOptions CreateVideoOptions(string inputPath, MediaFormat target)
    {
        return new VideoConversionOptions
        {
            InputPath = inputPath,
            Target = target,
            Audio = TrackSelection.All,
            Subtitles = TrackSelection.All,
            PreferStreamCopy = settings.Current.PreferStreamCopy,
            UseHardwareAcceleration = settings.Current.UseHardwareAcceleration
        };
    }
}
