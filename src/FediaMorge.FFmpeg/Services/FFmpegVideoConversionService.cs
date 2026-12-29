// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Globalization;
using FediaMorge.Common.Helpers;
using FediaMorge.Media.Helpers;

namespace FediaMorge.FFmpeg.Services;

/// <summary>Inspects and converts videos and sound with ffmpeg; subtitles are saved next to the video.</summary>
public sealed class FFmpegVideoConversionService(
    ISubtitleSourceService subtitleSources,
    ILocalTranslationService translator) : IVideoConversionService
{
    private const string AnimatedGifFormatId = "gif";
    private const string ProgressKey = "out_time_us=";
    private const double SubtitleShareWithTranslation = 0.3;
    private const double SubtitleShareWithoutTranslation = 0.05;

    /// <summary>True where a running conversion can be paused.</summary>
    public static bool CanPause => ProcessPause.IsSupported;

    /// <inheritdoc />
    public async Task<MediaInfo> InspectAsync(string path, CancellationToken cancellationToken = default)
    {
        var media = await MediaProbe.ReadAsync(path, cancellationToken).ConfigureAwait(false);
        var subtitles = media.Video is null
            ? []
            : await subtitleSources.DiscoverAsync(path, cancellationToken).ConfigureAwait(false);
        return new MediaInfo(path, media.Duration ?? TimeSpan.Zero, media.Video, media.Audio, subtitles);
    }

    /// <inheritdoc />
    public async Task<ConversionResult> ConvertAsync(VideoConversionOptions options,
        IProgress<ConversionProgress>? progress = null, CancellationToken cancellationToken = default)
    {
        var outputPath = options.OutputPath ??
                         OutputPathHelper.GetConvertedPath(options.InputPath, options.Target.Extension);
        progress?.Report(new ConversionProgress(0, ConversionStage.Preparing));
        var media = await InspectAsync(options.InputPath, cancellationToken).ConfigureAwait(false);
        var encoders = await EncoderCatalog.ReadAsync(cancellationToken).ConfigureAwait(false);
        var arguments = ConversionArguments.Create(media, options, encoders);

        var warnings = new List<string>();
        var share = options.Translation is null ? SubtitleShareWithoutTranslation : SubtitleShareWithTranslation;
        var sideCarFiles = await ExportSubtitlesAsync(media, options, outputPath,
                new StageProgress(progress, ConversionStage.Translating, 0, share), warnings, cancellationToken)
            .ConfigureAwait(false);
        await EncodeAsync(media, options, arguments, outputPath,
                new StageProgress(progress, ConversionStage.Encoding, share, 1 - share), cancellationToken)
            .ConfigureAwait(false);
        progress?.Report(new ConversionProgress(1, ConversionStage.Finalizing));
        return new ConversionResult(outputPath, sideCarFiles, warnings);
    }

    private async Task<IReadOnlyList<string>> ExportSubtitlesAsync(MediaInfo media, VideoConversionOptions options,
        string outputPath, IProgress<double> progress, List<string> warnings, CancellationToken cancellationToken)
    {
        // Sound and GIF files have nowhere to show subtitles.
        if (options.Target.Id == AnimatedGifFormatId || MediaFormats.AudioTargets.Contains(options.Target)) return [];
        return await new SubtitleSideCarExporter(subtitleSources, translator)
            .ExportAsync(media, options, outputPath, progress, warnings, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Encodes into a temporary file, which takes its final name only when everything succeeded.</summary>
    private static async Task EncodeAsync(MediaInfo media, VideoConversionOptions options,
        IReadOnlyList<string> arguments, string outputPath, IProgress<double> progress,
        CancellationToken cancellationToken)
    {
        var temporaryPath = OutputPathHelper.GetTemporarySibling(Path.GetFullPath(outputPath));
        string[] all =
        [
            .. InputArguments.Common, "-y", "-progress", "pipe:1", "-nostats",
            .. InputArguments.For(options.InputPath), .. arguments, "-map_metadata", "0",
            InputArguments.FileAddress(temporaryPath)
        ];
        try
        {
            using (var process = FFmpegProcess.Start(FFmpegPrograms.ConverterPath, all))
            {
                await FollowAsync(process, media.Duration, options.PauseSignal, progress, cancellationToken)
                    .ConfigureAwait(false);
            }

            File.Move(temporaryPath, outputPath, true);
        }
        catch
        {
            OutputPathHelper.TryDelete(temporaryPath);
            throw;
        }
    }

    private static async Task FollowAsync(FFmpegProcess process, TimeSpan duration, ConversionPauseSignal? pauseSignal,
        IProgress<double> progress, CancellationToken cancellationToken)
    {
        void OnPauseChanged(object? sender, EventArgs args)
        {
            ProcessPause.Set(process.ProcessId, pauseSignal!.IsPaused);
        }

        if (pauseSignal is not null) pauseSignal.StateChanged += OnPauseChanged;
        try
        {
            using var reader = new StreamReader(process.Output, leaveOpen: true);
            while (await reader.ReadLineAsync(cancellationToken).ConfigureAwait(false) is { } line)
            {
                if (duration > TimeSpan.Zero && line.StartsWith(ProgressKey, StringComparison.Ordinal) &&
                    double.TryParse(line.AsSpan(ProgressKey.Length), CultureInfo.InvariantCulture,
                        out var microseconds))
                    progress.Report(microseconds / duration.TotalMicroseconds);
            }

            await process.WaitAsync(cancellationToken).ConfigureAwait(false);
        }
        finally
        {
            if (pauseSignal is not null) pauseSignal.StateChanged -= OnPauseChanged;
        }
    }
}
