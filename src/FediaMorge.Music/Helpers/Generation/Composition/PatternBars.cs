// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Music.Helpers.Generation.Composition;

/// <summary>
///     Splits a rhythm pattern into bars. Bars are separated by <c>/</c>, and an empty bar repeats the one before it,
///     so <c>R...5... / / / R.5.1.7.</c> is three plain bars and a turnaround.
/// </summary>
public static class PatternBars
{
    private const char BarSeparator = '/';

    /// <summary>The bars of <paramref name="pattern" />.</summary>
    public static string[] Split(string pattern)
    {
        var bars = pattern.Split(BarSeparator, StringSplitOptions.TrimEntries);
        for (var bar = 1; bar < bars.Length; bar++)
        {
            if (bars[bar].Length == 0)
                bars[bar] = bars[bar - 1];
        }

        return bars;
    }
}
