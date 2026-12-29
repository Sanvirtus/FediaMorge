// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Subtitles.Helpers;

/// <summary>Helpers for ordered cue lists.</summary>
public static class SubtitleCueList
{
    private static readonly TimeSpan MaximumFallbackDuration = TimeSpan.FromSeconds(5);
    private static readonly TimeSpan MinimumFallbackDuration = TimeSpan.FromMilliseconds(500);

    /// <summary>
    ///     Index of the first cue that ends after <paramref name="position" /> (binary search; cues sorted by start).
    ///     Returns <c>cues.Count</c> when every cue has ended.
    /// </summary>
    public static int FindFirstNotEnded(IReadOnlyList<SubtitleCue> cues, TimeSpan position)
    {
        int lowerBound = 0, upperBound = cues.Count;
        while (lowerBound < upperBound)
        {
            var middle = (lowerBound + upperBound) / 2;
            if (cues[middle].End <= position) lowerBound = middle + 1;
            else upperBound = middle;
        }

        return lowerBound;
    }

    /// <summary>Indices of all cues visible at <paramref name="position" />.</summary>
    public static IEnumerable<int> ActiveIndices(IReadOnlyList<SubtitleCue> cues, TimeSpan position)
    {
        for (var cueIndex = FindFirstNotEnded(cues, position);
             cueIndex < cues.Count && cues[cueIndex].Start <= position;
             cueIndex++)
        {
            if (cues[cueIndex].IsActiveAt(position))
                yield return cueIndex;
        }
    }

    /// <summary>
    ///     Sorts cues, drops empty ones and gives zero-length cues a sensible duration.
    ///     Timestamps of well-formed cues are never changed.
    /// </summary>
    public static List<SubtitleCue> Normalize(IEnumerable<SubtitleCue> cues)
    {
        var sorted = cues.Where(cue => !string.IsNullOrWhiteSpace(cue.Text)).OrderBy(cue => cue.Start).ToList();
        for (var cueIndex = 0; cueIndex < sorted.Count; cueIndex++)
        {
            if (sorted[cueIndex].End > sorted[cueIndex].Start) continue;
            var nextStart = cueIndex + 1 < sorted.Count ? sorted[cueIndex + 1].Start : TimeSpan.MaxValue;
            sorted[cueIndex] = sorted[cueIndex] with { End = FallbackEnd(sorted[cueIndex].Start, nextStart) };
        }

        return sorted;
    }

    /// <summary>Ends a cue at the next cue, but shows it for at most 5 and at least 0.5 seconds.</summary>
    private static TimeSpan FallbackEnd(TimeSpan start, TimeSpan nextStart)
    {
        var latestEnd = start + MaximumFallbackDuration;
        var end = nextStart < latestEnd ? nextStart : latestEnd;
        return end - start < MinimumFallbackDuration ? start + MinimumFallbackDuration : end;
    }
}
