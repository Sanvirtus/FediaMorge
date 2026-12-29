// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Music.Helpers.Generation.Theory;
using FediaMorge.Music.Models.Generation;

namespace FediaMorge.Music.Helpers.Generation.Composition;

/// <summary>
///     The "Music for Airports" trick: a few short melodic loops, each with a different length in beats (5, 7, 11,
///     13…), all running at once. Because the lengths share no common factor, the combined pattern keeps realigning
///     into new constellations and practically never repeats. Each note is re-fitted to the chord sounding when it
///     plays, so the loops stay consonant as the harmony drifts underneath.
/// </summary>
public sealed class AmbientLoops
{
    private const int LoopCount = 3;
    private const int MaximumNotesPerLoop = 3;
    private const int DegreeCount = 9;
    private const int MutationBars = 16;
    private const int Octave = MusicEngineConstants.OctaveSemitones;
    private const int Beat = MusicEngineConstants.TicksPerBeat;
    private const int NoteBeats = 3;
    private const float MinimumVelocity = 0.35f;
    private const float VelocityRange = 0.35f;
    private const float MinimumDynamics = 0.7f;
    private static readonly int[] LoopLengths = [5, 7, 9, 11, 13, 17];

    // Degrees 1, 2, 3, 5 and 6 of the scale: a pentatonic-ish subset that never clashes.
    private static readonly int[] DegreeSubset = [0, 1, 2, 4, 5];
    private readonly List<(int LengthBeats, List<(double Beat, int Degree)> Notes)> _loops = [];

    private readonly SongComposer _song;

    /// <summary>Rolls the song's loops.</summary>
    public AmbientLoops(SongComposer song)
    {
        _song = song;
        var lengths = new List<int>(LoopLengths);
        for (var loop = 0; loop < LoopCount; loop++)
        {
            var length = lengths[song.Random.Next(lengths.Count)];
            lengths.Remove(length);
            var notes = new List<(double Beat, int Degree)>();
            var count = 1 + song.Random.Next(MaximumNotesPerLoop);
            for (var note = 0; note < count; note++)
                notes.Add((song.Random.Next(length * 2) / 2.0, song.Random.Next(DegreeCount)));
            _loops.Add((length, notes));
        }
    }

    /// <summary>Plays every loop note that falls in this bar.</summary>
    public void Generate(BarContext context, List<ScheduledNote> output)
    {
        var beatsPerBar = context.BarTicks / (double)Beat;
        var barStart = context.Bar * beatsPerBar;
        var barEnd = barStart + beatsPerBar;

        // Slow mutation: every 16 bars one note of one loop moves.
        if (context.Bar % MutationBars == 0 && context.Bar > 0)
        {
            var notes = _loops[_song.Random.Next(_loops.Count)].Notes;
            var index = _song.Random.Next(notes.Count);
            notes[index] = (notes[index].Beat, _song.Random.Next(DegreeCount));
        }

        foreach (var (lengthBeats, notes) in _loops)
        {
            foreach (var (beat, degree) in notes)
            {
                var first = Math.Ceiling((barStart - beat) / lengthBeats);
                for (var repeat = first; beat + repeat * lengthBeats < barEnd; repeat++)
                {
                    var time = beat + repeat * lengthBeats;
                    if (time >= barStart) PlayNote(context, output, (time - barStart) * Beat, degree);
                }
            }
        }
    }

    private void PlayNote(BarContext context, List<ScheduledNote> output, double tick, int degree)
    {
        var span = context.ChordAt((int)tick);
        var raw = _song.TonicPitch + Octave + DegreePitch(degree);
        var pitch = MusicTheory.Nearest(raw, _song.TonicPitch, span.Scale);
        var velocity = (MinimumVelocity + VelocityRange * (float)_song.Random.NextDouble())
                       * (MinimumDynamics + (1f - MinimumDynamics) * context.Energy);
        _song.Emit(output, TrackRole.Arpeggio, context.Bar, tick, Beat * NoteBeats, pitch, velocity);
    }

    /// <summary>
    ///     Degrees 0–8 over the subset across two octaves; pentatonic modes wrap within their five notes.
    /// </summary>
    private int DegreePitch(int degree)
    {
        var octave = degree / DegreeSubset.Length;
        var scaleIndex = DegreeSubset[degree % DegreeSubset.Length] % _song.Scale.Length;
        return _song.Scale[scaleIndex] + Octave * octave;
    }
}
