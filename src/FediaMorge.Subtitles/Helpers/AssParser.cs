// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Text.RegularExpressions;

namespace FediaMorge.Subtitles.Helpers;

/// <summary>Parses the dialogue events of Advanced SubStation Alpha (.ass/.ssa) subtitles.</summary>
public static partial class AssParser
{
    private const string FormatPrefix = "Format:";
    private const string DialoguePrefix = "Dialogue:";
    private const string EventsSection = "[Events]";

    private static readonly string[] DefaultEventFormat =
        ["layer", "start", "end", "style", "name", "marginl", "marginr", "marginv", "effect", "text"];

    /// <summary>Parses ASS/SSA text into normalized cues (styling is dropped, italics/bold are kept).</summary>
    public static List<SubtitleCue> Parse(string content)
    {
        var cues = new List<SubtitleCue>();
        string[]? eventFormat = null;
        var inEventsSection = false;

        foreach (var rawLine in SubtitleTextDecoder.SplitLines(content))
        {
            var line = rawLine.Trim();
            if (line.StartsWith('['))
            {
                inEventsSection = line.Equals(EventsSection, StringComparison.OrdinalIgnoreCase);
                continue;
            }

            if (!inEventsSection) continue;
            if (line.StartsWith(FormatPrefix, StringComparison.OrdinalIgnoreCase))
            {
                eventFormat = line[FormatPrefix.Length..].Split(',').Select(field => field.Trim().ToLowerInvariant())
                    .ToArray();
                continue;
            }

            if (line.StartsWith(DialoguePrefix, StringComparison.OrdinalIgnoreCase) &&
                TryParseDialogue(line, eventFormat ?? DefaultEventFormat, out var cue))
                cues.Add(cue);
        }

        return SubtitleCueList.Normalize(cues);
    }

    /// <summary>Converts ASS dialogue text to plain text: \N line breaks, &lt;i&gt;/&lt;b&gt; tags, other overrides removed.</summary>
    public static string ToPlainText(string text)
    {
        text = text
            .Replace("\\N", "\n", StringComparison.Ordinal)
            .Replace("\\n", "\n", StringComparison.Ordinal)
            .Replace("\\h", " ", StringComparison.Ordinal);
        text = OverrideBlock().Replace(text, overrideMatch => OverrideToTag(overrideMatch.Value));
        return text.Trim();
    }

    private static string OverrideToTag(string overrideBlock)
    {
        return overrideBlock switch
        {
            _ when overrideBlock.Contains("\\i1", StringComparison.Ordinal) => "<i>",
            _ when overrideBlock.Contains("\\i0", StringComparison.Ordinal) => "</i>",
            _ when overrideBlock.Contains("\\b1", StringComparison.Ordinal) => "<b>",
            _ when overrideBlock.Contains("\\b0", StringComparison.Ordinal) => "</b>",
            _ => string.Empty
        };
    }

    private static bool TryParseDialogue(string line, string[] eventFormat, out SubtitleCue cue)
    {
        cue = null!;

        // The text field is last and may itself contain commas, so split into at most N fields.
        var fields = line[DialoguePrefix.Length..].Split(',', eventFormat.Length);
        var startField = Array.IndexOf(eventFormat, "start");
        var endField = Array.IndexOf(eventFormat, "end");
        var textField = Array.IndexOf(eventFormat, "text");
        if (fields.Length < eventFormat.Length || startField < 0 || endField < 0 || textField < 0) return false;

        cue = new SubtitleCue(
            SubtitleTimestamp.Parse(fields[startField].Trim()),
            SubtitleTimestamp.Parse(fields[endField].Trim()),
            ToPlainText(fields[textField]));
        return true;
    }

    [GeneratedRegex(@"\{[^}]*\}")]
    private static partial Regex OverrideBlock();
}
