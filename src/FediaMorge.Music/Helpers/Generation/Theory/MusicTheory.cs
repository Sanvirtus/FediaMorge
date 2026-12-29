// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Music.Models.Generation;

namespace FediaMorge.Music.Helpers.Generation.Theory;

/// <summary>
///     Scales, pitch-class sets and nearest-note helpers the generators build melodies and basslines from. Pitches are
///     MIDI note numbers in 12-tone equal temperament.
/// </summary>
public static class MusicTheory
{
    private const int Octave = MusicEngineConstants.OctaveSemitones;
    private const int MinorThird = 3;
    private const int MajorThird = 4;
    private const int PerfectFifth = 7;

    private static readonly int[][] ModeIntervals =
    [
        [0, 2, 4, 5, 7, 9, 11], // Ionian
        [0, 2, 3, 5, 7, 9, 10], // Dorian
        [0, 1, 3, 5, 7, 8, 10], // Phrygian
        [0, 2, 4, 6, 7, 9, 11], // Lydian
        [0, 2, 4, 5, 7, 9, 10], // Mixolydian
        [0, 2, 3, 5, 7, 8, 10], // Aeolian
        [0, 2, 3, 5, 7, 8, 11], // harmonic minor
        [0, 1, 4, 5, 7, 8, 10], // Phrygian dominant (hijaz, flamenco)
        [0, 2, 4, 7, 9], // major pentatonic
        [0, 3, 5, 7, 10] // minor pentatonic
    ];

    /// <summary>The intervals of <paramref name="mode" /> above its tonic, ascending.</summary>
    public static int[] Scale(MusicalMode mode)
    {
        return ModeIntervals[(int)mode];
    }

    /// <summary>
    ///     The seven-note scale written phrases count their degrees in: pentatonic modes borrow their parent scale.
    /// </summary>
    public static int[] SevenNoteScale(MusicalMode mode)
    {
        return Scale(mode switch
        {
            MusicalMode.MajorPentatonic => MusicalMode.Ionian,
            MusicalMode.MinorPentatonic => MusicalMode.Aeolian,
            _ => mode
        });
    }

    /// <summary>True when the mode has a minor third and no major third.</summary>
    public static bool IsMinor(MusicalMode mode)
    {
        var scale = Scale(mode);
        return Array.IndexOf(scale, MinorThird) >= 0 && Array.IndexOf(scale, MajorThird) < 0;
    }

    /// <summary>Remainder that is never negative.</summary>
    public static int Modulo(int value, int modulus)
    {
        return (value % modulus + modulus) % modulus;
    }

    /// <summary>
    ///     The pitch classes (relative to the tonic, 0–11) a melody may use while <paramref name="chord" /> sounds: the
    ///     mode's notes, but any mode note a semitone away from a chord tone is replaced by that chord tone. A
    ///     borrowed or secondary chord (♭VII in major, V7 in minor) therefore never has the melody grinding a
    ///     semitone against it: the single biggest difference between "generated" and "composed" sounding lines.
    /// </summary>
    public static int[] ChordScale(int[] modeScale, Chord chord)
    {
        var pitchClasses = new List<int>(modeScale);
        var chordPitchClasses = new List<int>();
        foreach (var interval in chord.Intervals) chordPitchClasses.Add(Modulo(chord.Root + interval, Octave));

        foreach (var chordPitchClass in chordPitchClasses)
        {
            if (pitchClasses.Contains(chordPitchClass)) continue;

            // The key's tonic and fifth stay available as anchors even next to an altered chord tone (G♯ in E7 over
            // A minor keeps the A).
            pitchClasses.RemoveAll(member => Modulo(member - chordPitchClass, Octave) is 1 or Octave - 1
                                             && member != 0 && member != PerfectFifth
                                             && !chordPitchClasses.Contains(member));
            pitchClasses.Add(chordPitchClass);
        }

        pitchClasses.Sort();
        return pitchClasses.ToArray();
    }

    /// <summary>True when <paramref name="pitch" /> belongs to the pitch-class set.</summary>
    public static bool InSet(int pitch, int tonicPitch, int[] pitchClasses)
    {
        return Array.IndexOf(pitchClasses, Modulo(pitch - tonicPitch, Octave)) >= 0;
    }

    /// <summary>
    ///     Nearest pitch to <paramref name="pitch" /> in the set; ties resolve in <paramref name="preferUp" />'s
    ///     direction.
    /// </summary>
    public static int Nearest(int pitch, int tonicPitch, int[] pitchClasses, bool preferUp = true)
    {
        for (var distance = 0; distance <= Octave; distance++)
        {
            var first = preferUp ? pitch + distance : pitch - distance;
            var second = preferUp ? pitch - distance : pitch + distance;
            if (InSet(first, tonicPitch, pitchClasses)) return first;
            if (InSet(second, tonicPitch, pitchClasses)) return second;
        }

        return pitch;
    }

    /// <summary>
    ///     Moves <paramref name="steps" /> notes along the set from <paramref name="pitch" /> (snapping it into the set
    ///     first).
    /// </summary>
    public static int Step(int pitch, int steps, int tonicPitch, int[] pitchClasses)
    {
        var current = Nearest(pitch, tonicPitch, pitchClasses, steps >= 0);
        var direction = Math.Sign(steps);
        for (var step = 0; step < Math.Abs(steps); step++)
        {
            var next = current + direction;
            for (var guard = 0; guard < Octave && !InSet(next, tonicPitch, pitchClasses); guard++) next += direction;
            current = next;
        }

        return current;
    }

    /// <summary>Folds a pitch into [<paramref name="low" />, <paramref name="high" />] by octaves.</summary>
    public static int FoldIntoRange(int pitch, int low, int high)
    {
        while (pitch < low) pitch += Octave;
        while (pitch > high) pitch -= Octave;
        return pitch;
    }
}
