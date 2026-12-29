// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Common.Helpers;
using FediaMorge.Media.Helpers;

namespace FediaMorge.Media.Services;

/// <summary>
///     Inspects and converts videos with Windows Media Foundation. Selected subtitle tracks (and an optional offline
///     translation) are written as side-car .srt files next to the output.
/// </summary>
public sealed class VideoConversionService(ISubtitleSourceService subtitleSources, ILocalTranslationService translator)
    : IVideoConversionService
{
    private const string AnimatedGifFormatId = "gif";
    private const double SubtitleShareWithTranslation = 0.3;
    private const double SubtitleShareWithoutTranslation = 0.05;

    /// <inheritdoc />
    public async Task<MediaInfo> InspectAsync(string path, CancellationToken cancellationToken = default)
    {
        var media = await Task.Run(() => MediaInspector.Inspect(path), cancellationToken).ConfigureAwait(false);
        var subtitles = await subtitleSources.DiscoverAsync(path, cancellationToken).ConfigureAwait(false);
        return media with { Subtitles = subtitles };
    }

    /// <inheritdoc />
    public async Task<ConversionResult> ConvertAsync(
        VideoConversionOptions options,
        IProgress<ConversionProgress>? progress = null,
        CancellationToken cancellationToken = default)
    {
        var outputPath = options.OutputPath ??
                         OutputPathHelper.GetConvertedPath(options.InputPath, options.Target.Extension);
        progress?.Report(new ConversionProgress(0, ConversionStage.Preparing));
        var media = await InspectAsync(options.InputPath, cancellationToken).ConfigureAwait(false);

        var warnings = new List<string>();
        var subtitleShare =
            options.Translation is null ? SubtitleShareWithoutTranslation : SubtitleShareWithTranslation;
        var sideCarFiles =
            await ExportSubtitlesAsync(media, options, outputPath, subtitleShare, progress, warnings, cancellationToken)
                .ConfigureAwait(false);

        var encodingProgress = new StageProgress(progress, ConversionStage.Encoding, subtitleShare, 1 - subtitleShare);
        warnings.AddRange(await EncodeAsync(media, options, outputPath, encodingProgress, cancellationToken)
            .ConfigureAwait(false));

        progress?.Report(new ConversionProgress(1, ConversionStage.Finalizing));
        return new ConversionResult(outputPath, sideCarFiles, warnings);
    }

    private async Task<List<string>> ExportSubtitlesAsync(
        MediaInfo media, VideoConversionOptions options, string outputPath, double share,
        IProgress<ConversionProgress>? progress, List<string> warnings, CancellationToken cancellationToken)
    {
        // Audio-only and GIF outputs have nowhere to show subtitles.
        if (options.Target.Id == AnimatedGifFormatId || MediaFormats.AudioTargets.Contains(options.Target)) return [];

        var subtitleProgress = new StageProgress(progress, ConversionStage.Translating, 0, share);
        var exporter = new SubtitleSideCarExporter(subtitleSources, translator);
        return await exporter.ExportAsync(media, options, outputPath, subtitleProgress, warnings, cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>Encodes into a hidden temporary file and moves it into place only when everything succeeded.</summary>
    private static async Task<IReadOnlyList<string>> EncodeAsync(
        MediaInfo media, VideoConversionOptions options, string outputPath, IProgress<double> progress,
        CancellationToken cancellationToken)
    {
        var temporaryPath = OutputPathHelper.GetTemporarySibling(outputPath);
        try
        {
            var warnings = options.Target.Id == AnimatedGifFormatId
                ? await GifVideoConverter.ConvertAsync(options.InputPath, temporaryPath, media.Duration, progress,
                    options.PauseSignal, cancellationToken).ConfigureAwait(false)
                : await MediaFoundationTranscoder.TranscodeAsync(
                    options.InputPath, temporaryPath, TranscodeProfile.For(options.Target), options.Audio,
                    options.PreferStreamCopy, options.UseHardwareAcceleration, progress, options.PauseSignal,
                    cancellationToken).ConfigureAwait(false);

            File.Move(temporaryPath, outputPath, true);
            return warnings;
        }
        catch
        {
            OutputPathHelper.TryDelete(temporaryPath);
            throw;
        }
    }
}
