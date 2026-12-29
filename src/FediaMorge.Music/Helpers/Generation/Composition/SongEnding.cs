// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Music.Helpers.Generation.Theory;
using FediaMorge.Music.Models.Generation;

namespace FediaMorge.Music.Helpers.Generation.Composition;

/// <summary>
///     The song's ending after the last section, in the manner of its genre (<see cref="EndingKind" />): a ringing
///     tonic chord, two hits cut dead together, or one stab left to its echoes. The chord goes to every harmony
///     instrument the song has, even if the outro had already dropped it, and the renderer fades the tail out.
/// </summary>
public sealed class SongEnding(SongComposer song)
{
    private const int SustainedBars = 2;
    private const int ShortBars = 1;
    private const double SustainedTailSeconds = 2.5;
    private const double DecayingTailSeconds = 1.5;
    private const double StingerTailSeconds = 0.8;
    private const int MinorThird = 3;
    private const int MajorThird = 4;
    private const int Fifth = 7;
    private const int LeadingTone = 11;
    private const int Second = 14;
    private const int Beat = MusicEngineConstants.TicksPerBeat;
    private const int Octave = MusicEngineConstants.OctaveSemitones;
    private const double HitTicks = 5;
    private const float BaseVelocity = 0.5f;
    private const float EnergyVelocity = 0.3f;
    private const float HitVelocity = 0.95f;
    private const float DrumVelocity = 0.9f;
    private const double StrumTicks = 1.5; // the arpeggio rolls the chord before holding it

    private bool IsSustained => song.Style.Ending == EndingKind.Ring && song.PadPreset is not null;

    /// <summary>
    ///     Bars the ending lasts before the tail. A pad can hold a long chord; plucked and struck instruments (piano,
    ///     guitar, steel pan) die away, so their ending is shorter and the fade does not outlast them.
    /// </summary>
    public int Bars => IsSustained ? SustainedBars : ShortBars;

    /// <summary>Seconds the sound keeps ringing after those bars while the song fades to silence.</summary>
    public double TailSeconds => song.Style.Ending switch
    {
        EndingKind.Stinger => StingerTailSeconds,
        EndingKind.Echo => SustainedTailSeconds,
        _ => IsSustained ? SustainedTailSeconds : DecayingTailSeconds
    };

    private int[] Tonic =>
        [0, song.Scale.Contains(MinorThird) && !song.Scale.Contains(MajorThird) ? MinorThird : MajorThird, Fifth];

    /// <summary>Writes the ending starting at bar <paramref name="bar" />.</summary>
    public void Generate(int bar, List<ScheduledNote> output)
    {
        switch (song.Style.Ending)
        {
            case EndingKind.Stinger:
                Hit(bar, output, 0, [LeadingTone, Second, Fifth], Fifth - Octave);
                Hit(bar, output, Beat, Tonic, 0);
                break;
            case EndingKind.Echo:
                Hit(bar, output, 0, Tonic, 0);
                break;
            default:
                Ring(bar, output);
                break;
        }
    }

    /// <summary>The whole band on one short chord.</summary>
    private void Hit(int bar, List<ScheduledNote> output, int tick, int[] chord, int bassInterval)
    {
        if (song.BassPreset is not null)
        {
            song.Emit(output, TrackRole.Bass, bar, tick, HitTicks, song.TonicPitch - Octave + bassInterval,
                HitVelocity);
        }

        var written = new ChordVoicing(output, bar, HitTicks, HitVelocity);
        if (song.ChordsPreset is not null) EmitChord(written, TrackRole.Chords, song.TonicPitch, chord, tick, 0);
        else if (song.ArpeggioPreset is not null)
            EmitChord(written, TrackRole.Arpeggio, song.TonicPitch + Octave, chord, tick, 0);
        if (song.Style.Kit is null) return;
        song.Emit(output, TrackRole.Drums, bar, tick, HitTicks, 0, DrumVelocity, DrumPiece.Kick);
        if (song.Style.Ending == EndingKind.Stinger)
            song.Emit(output, TrackRole.Drums, bar, tick, HitTicks, 0, DrumVelocity, DrumPiece.Snare);
    }

    private void Ring(int bar, List<ScheduledNote> output)
    {
        var last = song.Sections[^1].Plan;
        var layers = last.Layers;
        var velocity = BaseVelocity + EnergyVelocity * last.Energy;
        var hold = song.BarTicks * (double)Bars + TailSeconds * MusicEngineConstants.SampleRate / song.SamplesPerTick;
        var tonic = song.TonicPitch;
        var chord = new ChordVoicing(output, bar, hold, velocity);

        if (song.BassPreset is not null) song.Emit(output, TrackRole.Bass, bar, 0, hold, tonic - Octave, velocity);
        if (song.PadPreset is not null) EmitChord(chord, TrackRole.Pad, tonic, Tonic, 0, 0);
        if (song.ChordsPreset is not null) EmitChord(chord, TrackRole.Chords, tonic, Tonic, 0, 0);
        var hasHeldChord = song.PadPreset is not null || song.ChordsPreset is not null;
        if (song.ArpeggioPreset is not null && (layers.HasFlag(ArrangementLayers.Arpeggio) || !hasHeldChord))
            EmitChord(chord, TrackRole.Arpeggio, tonic + Octave, Tonic, 0, StrumTicks);

        if (song.LeadPreset is not null && (layers.HasFlag(ArrangementLayers.Lead) || !hasHeldChord))
            song.Emit(output, TrackRole.Lead, bar, 0, hold, tonic + Octave, velocity);

        if (song.Style.Kit is null || !layers.HasFlag(ArrangementLayers.Drums)) return;
        song.Emit(output, TrackRole.Drums, bar, 0, hold, 0, DrumVelocity, DrumPiece.Kick);
        song.Emit(output, TrackRole.Drums, bar, 0, hold, 0, DrumVelocity, DrumPiece.Crash);
    }

    private void EmitChord(ChordVoicing chord, TrackRole track, int root, int[] tones, int tick, double strumTicks)
    {
        var low = root + song.Style.ChordLow;
        var high = root + song.Style.ChordHigh;
        for (var voice = 0; voice < tones.Length; voice++)
        {
            var start = voice * strumTicks;
            song.Emit(chord.Output, track, chord.Bar, tick + start, chord.HoldTicks - start,
                MusicTheory.FoldIntoRange(root + tones[voice], low, high), chord.Velocity);
        }
    }
}
