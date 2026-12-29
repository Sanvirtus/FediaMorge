// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Globalization;
using FediaMorge.Common.Services;

namespace FediaMorge.Presentation.Helpers;

/// <summary>Human-readable time and size strings in the current UI culture.</summary>
public static class DisplayFormatter
{
    private const double BytesPerKilobyte = 1024;
    private static readonly string[] SizeUnits = ["B", "KB", "MB", "GB", "TB"];

    private static CultureInfo Culture => LocalizationService.Instance.Culture;

    /// <summary>"1:02:03" or "02:03".</summary>
    public static string Time(TimeSpan time)
    {
        return time.TotalHours >= 1
            ? time.ToString(@"h\:mm\:ss", Culture)
            : time.ToString(@"mm\:ss", Culture);
    }

    /// <summary>"12.3 MB".</summary>
    public static string FileSize(long bytes)
    {
        double size = bytes;
        var unit = 0;
        while (size >= BytesPerKilobyte && unit < SizeUnits.Length - 1)
        {
            size /= BytesPerKilobyte;
            unit++;
        }

        return string.Format(Culture, unit == 0 ? "{0:0} {1}" : "{0:0.#} {1}", size, SizeUnits[unit]);
    }

    /// <summary>"42.7 %" — one decimal so long conversions visibly move.</summary>
    public static string PercentPrecise(double fraction)
    {
        return string.Format(Culture, "{0:0.0} %", Math.Clamp(fraction, 0, 1) * 100);
    }

    /// <summary>"42 %".</summary>
    public static string Percent(double fraction)
    {
        return string.Format(Culture, "{0:0} %", fraction * 100);
    }
}
