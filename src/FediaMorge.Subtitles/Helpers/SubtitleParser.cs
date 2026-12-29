// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Subtitles.Helpers;

/// <summary>Entry point for reading subtitle files of any supported format.</summary>
public static class SubtitleParser
{
    /// <summary>Maps a file extension to its subtitle format.</summary>
    public static SubtitleFormat? FormatFromExtension(string path)
    {
        return Path.GetExtension(path).ToLowerInvariant() switch
        {
            ".srt" => SubtitleFormat.Srt,
            ".vtt" => SubtitleFormat.WebVtt,
            ".ass" or ".ssa" => SubtitleFormat.Ass,
            _ => null
        };
    }

    /// <summary>Reads and parses a subtitle file, detecting encoding and format.</summary>
    public static async Task<List<SubtitleCue>> ParseFileAsync(string path,
        CancellationToken cancellationToken = default)
    {
        var bytes = await File.ReadAllBytesAsync(path, cancellationToken).ConfigureAwait(false);
        var text = SubtitleTextDecoder.Decode(bytes);
        return Parse(text, FormatFromExtension(path) ?? Detect(text));
    }

    /// <summary>Parses subtitle text in the given format.</summary>
    public static List<SubtitleCue> Parse(string content, SubtitleFormat format)
    {
        return format switch
        {
            SubtitleFormat.Srt => SrtParser.Parse(content),
            SubtitleFormat.WebVtt => VttParser.Parse(content),
            SubtitleFormat.Ass => AssParser.Parse(content),
            _ => throw new ArgumentOutOfRangeException(nameof(format))
        };
    }

    /// <summary>Detects the format from the content's header.</summary>
    public static SubtitleFormat Detect(string content)
    {
        var start = content.TrimStart('﻿', ' ', '\r', '\n', '\t');
        if (start.StartsWith("WEBVTT", StringComparison.Ordinal)) return SubtitleFormat.WebVtt;
        if (start.StartsWith("[Script Info]", StringComparison.OrdinalIgnoreCase)) return SubtitleFormat.Ass;
        return SubtitleFormat.Srt;
    }
}
