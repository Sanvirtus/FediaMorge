// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Globalization;
using System.Text;

namespace FediaMorge.Subtitles.Helpers;

/// <summary>Serializes cues to SRT or WebVTT.</summary>
public static class SubtitleWriter
{
    private const string WindowsLineBreak = "\r\n";

    /// <summary>Formats cues as SubRip text (CRLF line endings, 1-based cue numbers).</summary>
    public static string ToSrt(IReadOnlyList<SubtitleCue> cues)
    {
        var builder = new StringBuilder();
        for (var cueIndex = 0; cueIndex < cues.Count; cueIndex++)
        {
            var cue = cues[cueIndex];
            builder.Append((cueIndex + 1).ToString(CultureInfo.InvariantCulture)).Append(WindowsLineBreak);
            builder.Append(SubtitleTimestamp.Format(cue.Start, ',')).Append(" --> ")
                .Append(SubtitleTimestamp.Format(cue.End, ',')).Append(WindowsLineBreak);
            builder.Append(cue.Text.Replace("\n", WindowsLineBreak, StringComparison.Ordinal)).Append(WindowsLineBreak)
                .Append(WindowsLineBreak);
        }

        return builder.ToString();
    }

    /// <summary>Formats cues as WebVTT text.</summary>
    public static string ToVtt(IReadOnlyList<SubtitleCue> cues)
    {
        var builder = new StringBuilder("WEBVTT\n\n");
        foreach (var cue in cues)
        {
            builder.Append(SubtitleTimestamp.Format(cue.Start, '.')).Append(" --> ")
                .Append(SubtitleTimestamp.Format(cue.End, '.')).Append('\n');
            builder.Append(cue.Text.Replace("&", "&amp;", StringComparison.Ordinal)).Append("\n\n");
        }

        return builder.ToString();
    }

    /// <summary>Writes cues as a UTF-8 .srt file (with BOM, which old players need to detect UTF-8).</summary>
    public static Task WriteSrtAsync(string path, IReadOnlyList<SubtitleCue> cues,
        CancellationToken cancellationToken = default)
    {
        return File.WriteAllTextAsync(path, ToSrt(cues), new UTF8Encoding(true), cancellationToken);
    }
}
