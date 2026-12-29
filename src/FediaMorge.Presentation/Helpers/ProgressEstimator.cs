// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Diagnostics;
using FediaMorge.Common.Services;

namespace FediaMorge.Presentation.Helpers;

/// <summary>
///     Turns a 0..1 progress value into "37.4 % · 05:12 elapsed · about 08:40 left". Paused time is not counted, and the
///     remaining-time estimate is smoothed so it does not jump with every update.
/// </summary>
public sealed class ProgressEstimator
{
    // Below this much progress or time the estimate is mostly noise, so "estimating…" is shown instead.
    private const double MinimumFractionForEstimate = 0.002;

    // Weight of the newest estimate in the exponential moving average (lower = calmer).
    private const double SmoothingWeight = 0.15;
    private static readonly TimeSpan MinimumTimeForEstimate = TimeSpan.FromSeconds(3);

    private readonly Stopwatch _activeTime = new();
    private double? _smoothedRemainingSeconds;

    /// <summary>Time spent converting, excluding pauses.</summary>
    public TimeSpan Elapsed => _activeTime.Elapsed;

    /// <summary>Starts measuring a new conversion.</summary>
    public void Start()
    {
        _smoothedRemainingSeconds = null;
        _activeTime.Restart();
    }

    /// <summary>Stops the clock while paused.</summary>
    public void Pause()
    {
        _activeTime.Stop();
    }

    /// <summary>Restarts the clock after a pause.</summary>
    public void Resume()
    {
        _activeTime.Start();
    }

    /// <summary>Stops measuring.</summary>
    public void Stop()
    {
        _activeTime.Stop();
    }

    /// <summary>Estimated time left, or null while there is not enough data yet.</summary>
    public TimeSpan? EstimateRemaining(double fraction)
    {
        if (fraction < MinimumFractionForEstimate || Elapsed < MinimumTimeForEstimate) return null;

        // Linear extrapolation: the remaining part takes as long per percent as the part already done.
        var rawSeconds = Elapsed.TotalSeconds * (1 - fraction) / fraction;
        _smoothedRemainingSeconds = _smoothedRemainingSeconds is { } previous
            ? previous + SmoothingWeight * (rawSeconds - previous)
            : rawSeconds;
        return TimeSpan.FromSeconds(Math.Max(0, _smoothedRemainingSeconds.Value));
    }

    /// <summary>One-line description for the UI.</summary>
    public string Describe(double fraction, bool isPaused)
    {
        var localization = LocalizationService.Instance;
        var percent = DisplayFormatter.PercentPrecise(fraction);
        var elapsed = DisplayFormatter.Time(Elapsed);
        if (isPaused) return localization.Format("Progress_Paused", percent, elapsed);

        if (fraction >= 1) return $"{percent} · {elapsed}"; // nothing is left

        var remaining = EstimateRemaining(fraction);
        return remaining is { } left
            ? localization.Format("Progress_Detail", percent, elapsed, DisplayFormatter.Time(left))
            : localization.Format("Progress_Estimating", percent, elapsed);
    }
}
