// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Globalization;

namespace FediaMorge.FFmpeg.Helpers;

/// <summary>The arguments that name an input for ffmpeg.</summary>
internal static class InputArguments
{
    /// <summary>A web stream may use nothing but the web, so that a playlist cannot make ffmpeg open local files.</summary>
    private const string StreamProtocols = "http,https,httpproxy,tcp,tls,crypto";

    /// <summary>Quiet, and never waiting for keys.</summary>
    public static IReadOnlyList<string> Common { get; } = ["-nostdin", "-hide_banner", "-v", "error"];

    /// <summary>The file or web stream <paramref name="location" />, read from <paramref name="start" />.</summary>
    public static IEnumerable<string> For(string location, TimeSpan start = default)
    {
        if (IsStream(location))
        {
            return
            [
                "-protocol_whitelist", StreamProtocols, "-reconnect", "1", "-reconnect_streamed", "1",
                "-reconnect_delay_max", "5", "-i", location
            ];
        }

        var seek = start > TimeSpan.Zero ? new[] { "-ss", Seconds(start) } : [];
        return [.. seek, "-i", FileAddress(location)];
    }

    /// <summary>The input argument of ffprobe.</summary>
    public static IEnumerable<string> ForInspector(string location)
    {
        return IsStream(location) ? ["-protocol_whitelist", StreamProtocols, location] : [FileAddress(location)];
    }

    /// <summary>A time in seconds, written the way ffmpeg reads it.</summary>
    public static string Seconds(TimeSpan time)
    {
        return Number(time.TotalSeconds);
    }

    /// <summary>A number, written the way ffmpeg reads it.</summary>
    public static string Number(double value)
    {
        return value.ToString("0.######", CultureInfo.InvariantCulture);
    }

    /// <summary>The prefix keeps names such as "concat:a" or "-x" from being read as something else than a file.</summary>
    public static string FileAddress(string path)
    {
        return "file:" + Path.GetFullPath(path);
    }

    private static bool IsStream(string location)
    {
        return location.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
               location.StartsWith("https://", StringComparison.OrdinalIgnoreCase);
    }
}
