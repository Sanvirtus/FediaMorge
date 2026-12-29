// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Net;
using System.Text;
using System.Text.RegularExpressions;

namespace FediaMorge.Subtitles.Helpers;

/// <summary>Parses WebVTT (.vtt) subtitles.</summary>
public static partial class VttParser
{
    private static readonly string[] MetadataBlockPrefixes = ["NOTE", "STYLE", "REGION"];
    private static readonly string[] KeptFormattingTags = ["i", "b", "u"];

    /// <summary>Parses WebVTT text into normalized cues.</summary>
    public static List<SubtitleCue> Parse(string content)
    {
        var cues = new List<SubtitleCue>();
        var lines = SubtitleTextDecoder.SplitLines(content);
        for (var lineIndex = 0; lineIndex < lines.Length; lineIndex++)
        {
            if (IsMetadataBlock(lines[lineIndex]))
            {
                lineIndex = SkipBlock(lines, lineIndex);
                continue;
            }

            var timing = SubtitleTimestamp.TimingLine().Match(lines[lineIndex]);
            if (!timing.Success) continue;

            var text = new StringBuilder();
            var textLine = lineIndex + 1;
            for (; textLine < lines.Length && lines[textLine].Trim().Length > 0; textLine++)
            {
                if (text.Length > 0) text.Append('\n');
                text.Append(CleanMarkup(lines[textLine].TrimEnd()));
            }

            cues.Add(new SubtitleCue(
                SubtitleTimestamp.Parse(timing.Groups["start"].Value),
                SubtitleTimestamp.Parse(timing.Groups["end"].Value),
                text.ToString()));
            lineIndex = textLine;
        }

        return SubtitleCueList.Normalize(cues);
    }

    /// <summary>Removes WebVTT-only markup (voice/class/timestamp tags) but keeps &lt;i&gt;, &lt;b&gt;, &lt;u&gt;.</summary>
    public static string CleanMarkup(string text)
    {
        text = Tag().Replace(text, tagMatch =>
        {
            var tagName = tagMatch.Groups["name"].Value.ToLowerInvariant();
            return KeptFormattingTags.Contains(tagName) ? $"<{tagMatch.Groups["close"].Value}{tagName}>" : string.Empty;
        });
        return WebUtility.HtmlDecode(text);
    }

    private static bool IsMetadataBlock(string line)
    {
        return MetadataBlockPrefixes.Any(prefix => line.StartsWith(prefix, StringComparison.Ordinal));
    }

    /// <summary>Returns the index of the last line of the block that starts at <paramref name="blockStart" />.</summary>
    private static int SkipBlock(string[] lines, int blockStart)
    {
        var lastLine = blockStart;
        while (lastLine + 1 < lines.Length && lines[lastLine + 1].Trim().Length > 0) lastLine++;
        return lastLine;
    }

    [GeneratedRegex(@"<(?<close>/?)(?<name>[a-zA-Z]+|\d[\d:.]*)[^>]*>")]
    private static partial Regex Tag();
}
