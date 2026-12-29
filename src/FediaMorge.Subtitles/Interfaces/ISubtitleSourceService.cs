// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Subtitles.Interfaces;

/// <summary>Finds and loads the text subtitles that belong to a video.</summary>
public interface ISubtitleSourceService
{
    /// <summary>Lists embedded MKV/MP4 text tracks followed by side-car files. Never throws for damaged containers.</summary>
    Task<IReadOnlyList<SubtitleTrackInfo>> DiscoverAsync(string videoPath,
        CancellationToken cancellationToken = default);

    /// <summary>Loads all cues of <paramref name="track" /> (scans the container for embedded tracks).</summary>
    Task<IReadOnlyList<SubtitleCue>> LoadAsync(
        string videoPath,
        SubtitleTrackInfo track,
        IProgress<double>? progress = null,
        CancellationToken cancellationToken = default);
}
