// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Common.Helpers;
using FediaMorge.Subtitles.Helpers;

namespace FediaMorge.Media.Helpers;

/// <summary>
///     Writes the selected (and optionally translated) subtitle tracks of a conversion as .srt files next to the output.
///     The MP4/WMV writers of Windows cannot store text tracks, so side-car files keep subtitles with the video.
/// </summary>
public sealed class SubtitleSideCarExporter(
    ISubtitleSourceService subtitleSources,
    ILocalTranslationService translator)
{
    private const string UnnamedTrackPrefix = "track";

    /// <summary>Exports the tracks; returns created files and appends non-fatal problems to <paramref name="warnings" />.</summary>
    public async Task<List<string>> ExportAsync(
        MediaInfo media,
        VideoConversionOptions options,
        string outputPath,
        IProgress<double> progress,
        List<string> warnings,
        CancellationToken cancellationToken)
    {
        var createdFiles = new List<string>();
        foreach (var track in media.Subtitles.Where(track => options.Subtitles.Includes(track.Id)))
        {
            var cues = await subtitleSources.LoadAsync(media.Path, track, null, cancellationToken)
                .ConfigureAwait(false);
            var suffix = track.Language ?? $"{UnnamedTrackPrefix}{track.Id + 1}";
            createdFiles.Add(await WriteAsync(outputPath, suffix, cues, cancellationToken).ConfigureAwait(false));
        }

        if (options.Translation is { } request)
        {
            var translatedFile = await TranslateAsync(media, request, outputPath, progress, warnings, cancellationToken)
                .ConfigureAwait(false);
            if (translatedFile is not null) createdFiles.Add(translatedFile);
        }

        progress.Report(1);
        return createdFiles;
    }

    private async Task<string?> TranslateAsync(
        MediaInfo media,
        SubtitleTranslationRequest request,
        string outputPath,
        IProgress<double> progress,
        List<string> warnings,
        CancellationToken cancellationToken)
    {
        var source = media.Subtitles.FirstOrDefault(track => track.Id == request.SourceSubtitleId);
        if (source is null)
        {
            warnings.Add("The subtitle track chosen for translation was not found.");
            return null;
        }

        if (!translator.CanTranslate(request.SourceLanguage, request.TargetLanguage))
        {
            warnings.Add(
                $"No offline translation model for {request.SourceLanguage} → {request.TargetLanguage} is installed; subtitles were not translated.");
            return null;
        }

        var cues = await subtitleSources.LoadAsync(media.Path, source, null, cancellationToken).ConfigureAwait(false);
        var translated = await translator
            .TranslateCuesAsync(cues, request.SourceLanguage, request.TargetLanguage, progress, cancellationToken)
            .ConfigureAwait(false);
        return await WriteAsync(outputPath, request.TargetLanguage, translated, cancellationToken)
            .ConfigureAwait(false);
    }

    private static async Task<string> WriteAsync(string videoPath, string suffix, IReadOnlyList<SubtitleCue> cues,
        CancellationToken cancellationToken)
    {
        var path = OutputPathHelper.GetSideCarPath(videoPath, suffix);
        await SubtitleWriter.WriteSrtAsync(path, cues, cancellationToken).ConfigureAwait(false);
        return path;
    }
}
