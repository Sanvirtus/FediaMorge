// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Net;
using System.Text;
using System.Text.RegularExpressions;

namespace FediaMorge.Subtitles.Helpers;

/// <summary>
///     Prepares cue text for machine translation and restores subtitle layout afterwards.
/// </summary>
/// <remarks>
///     Subtitle lines are usually one sentence wrapped over two lines, so lines are joined before translating
///     (translating each half separately produces nonsense) and re-wrapped afterwards. Dialogue cues
///     ("- Hi!\n- Hello.") are translated speaker by speaker. Formatting tags are removed before translation and an
///     all-italic cue is re-wrapped in &lt;i&gt; afterwards. Timestamps are never touched.
/// </remarks>
public static partial class SubtitleTextProcessor
{
    /// <summary>Netflix-style maximum characters per subtitle line.</summary>
    public const int DefaultMaxLineLength = 42;

    private const int MinimumDialogueSpeakers = 2;
    private const string DialoguePrefix = "- ";

    /// <summary>Splits a cue into translatable segments.</summary>
    public static PreparedSubtitleText Prepare(string cueText)
    {
        var trimmed = cueText.Trim();
        var isItalic = trimmed.StartsWith("<i>", StringComparison.OrdinalIgnoreCase) &&
                       trimmed.EndsWith("</i>", StringComparison.OrdinalIgnoreCase);
        var lines = StripFormatting(trimmed)
            .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        var isDialogue = lines.Length > 1 &&
                         lines.Count(line => DialogueDash().IsMatch(line)) >= MinimumDialogueSpeakers;
        return isDialogue
            ? new PreparedSubtitleText(SplitSpeakers(lines), true, isItalic)
            : new PreparedSubtitleText([string.Join(' ', lines)], false, isItalic);
    }

    /// <summary>Rebuilds a cue from translated segments.</summary>
    public static string Restore(PreparedSubtitleText prepared, IReadOnlyList<string> translatedSegments,
        int maxLineLength = DefaultMaxLineLength)
    {
        var text = prepared.IsDialogue
            ? string.Join('\n', translatedSegments.Select(segment => DialoguePrefix + segment.Trim()))
            : Wrap(translatedSegments.Count > 0 ? translatedSegments[0] : string.Empty, maxLineLength);

        return prepared.IsItalic ? $"<i>{text}</i>" : text;
    }

    /// <summary>Removes HTML-like tags, ASS overrides and duplicate whitespace.</summary>
    public static string StripFormatting(string text)
    {
        text = HtmlTag().Replace(text, string.Empty);
        text = AssOverride().Replace(text, string.Empty);
        text = WebUtility.HtmlDecode(text);
        return string.Join('\n', text.Split('\n').Select(line => RepeatedSpaces().Replace(line, " ").Trim()));
    }

    /// <summary>
    ///     Wraps <paramref name="text" /> into two balanced lines when it is longer than <paramref name="maxLineLength" />
    ///     (greedy wrapping into more lines when it cannot fit in two).
    /// </summary>
    public static string Wrap(string text, int maxLineLength = DefaultMaxLineLength)
    {
        text = RepeatedSpaces().Replace(text.Replace('\n', ' '), " ").Trim();
        if (text.Length <= maxLineLength) return text;

        var splitPosition = text.Length <= maxLineLength * 2 ? FindSpaceNearestMiddle(text) : -1;
        return splitPosition > 0
            ? text[..splitPosition] + "\n" + text[(splitPosition + 1)..]
            : WrapGreedy(text, maxLineLength);
    }

    /// <summary>Each line starting with a dash begins a new speaker; other lines continue the previous speaker.</summary>
    private static List<string> SplitSpeakers(string[] lines)
    {
        var speakers = new List<string>();
        foreach (var line in lines)
        {
            if (DialogueDash().IsMatch(line) || speakers.Count == 0)
                speakers.Add(DialogueDash().Replace(line, string.Empty));
            else speakers[^1] += " " + line;
        }

        return speakers;
    }

    private static int FindSpaceNearestMiddle(string text)
    {
        var middle = text.Length / 2;
        for (var distance = 0; distance < middle; distance++)
        {
            if (middle + distance < text.Length && text[middle + distance] == ' ') return middle + distance;
            if (middle - distance > 0 && text[middle - distance] == ' ') return middle - distance;
        }

        return -1;
    }

    private static string WrapGreedy(string text, int maxLineLength)
    {
        var builder = new StringBuilder();
        var currentLineLength = 0;
        foreach (var word in text.Split(' '))
        {
            if (currentLineLength > 0)
            {
                var fits = currentLineLength + 1 + word.Length <= maxLineLength;
                builder.Append(fits ? ' ' : '\n');
                currentLineLength = fits ? currentLineLength + 1 : 0;
            }

            builder.Append(word);
            currentLineLength += word.Length;
        }

        return builder.ToString();
    }

    [GeneratedRegex(@"^\s*[-–—]\s*")]
    private static partial Regex DialogueDash();

    [GeneratedRegex(@"</?[a-zA-Z][^>]*>")]
    private static partial Regex HtmlTag();

    [GeneratedRegex(@"\{\\[^}]*\}")]
    private static partial Regex AssOverride();

    [GeneratedRegex(@"[ \t]+")]
    private static partial Regex RepeatedSpaces();
}
