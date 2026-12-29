// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.FFmpeg.Models;

/// <summary>What ffprobe says about a file or a stream.</summary>
/// <param name="Duration">The length, or null for a live stream.</param>
/// <param name="Video">The first real video stream; a cover picture does not count.</param>
/// <param name="Audio">All audio tracks.</param>
/// <param name="CoverStreamIndex">The stream with the cover picture, or null.</param>
/// <param name="Tags">Title, artist and so on, by lower-case name.</param>
public sealed record MediaDescription(
    TimeSpan? Duration,
    VideoTrackInfo? Video,
    IReadOnlyList<AudioTrackInfo> Audio,
    int? CoverStreamIndex,
    IReadOnlyDictionary<string, string> Tags);
