// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Globalization;
using System.Text.RegularExpressions;

namespace FediaMorge.Subtitles.Helpers;

/// <summary>Parses and formats subtitle timestamps.</summary>
public static partial class SubtitleTimestamp
{
    private const int MillisecondDigits = 3;

    /// <summary>Parses "01:02:03,456", "01:02:03.456", "02:03.456" (VTT) and "1:02:03.45" (ASS centiseconds).</summary>
    public static TimeSpan Parse(string value)
    {
        var match = Pattern().Match(value);
        if (!match.Success) throw new FormatException($"Invalid subtitle timestamp '{value}'.");

        var hours = match.Groups["hours"].Success ? ParseNumber(match.Groups["hours"].Value) : 0;
        var minutes = ParseNumber(match.Groups["minutes"].Value);
        var seconds = ParseNumber(match.Groups["seconds"].Value);

        // "45" centiseconds and "450" milliseconds both mean 450 ms, so pad the fraction to three digits.
        var fraction = match.Groups["fraction"].Success ? match.Groups["fraction"].Value : "0";
        var milliseconds = ParseNumber(fraction.PadRight(MillisecondDigits, '0')[..MillisecondDigits]);
        return new TimeSpan(0, hours, minutes, seconds, milliseconds);
    }

    /// <summary>Formats as "HH:MM:SS,mmm" (SRT) or "HH:MM:SS.mmm" (WebVTT).</summary>
    public static string Format(TimeSpan time, char fractionSeparator)
    {
        return string.Create(CultureInfo.InvariantCulture,
            $"{(int)time.TotalHours:00}:{time.Minutes:00}:{time.Seconds:00}{fractionSeparator}{time.Milliseconds:000}");
    }

    /// <summary>Matches an SRT/VTT timing line ("start --> end").</summary>
    [GeneratedRegex(
        @"(?<start>(?:\d+:)?\d{1,2}:\d{1,2}(?:[,.]\d{1,3})?)\s*-->\s*(?<end>(?:\d+:)?\d{1,2}:\d{1,2}(?:[,.]\d{1,3})?)")]
    public static partial Regex TimingLine();

    private static int ParseNumber(string digits)
    {
        return int.Parse(digits, CultureInfo.InvariantCulture);
    }

    [GeneratedRegex(@"^\s*(?:(?<hours>\d+):)?(?<minutes>\d{1,2}):(?<seconds>\d{1,2})(?:[,.](?<fraction>\d{1,3}))?")]
    private static partial Regex Pattern();
}
