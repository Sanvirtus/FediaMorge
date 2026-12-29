// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Subtitles.Models;

/// <summary>A text subtitle track found inside a container.</summary>
/// <param name="TrackNumber">Container track number (MKV TrackNumber / MP4 track_ID).</param>
/// <param name="Codec">Codec id, e.g. "S_TEXT/UTF8", "S_TEXT/ASS", "tx3g".</param>
/// <param name="Language">Language as stored in the container (e.g. "eng", "de").</param>
/// <param name="Name">Track title, if any.</param>
/// <param name="IsDefault">Whether the track is flagged as default/enabled.</param>
public sealed record ContainerSubtitleTrack(
    long TrackNumber,
    string Codec,
    string? Language,
    string? Name,
    bool IsDefault);
