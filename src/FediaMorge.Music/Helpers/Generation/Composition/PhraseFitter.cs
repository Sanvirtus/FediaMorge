// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Music.Helpers.Generation.Theory;
using FediaMorge.Music.Models.Generation;

namespace FediaMorge.Music.Helpers.Generation.Composition;

/// <summary>
///     Puts a written phrase into the song's key and over its chords: long and accented notes move to the nearest chord
///     tone, passing notes to the nearest note of the chord's scale, and notes with an accidental (blue notes,
///     chromatic approaches) stay exactly as written.
/// </summary>
public sealed class PhraseFitter(SongComposer song)
{
    private const int DegreesPerOctave = 7;
    private const int Octave = MusicEngineConstants.OctaveSemitones;
    private const int Beat = MusicEngineConstants.TicksPerBeat;
    private const int HalfBar = 2 * Beat;
    private const int LongNote = 18;
    private const int MaximumBend = 2; // further than a whole tone and the phrase loses its shape
    private readonly int[] _scale = MusicTheory.SevenNoteScale(song.Mode);

    /// <summary>True when the ear expects a chord tone here: a long note or one on a main beat.</summary>
    public static bool IsStrong(HookNote note)
    {
        return note.Length >= LongNote || (note.Tick % Beat == 0 && (note.Tick % HalfBar == 0 || note.Length >= Beat));
    }

    /// <summary>The pitch of a scale degree above <paramref name="anchor" />, before any chord is considered.</summary>
    public int RawPitch(int anchor, int degree)
    {
        var octave = (int)Math.Floor(degree / (double)DegreesPerOctave);
        return anchor + _scale[degree - octave * DegreesPerOctave] + octave * Octave;
    }

    /// <summary>The pitch of <paramref name="note" /> over <paramref name="span" />.</summary>
    /// <param name="note">The written note.</param>
    /// <param name="shift">Scale steps the phrase is moved by.</param>
    /// <param name="anchor">The pitch of degree 1.</param>
    /// <param name="span">The chord sounding under the note.</param>
    public int Fit(HookNote note, int shift, int anchor, ChordSpan span)
    {
        var pitch = RawPitch(anchor, note.Degree + shift);
        if (note.Alteration != 0) return pitch + note.Alteration;
        if (song.Style.Melody.FitsChords && IsStrong(note))
        {
            var chordTone = MusicTheory.Nearest(pitch, song.TonicPitch, span.ChordTones, shift >= 0);
            if (Math.Abs(chordTone - pitch) <= MaximumBend) return chordTone;
        }

        return MusicTheory.Nearest(pitch, song.TonicPitch, span.Scale, note.Degree >= 0);
    }

    /// <summary>
    ///     The octave of the tonic that puts a phrase's average note closest to <paramref name="centre" />.
    /// </summary>
    public int AnchorFor(IReadOnlyList<HookNote> notes, int shift, float centre)
    {
        if (notes.Count == 0) return song.TonicPitch + Octave;
        var average = notes.Average(note => RawPitch(song.TonicPitch, note.Degree + shift));
        return song.TonicPitch + Octave * (int)Math.Round((centre - average) / Octave);
    }
}
