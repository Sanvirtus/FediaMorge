// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Media.Models;

/// <summary>Everything FediaMorge knows about a video file.</summary>
/// <param name="Path">The inspected file.</param>
/// <param name="Duration">Playback duration (zero when unknown).</param>
/// <param name="Video">The first video stream, or null for audio-only files.</param>
/// <param name="Audio">All audio tracks.</param>
/// <param name="Subtitles">Readable text subtitle tracks (embedded and side-car).</param>
public sealed record MediaInfo(
    string Path,
    TimeSpan Duration,
    VideoTrackInfo? Video,
    IReadOnlyList<AudioTrackInfo> Audio,
    IReadOnlyList<SubtitleTrackInfo> Subtitles);
