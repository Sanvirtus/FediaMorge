// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Common.Helpers;

/// <summary>Maps a 0..1 sub-task progress onto a slice [start, start + span] of the overall conversion progress.</summary>
/// <param name="target">Receiver of the overall progress (may be null).</param>
/// <param name="stage">Stage reported with every update.</param>
/// <param name="start">Overall progress when the sub-task begins.</param>
/// <param name="span">Share of the overall progress covered by the sub-task.</param>
public sealed class StageProgress(
    IProgress<ConversionProgress>? target,
    ConversionStage stage,
    double start,
    double span) : IProgress<double>
{
    /// <inheritdoc />
    public void Report(double value)
    {
        target?.Report(new ConversionProgress(start + Math.Clamp(value, 0, 1) * span, stage));
    }
}
