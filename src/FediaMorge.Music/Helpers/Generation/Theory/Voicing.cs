// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Music.Models.Generation;

namespace FediaMorge.Music.Helpers.Generation.Theory;

/// <summary>
///     Turns abstract chords into actual piano, pad or guitar note sets. The key idea is voice leading: of every
///     inversion that fits the register, pick the one whose notes move least from the previous chord, so harmony glides
///     smoothly instead of every chord jumping back to root position.
/// </summary>
public static class Voicing
{
    private const int Octave = MusicEngineConstants.OctaveSemitones;
    private const int PerfectFifth = 7;
    private const int Ninth = 14;
    private const int MinimumSpan = 7; // a voicing needs at least a fifth of room above its bottom note
    private const int RootlessMinimumTones = 3;
    private const float CentreDriftWeight = 0.5f;

    /// <summary>
    ///     Close-position voicing within [<paramref name="low" />, <paramref name="high" />], at most
    ///     <paramref name="maximumNotes" /> notes, nearest to <paramref name="previous" />.
    /// </summary>
    public static int[] Close(Chord chord, int tonicPitch, int[]? previous, int low, int high, int maximumNotes,
        bool omitRoot = false)
    {
        var tones = ChooseTones(chord, maximumNotes, omitRoot);
        var bestScore = float.MaxValue;
        int[]? best = null;
        var target = (low + high) / 2f;

        for (var inversion = 0; inversion < tones.Count; inversion++)
        {
            var bottomPitchClass = MusicTheory.Modulo(tonicPitch + chord.Root + tones[inversion], Octave);
            for (var bottom = low; bottom <= high - MinimumSpan; bottom++)
            {
                if (MusicTheory.Modulo(bottom, Octave) != bottomPitchClass) continue;
                var notes = Stack(chord, tonicPitch, tones, inversion, bottom);
                if (notes[^1] > high) continue;

                var score = previous is { Length: > 0 } ? Movement(previous, notes) : MathF.Abs(Centre(notes) - target);
                if (score >= bestScore) continue;
                bestScore = score;
                best = notes;
            }
        }

        return best ?? Stack(chord, tonicPitch, tones, 0, low);
    }

    /// <summary>
    ///     Wide pad voicing: root and fifth low, third and seventh or ninth an octave up. Lush without mud.
    /// </summary>
    public static int[] Open(Chord chord, int tonicPitch, int bassPitch)
    {
        var root = MusicTheory.FoldIntoRange(tonicPitch + chord.Root, bassPitch, bassPitch + Octave - 1);
        var notes = new List<int> { root, root + chord.Fifth, root + Octave + chord.Third };

        // The seventh on top if the chord has one, else the fifth doubled up high.
        var top = chord.SeventhOrOctave;
        notes.Add(root + Octave + (top == Octave ? chord.Fifth : top));
        if (chord.Contains(Ninth)) notes.Add(root + Octave + Ninth);
        notes.Sort();
        return notes.ToArray();
    }

    /// <summary>Power chord: root, fifth and octave, the distorted-guitar voicing.</summary>
    public static int[] Power(Chord chord, int tonicPitch, int low)
    {
        var root = MusicTheory.FoldIntoRange(tonicPitch + chord.Root, low, low + Octave - 1);
        return [root, root + PerfectFifth, root + Octave];
    }

    private static List<int> ChooseTones(Chord chord, int maximumNotes, bool omitRoot)
    {
        var unique = new SortedSet<int>();
        foreach (var interval in chord.Intervals) unique.Add(interval % Octave);
        var tones = new List<int>(unique);
        if (omitRoot && tones.Count > RootlessMinimumTones) tones.Remove(0);

        // Too many notes: the perfect fifth is the most expendable, then the root.
        while (tones.Count > maximumNotes && tones.Contains(PerfectFifth)) tones.Remove(PerfectFifth);
        while (tones.Count > maximumNotes && tones.Contains(0)) tones.Remove(0);
        while (tones.Count > maximumNotes) tones.RemoveAt(tones.Count - 1);
        return tones;
    }

    private static int[] Stack(Chord chord, int tonicPitch, List<int> tones, int inversion, int bottom)
    {
        var notes = new int[tones.Count];
        notes[0] = bottom;
        for (var voice = 1; voice < tones.Count; voice++)
        {
            var pitchClass = MusicTheory.Modulo(tonicPitch + chord.Root + tones[(inversion + voice) % tones.Count],
                Octave);
            var next = notes[voice - 1] + 1;
            while (MusicTheory.Modulo(next, Octave) != pitchClass) next++;
            notes[voice] = next;
        }

        return notes;
    }

    private static float Centre(int[] notes)
    {
        var sum = 0f;
        foreach (var note in notes) sum += note;
        return sum / notes.Length;
    }

    /// <summary>
    ///     Total distance each new note travels from its nearest previous note, plus how far the centre drifted.
    /// </summary>
    private static float Movement(int[] previous, int[] next)
    {
        var total = 0f;
        foreach (var note in next)
        {
            var nearest = int.MaxValue;
            foreach (var earlier in previous) nearest = Math.Min(nearest, Math.Abs(note - earlier));
            total += nearest;
        }

        return total + MathF.Abs(Centre(previous) - Centre(next)) * CentreDriftWeight;
    }
}
