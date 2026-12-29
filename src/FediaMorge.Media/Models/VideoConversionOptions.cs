// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Media.Models;

/// <summary>Everything needed to convert one video file.</summary>
public sealed record VideoConversionOptions
{
    /// <summary>The file to convert.</summary>
    public required string InputPath { get; init; }

    /// <summary>The target format (one of <c>MediaFormats.VideoTargets</c>).</summary>
    public required MediaFormat Target { get; init; }

    /// <summary>Output path; when null a "<c>name_converted.ext</c>" file is created next to the input.</summary>
    public string? OutputPath { get; init; }

    /// <summary>Which audio tracks to keep.</summary>
    public TrackSelection Audio { get; init; } = TrackSelection.All;

    /// <summary>Which subtitle tracks to keep (written as side-car .srt files).</summary>
    public TrackSelection Subtitles { get; init; } = TrackSelection.All;

    /// <summary>Optional offline subtitle translation.</summary>
    public SubtitleTranslationRequest? Translation { get; init; }

    /// <summary>Pass compressed streams straight through when the target accepts them (much faster).</summary>
    public bool PreferStreamCopy { get; init; } = true;

    /// <summary>Optional pause/resume control for the running conversion.</summary>
    public ConversionPauseSignal? PauseSignal { get; init; }

    /// <summary>Use GPU encoders/decoders when Media Foundation offers them.</summary>
    public bool UseHardwareAcceleration { get; init; } = true;
}
