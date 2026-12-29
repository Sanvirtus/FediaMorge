// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Music.Models.Generation;

namespace FediaMorge.Music.Helpers.Generation.Composition;

/// <summary>
///     Reads written phrases. Bars are separated by <c>|</c> and tokens by spaces; the number of tokens in a bar sets
///     its grid (8 = eighths, 12 = triplets, 16 = sixteenths in 4/4). A token is a note, <c>-</c> to hold the
///     previous note or <c>.</c> for silence. A note is a scale degree <c>1</c>–<c>9</c> with, in this order:
///     <c>~</c> before it to slide into it, <c>b</c> or <c>#</c> to alter it, <c>'</c> or <c>,</c> after it for the
///     octave above or below, <c>!</c> for an accent and <c>*</c> for a power chord. Example:
///     <c>
///         5 - 1' ~b3' - 1' b7
///         5
///     </c>
///     .
/// </summary>
public static class HookParser
{
    private const char BarSeparator = '|';
    private const string Hold = "-";
    private const string Rest = ".";
    private const int DegreesPerOctave = 7;

    /// <summary>Parses <paramref name="text" /> for bars of <paramref name="barTicks" />.</summary>
    /// <exception cref="FormatException">A bar does not divide evenly or a token is not a note.</exception>
    public static Hook Parse(string text, int barTicks)
    {
        var bars = text.Split(BarSeparator);
        var notes = new List<HookNote>();
        var isSounding = false;
        for (var bar = 0; bar < bars.Length; bar++)
        {
            var tokens = bars[bar].Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (tokens.Length == 0 || barTicks % tokens.Length != 0)
                throw new FormatException($"Bar {bar + 1} of '{text}' has {tokens.Length} steps");
            var step = barTicks / tokens.Length;
            for (var index = 0; index < tokens.Length; index++)
            {
                if (tokens[index] == Hold)
                {
                    if (isSounding) notes[^1] = notes[^1] with { Length = notes[^1].Length + step };
                    continue;
                }

                isSounding = tokens[index] != Rest;
                if (isSounding) notes.Add(ParseNote(tokens[index], bar * barTicks + index * step, step));
            }
        }

        return new Hook(bars.Length, notes);
    }

    private static HookNote ParseNote(string token, int tick, int length)
    {
        var position = 0;
        var isSlide = token[position] == '~';
        if (isSlide) position++;
        var alteration = 0;
        for (; position < token.Length && token[position] is 'b' or '#'; position++)
            alteration += token[position] == '#' ? 1 : -1;
        if (position >= token.Length || token[position] is < '1' or > '9')
            throw new FormatException($"Bad note '{token}'");
        var degree = token[position++] - '1';
        var isAccent = false;
        var isPower = false;
        for (; position < token.Length; position++)
        {
            switch (token[position])
            {
                case '\'':
                    degree += DegreesPerOctave;
                    break;
                case ',':
                    degree -= DegreesPerOctave;
                    break;
                case '!':
                    isAccent = true;
                    break;
                case '*':
                    isPower = true;
                    break;
                default:
                    throw new FormatException($"Bad note '{token}'");
            }
        }

        return new HookNote(tick, length, degree, alteration, isSlide, isAccent, isPower);
    }
}
