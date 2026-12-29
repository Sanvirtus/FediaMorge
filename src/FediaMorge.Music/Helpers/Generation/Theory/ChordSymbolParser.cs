// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Music.Models.Generation;

namespace FediaMorge.Music.Helpers.Generation.Theory;

/// <summary>
///     Parses Roman-numeral chord symbols relative to the major scale of the key, the standard analysis convention:
///     <c>I ii iii IV V vi vii°</c>, flats and sharps for borrowed roots (<c>bVII</c>, <c>bVI</c>, <c>#iv°</c>), upper
///     case = major triad, lower case = minor, plus a quality suffix:
///     <c>
///         7 maj7 9 maj9 6 add9 sus2 sus4 7sus4 ° °7 ø7 +
///         5
///     </c>
///     (the last is a power chord: root and fifth only).
/// </summary>
public static class ChordSymbolParser
{
    private const string NumeralLetters = "IViv";
    private const int MinorThird = 3;
    private const int MajorThird = 4;
    private static readonly int[] MajorDegrees = [0, 2, 4, 5, 7, 9, 11];

    /// <summary>Parses one symbol such as <c>bVII7</c> or <c>ii°</c>.</summary>
    /// <exception cref="FormatException">The symbol is not a valid chord.</exception>
    public static Chord Parse(string symbol)
    {
        var position = 0;
        var accidental = 0;
        while (position < symbol.Length && symbol[position] is 'b' or '#')
        {
            accidental += symbol[position] == 'b' ? -1 : 1;
            position++;
        }

        var start = position;
        while (position < symbol.Length && NumeralLetters.Contains(symbol[position])) position++;
        if (position == start) throw new FormatException($"Bad chord numeral '{symbol}'");
        var numeral = symbol[start..position];
        var degree = numeral.ToUpperInvariant() switch
        {
            "I" => 1, "II" => 2, "III" => 3, "IV" => 4, "V" => 5, "VI" => 6, "VII" => 7,
            _ => throw new FormatException($"Bad chord numeral '{symbol}'")
        };

        var third = char.IsUpper(numeral[0]) ? MajorThird : MinorThird;
        return new Chord(MajorDegrees[degree - 1] + accidental, Intervals(symbol, symbol[position..], third));
    }

    private static int[] Intervals(string symbol, string suffix, int third)
    {
        return suffix switch
        {
            "" => [0, third, 7],
            "5" => [0, 7],
            "7" => [0, third, 7, 10],
            "maj7" => [0, third, 7, 11],
            "9" => [0, third, 7, 10, 14],
            "maj9" => [0, third, 7, 11, 14],
            "6" => [0, third, 7, 9],
            "add9" => [0, third, 7, 14],
            "sus2" => [0, 2, 7],
            "sus4" => [0, 5, 7],
            "7sus4" => [0, 5, 7, 10],
            "°" => [0, 3, 6],
            "°7" => [0, 3, 6, 9],
            "ø7" => [0, 3, 6, 10],
            "+" => [0, 4, 8],
            _ => throw new FormatException($"Bad chord suffix '{symbol}'")
        };
    }
}
