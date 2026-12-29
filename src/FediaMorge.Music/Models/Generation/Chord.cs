// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Music.Models.Generation;

/// <summary>
///     A chord relative to the song's key: <see cref="Root" /> in semitones above the tonic, <see cref="Intervals" />
///     in semitones above the root (always starting at 0, ascending). Style tables write chords as Roman numerals,
///     parsed by the chord-symbol parser.
/// </summary>
public readonly struct Chord
{
    private const int Octave = 12;
    private const int MinorThird = 3;
    private const int MajorThird = 4;
    private const int DiminishedFifth = 6;
    private const int PerfectFifth = 7;
    private const int AugmentedFifth = 8;
    private const int MajorSixth = 9;
    private const int MinorSeventh = 10;
    private const int MajorSeventh = 11;
    private const int Ninth = 14;
    private const int TriadSize = 3;
    private const int SeventhChordSize = 4;
    private const int DominantRoot = 7;

    /// <summary>
    ///     Creates a chord on <paramref name="root" /> (semitones above the tonic) with the given intervals.
    /// </summary>
    public Chord(int root, int[] intervals)
    {
        Root = (root % Octave + Octave) % Octave;
        Intervals = intervals;
    }

    /// <summary>Semitones from the tonic to the chord root (0–11).</summary>
    public int Root { get; }

    /// <summary>Semitones above the root, starting at 0 and ascending.</summary>
    public int[] Intervals { get; }

    /// <summary>True for a minor-third chord without a major third.</summary>
    public bool IsMinor => Contains(MinorThird) && !Contains(MajorThird);

    /// <summary>The chord's third (or its second note for suspended chords).</summary>
    public int Third => Contains(MinorThird) ? MinorThird
        : Contains(MajorThird) ? MajorThird
        : Intervals.Length > 1 ? Intervals[1] : MajorThird;

    /// <summary>The chord's fifth: perfect, diminished or augmented.</summary>
    public int Fifth => Contains(PerfectFifth) ? PerfectFifth
        : Contains(DiminishedFifth) ? DiminishedFifth
        : Contains(AugmentedFifth) ? AugmentedFifth : PerfectFifth;

    /// <summary>The chord's seventh if it has one, else its octave.</summary>
    public int SeventhOrOctave => Contains(MinorSeventh) ? MinorSeventh
        : Contains(MajorSeventh) ? MajorSeventh
        : Contains(MajorSixth) && Contains(DiminishedFifth) ? MajorSixth : Octave;

    /// <summary>True for a major triad with a minor seventh.</summary>
    public bool IsDominantSeventh => Contains(MajorThird) && Contains(MinorSeventh);

    /// <summary>The same root with other intervals.</summary>
    public Chord WithIntervals(params int[] intervals)
    {
        return new Chord(Root, intervals);
    }

    /// <summary>
    ///     Adds the diatonic-sounding seventh (dominant on a major triad built on the fifth degree, major seventh on
    ///     other major triads, minor seventh on minor ones) if the chord is a plain triad.
    /// </summary>
    public Chord WithSeventh()
    {
        if (Intervals.Length != TriadSize) return this;
        var seventh = IsMinor || Root == DominantRoot ? MinorSeventh : MajorSeventh;
        if (Intervals[2] == DiminishedFifth) seventh = MinorSeventh; // half-diminished
        return WithIntervals(0, Intervals[1], Intervals[2], seventh);
    }

    /// <summary>Adds a ninth on top of a seventh chord.</summary>
    public Chord WithNinth()
    {
        return Intervals.Length == SeventhChordSize && !Contains(DiminishedFifth)
            ? WithIntervals(0, Intervals[1], Intervals[2], Intervals[3], Ninth)
            : this;
    }

    /// <summary>True when the chord contains <paramref name="interval" /> above its root.</summary>
    public bool Contains(int interval)
    {
        return Array.IndexOf(Intervals, interval) >= 0;
    }
}
