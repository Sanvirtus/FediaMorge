// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Text.RegularExpressions;

namespace FediaMorge.Translation.Helpers;

/// <summary>
///     Splits subtitle text into sentences. OPUS-MT models are trained on single sentences: given two at once, they
///     often translate only one of them and silently drop the other.
/// </summary>
internal static partial class SentenceSplitter
{
    /// <summary>Returns the sentences of <paramref name="text" />, in order and without surrounding spaces.</summary>
    public static IReadOnlyList<string> Split(string text)
    {
        return SentenceBreak().Split(text).Select(sentence => sentence.Trim()).Where(sentence => sentence.Length > 0)
            .ToList();
    }

    // A break follows ". ! ? ؟ ।" (and closing quotes) before a space, unless a lowercase letter comes next, the dots are
    // an ellipsis, or the word is an initial or a common title ("J. Smith", "Mr. Smith"). Greek
    // questions end with ";". Chinese, Japanese and Burmese end sentences without a space.
    [GeneratedRegex("""
                    (?<=[!?؟।۔]["'”’»)]*)\s+(?!\p{Ll})
                    |(?<=(?<!\.)\.["'”’»)]*)(?<!\b(?:\p{L}|Mr|Mrs|Ms|Dr|St|Prof|Sr|Jr|vs|No|Lt|Sgt|Capt|Col|Gen|Rev|Hr|Fr|Sra|Dra|Mme)\.)\s+(?!\p{Ll})
                    |(?<=\p{IsGreek}[;\u037E]["'”’»)]*)\s+(?!\p{Ll})
                    |(?<=[。！？။]["'”’」』）]*)(?!["'”’」』）。！？။]|$)
                    """, RegexOptions.IgnorePatternWhitespace)]
    private static partial Regex SentenceBreak();
}
