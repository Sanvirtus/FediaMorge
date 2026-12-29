// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Text;

namespace FediaMorge.Subtitles.Helpers;

/// <summary>Parses SubRip (.srt) subtitles.</summary>
public static class SrtParser
{
    /// <summary>Parses SRT text into normalized cues.</summary>
    public static List<SubtitleCue> Parse(string content)
    {
        var cues = new List<SubtitleCue>();
        var lines = SubtitleTextDecoder.SplitLines(content);
        for (var lineIndex = 0; lineIndex < lines.Length; lineIndex++)
        {
            var timing = SubtitleTimestamp.TimingLine().Match(lines[lineIndex]);
            if (!timing.Success) continue;

            var textEnd = ReadCueText(lines, lineIndex + 1, out var text);
            cues.Add(new SubtitleCue(
                SubtitleTimestamp.Parse(timing.Groups["start"].Value),
                SubtitleTimestamp.Parse(timing.Groups["end"].Value),
                text));
            lineIndex = textEnd - 1;
        }

        return SubtitleCueList.Normalize(cues);
    }

    /// <summary>
    ///     Collects text lines until a blank line (or, in sloppy files, the next timing line).
    ///     Returns the index of the first line after the text.
    /// </summary>
    private static int ReadCueText(string[] lines, int firstTextLine, out string text)
    {
        var builder = new StringBuilder();
        var lineIndex = firstTextLine;
        for (; lineIndex < lines.Length; lineIndex++)
        {
            var line = lines[lineIndex];
            if (line.Trim().Length == 0 || SubtitleTimestamp.TimingLine().IsMatch(line)) break;
            if (builder.Length > 0) builder.Append('\n');
            builder.Append(line.TrimEnd());
        }

        text = builder.ToString();
        return lineIndex;
    }
}
