// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Music.Helpers.Generation.Theory;
using FediaMorge.Music.Models.Generation;

namespace FediaMorge.Music.Helpers.Generation.Composition;

/// <summary>
///     A chord progression realized for one song: parsed from a <see cref="ProgressionTemplate" />, decorated
///     (sevenths, ninths, tritone substitutions) and voice-led all the way around its loop. Sections that share a
///     slot share one of these, so a chorus always returns with the same harmony.
/// </summary>
public sealed class Progression
{
    private const char BarSeparator = '|';
    private const string RepeatToken = "%";
    private const int Octave = MusicEngineConstants.OctaveSemitones;
    private const int TritoneSemitones = 6;
    private const int FifthBelow = 7;
    private const int TriadSize = 3;
    private const float RichExtensionThreshold = 0.6f;
    private const double NinthChance = 0.5;
    private const int VoiceLeadingPasses = 2; // the second pass leads the first chord from the last one

    private readonly List<ChordSpan> _spans = [];

    /// <summary>
    ///     Parses, decorates and voices <paramref name="template" /> for a song in <paramref name="tonicPitch" />.
    /// </summary>
    public Progression(ProgressionTemplate template, MusicStyle style, int[] modeScale, int tonicPitch, Random random)
    {
        Mode = template.Mode;
        var bars = template.Chords.Split(BarSeparator,
            StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        Bars = bars.Length;
        LengthTicks = Bars * style.BarTicks;

        var chords = ParseBars(bars, style, random);
        ApplyTritoneSubstitutions(chords, style, random);
        foreach (var (chord, start, length) in chords)
        {
            var tones = new int[chord.Intervals.Length];
            for (var tone = 0; tone < tones.Length; tone++)
                tones[tone] = MusicTheory.Modulo(chord.Root + chord.Intervals[tone], Octave);
            _spans.Add(new ChordSpan
            {
                Chord = chord,
                Start = start,
                Length = length,
                Scale = MusicTheory.ChordScale(modeScale, chord),
                ChordTones = tones
            });
        }

        VoiceLead(style, tonicPitch);
    }

    /// <summary>The scale the progression lives in.</summary>
    public MusicalMode Mode { get; }

    /// <summary>Length in bars.</summary>
    public int Bars { get; }

    /// <summary>Length in ticks.</summary>
    public int LengthTicks { get; }

    /// <summary>The chords in order.</summary>
    public IReadOnlyList<ChordSpan> Spans => _spans;

    /// <summary>The chord sounding at a tick offset into a section (wrapping around the loop).</summary>
    public ChordSpan At(int sectionTick)
    {
        var tick = MusicTheory.Modulo(sectionTick, LengthTicks);
        foreach (var span in _spans)
        {
            if (tick < span.End)
                return span;
        }

        return _spans[^1];
    }

    /// <summary>The chord after <paramref name="span" />, wrapping around.</summary>
    public ChordSpan After(ChordSpan span)
    {
        return _spans[(_spans.IndexOf(span) + 1) % _spans.Count];
    }

    private static List<(Chord Chord, int Start, int Length)> ParseBars(string[] bars, MusicStyle style, Random random)
    {
        var chords = new List<(Chord Chord, int Start, int Length)>();
        for (var bar = 0; bar < bars.Length; bar++)
        {
            var tokens = bars[bar].Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var each = style.BarTicks / tokens.Length;
            for (var token = 0; token < tokens.Length; token++)
            {
                var start = bar * style.BarTicks + token * each;
                if (tokens[token] == RepeatToken && chords.Count > 0)
                {
                    var last = chords[^1];
                    chords[^1] = (last.Chord, last.Start, last.Length + each);
                    continue;
                }

                chords.Add((Decorate(ChordSymbolParser.Parse(tokens[token]), style, random), start, each));
            }
        }

        return chords;
    }

    /// <summary>
    ///     Extended-harmony styles turn triads into seventh chords and many of those into ninths: the lush colour of
    ///     lo-fi, liquid and jazz.
    /// </summary>
    private static Chord Decorate(Chord chord, MusicStyle style, Random random)
    {
        if (random.NextDouble() >= style.ExtensionChance) return chord;
        var seventh = chord.Intervals.Length == TriadSize ? chord.WithSeventh() : chord;
        return style.ExtensionChance > RichExtensionThreshold && random.NextDouble() < NinthChance
            ? seventh.WithNinth()
            : seventh;
    }

    /// <summary>
    ///     A dominant seventh resolving down a fifth may be swapped for the dominant a tritone away: the chromatic bass
    ///     slide that makes jazz changes sound like jazz.
    /// </summary>
    private static void ApplyTritoneSubstitutions(List<(Chord Chord, int Start, int Length)> chords, MusicStyle style,
        Random random)
    {
        if (style.TritoneSubstitutionChance <= 0f) return;
        for (var index = 0; index < chords.Count; index++)
        {
            var (chord, start, length) = chords[index];
            var next = chords[(index + 1) % chords.Count].Chord;
            if (!chord.IsDominantSeventh || MusicTheory.Modulo(chord.Root - next.Root, Octave) != FifthBelow) continue;
            if (random.NextDouble() >= style.TritoneSubstitutionChance) continue;
            chords[index] = (new Chord(chord.Root + TritoneSemitones, chord.Intervals), start, length);
        }
    }

    /// <summary>
    ///     Voices the loop twice so the first chord is voice-led from the last one too: the loop joins seamlessly.
    /// </summary>
    private void VoiceLead(MusicStyle style, int tonicPitch)
    {
        int[]? previous = null;
        for (var pass = 0; pass < VoiceLeadingPasses; pass++)
        {
            foreach (var span in _spans)
            {
                span.Voicing = style.PowerChords
                    ? Voicing.Power(span.Chord, tonicPitch, tonicPitch + style.ChordLow)
                    : Voicing.Close(span.Chord, tonicPitch, previous, tonicPitch + style.ChordLow,
                        tonicPitch + style.ChordHigh, style.ChordMaximumNotes, style.RootlessComp);
                previous = span.Voicing;
            }
        }
    }
}
