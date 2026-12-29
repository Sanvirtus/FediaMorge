// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Text;

namespace FediaMorge.Translation.Helpers;

/// <summary>
///     Writes Serbian Cyrillic in Latin letters (a fixed letter-by-letter rule). The Latin output of the OPUS-MT model
///     has damaged letters ("pomoæ" for "pomoć"), its Cyrillic output is clean.
/// </summary>
internal static class SerbianTransliterator
{
    private static readonly Dictionary<char, string> LatinLetters = new()
    {
        ['а'] = "a", ['б'] = "b", ['в'] = "v", ['г'] = "g", ['д'] = "d", ['ђ'] = "đ", ['е'] = "e", ['ж'] = "ž",
        ['з'] = "z", ['и'] = "i", ['ј'] = "j", ['к'] = "k", ['л'] = "l", ['љ'] = "lj", ['м'] = "m", ['н'] = "n",
        ['њ'] = "nj", ['о'] = "o", ['п'] = "p", ['р'] = "r", ['с'] = "s", ['т'] = "t", ['ћ'] = "ć", ['у'] = "u",
        ['ф'] = "f", ['х'] = "h", ['ц'] = "c", ['ч'] = "č", ['џ'] = "dž", ['ш'] = "š"
    };

    /// <summary>Converts Cyrillic letters; everything else stays as it is.</summary>
    public static string ToLatin(string text)
    {
        var builder = new StringBuilder(text.Length);
        foreach (var letter in text)
        {
            if (!LatinLetters.TryGetValue(char.ToLowerInvariant(letter), out var latin)) builder.Append(letter);
            else if (char.IsUpper(letter)) builder.Append(char.ToUpperInvariant(latin[0])).Append(latin.AsSpan(1));
            else builder.Append(latin);
        }

        return builder.ToString();
    }
}
