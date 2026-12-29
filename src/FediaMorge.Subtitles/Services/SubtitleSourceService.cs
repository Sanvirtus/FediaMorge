// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Common.Helpers;
using FediaMorge.Subtitles.Helpers;
using FediaMorge.Subtitles.Helpers.Containers;

namespace FediaMorge.Subtitles.Services;

/// <summary>
///     Finds the text subtitles that belong to a video (embedded MKV/MP4 tracks and side-car files) and loads their cues.
/// </summary>
public sealed class SubtitleSourceService : ISubtitleSourceService
{
    private static readonly string[] SideCarExtensions = [".srt", ".vtt", ".ass", ".ssa"];
    private static readonly char[] FileNameSeparators = ['.', '_', '-', ' '];

    /// <inheritdoc />
    public Task<IReadOnlyList<SubtitleTrackInfo>> DiscoverAsync(string videoPath,
        CancellationToken cancellationToken = default)
    {
        return Task.Run(() => Discover(videoPath), cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<SubtitleCue>> LoadAsync(
        string videoPath,
        SubtitleTrackInfo track,
        IProgress<double>? progress = null,
        CancellationToken cancellationToken = default)
    {
        if (track.Origin == SubtitleOrigin.SideCar)
            return await SubtitleParser.ParseFileAsync(track.FilePath!, cancellationToken).ConfigureAwait(false);

        return await Task.Run(
            () => MatroskaSubtitleReader.IsMatroska(videoPath)
                ? MatroskaSubtitleReader.ExtractCues(videoPath, track.ContainerTrackNumber, progress, cancellationToken)
                : Mp4SubtitleReader.ExtractCues(videoPath, track.ContainerTrackNumber, cancellationToken),
            cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Side-car files: same folder, name starts with the video's name ("movie.en.srt", "movie.forced.ass").</summary>
    public static IEnumerable<string> FindSideCarFiles(string videoPath)
    {
        var directory = Path.GetDirectoryName(Path.GetFullPath(videoPath));
        if (directory is null || !Directory.Exists(directory)) return [];
        var baseName = Path.GetFileNameWithoutExtension(videoPath);

        return Directory.EnumerateFiles(directory, baseName + "*")
            .Where(file => SideCarExtensions.Contains(Path.GetExtension(file), StringComparer.OrdinalIgnoreCase))
            .Where(file => IsNamedAfterVideo(Path.GetFileNameWithoutExtension(file), baseName))
            .Order(StringComparer.OrdinalIgnoreCase);
    }

    /// <summary>Extracts the language from "movie.en.srt", "movie.eng.forced.srt" or "movie_de.srt".</summary>
    public static string? LanguageFromFileName(string videoPath, string subtitlePath)
    {
        var baseName = Path.GetFileNameWithoutExtension(videoPath);
        var subtitleName = Path.GetFileNameWithoutExtension(subtitlePath);
        if (subtitleName.Length <= baseName.Length) return null;

        return subtitleName[baseName.Length..]
            .Split(FileNameSeparators, StringSplitOptions.RemoveEmptyEntries)
            .Select(LanguageCodes.Normalize)
            .FirstOrDefault(language => language is not null);
    }

    private static IReadOnlyList<SubtitleTrackInfo> Discover(string videoPath)
    {
        var tracks = new List<SubtitleTrackInfo>();
        foreach (var embedded in ReadEmbeddedTracks(videoPath))
        {
            var language = LanguageCodes.Normalize(embedded.Language) ?? embedded.Language;
            tracks.Add(new SubtitleTrackInfo(tracks.Count, SubtitleOrigin.Embedded, FriendlyCodecName(embedded.Codec),
                language, embedded.Name, embedded.IsDefault, embedded.TrackNumber));
        }

        foreach (var file in FindSideCarFiles(videoPath))
        {
            var codec = Path.GetExtension(file).TrimStart('.').ToUpperInvariant();
            tracks.Add(new SubtitleTrackInfo(tracks.Count, SubtitleOrigin.SideCar, codec,
                LanguageFromFileName(videoPath, file), null, false, FilePath: file));
        }

        return tracks;
    }

    /// <summary>A damaged container must not prevent playback or conversion; it simply yields no embedded tracks.</summary>
    private static IReadOnlyList<ContainerSubtitleTrack> ReadEmbeddedTracks(string videoPath)
    {
        try
        {
            if (MatroskaSubtitleReader.IsMatroska(videoPath)) return MatroskaSubtitleReader.ListTracks(videoPath);
            if (Mp4SubtitleReader.IsMp4(videoPath)) return Mp4SubtitleReader.ListTracks(videoPath);
        }
        catch (Exception exception) when (exception is IOException or InvalidDataException or EndOfStreamException
                                              or UnauthorizedAccessException)
        {
            // Fall through: no embedded tracks.
        }

        return [];
    }

    private static bool IsNamedAfterVideo(string subtitleName, string videoBaseName)
    {
        return subtitleName.Length == videoBaseName.Length ||
               FileNameSeparators.Contains(subtitleName[videoBaseName.Length]);
    }

    private static string FriendlyCodecName(string codec)
    {
        return codec switch
        {
            "S_TEXT/UTF8" or "S_TEXT/ASCII" => "SRT",
            "S_TEXT/ASS" => "ASS",
            "S_TEXT/SSA" => "SSA",
            "S_TEXT/WEBVTT" or "wvtt" => "WebVTT",
            "tx3g" or "text" => "MP4 text",
            _ => codec
        };
    }
}
