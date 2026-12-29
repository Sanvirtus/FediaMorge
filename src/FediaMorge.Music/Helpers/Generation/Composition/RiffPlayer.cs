// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Music.Helpers.Generation.Theory;
using FediaMorge.Music.Models.Generation;

namespace FediaMorge.Music.Helpers.Generation.Composition;

/// <summary>
///     Plays a written riff in unison on the chord instrument and the bass: the backbone of rock, metal, funk and
///     blues. Riff degrees count from the root of the chord on the major scale, so <c>b3</c> is always a minor third
///     and the riff moves with the harmony. A note with <c>*</c> is a power chord; one without is a single, usually
///     muted, string.
/// </summary>
public sealed class RiffPlayer
{
    private const int DegreesPerOctave = 7;
    private const int Octave = MusicEngineConstants.OctaveSemitones;
    private const int PerfectFifth = 7;
    private const int BassLow = 28;
    private const int BassHigh = 43;
    private const float ChordVelocity = 0.95f;
    private const float StringVelocity = 0.7f;
    private const float AccentVelocity = 0.95f;
    private const double MutedLength = 0.6;
    private const double ChordLegato = 0.94;
    private const int MutedMaximumTicks = 6;
    private const int TurnaroundBars = 4;
    private readonly Hook _answer;
    private readonly Hook _riff;
    private readonly SongComposer _song;

    /// <summary>Picks the song's riff and the one that answers it.</summary>
    public RiffPlayer(SongComposer song)
    {
        _song = song;
        _riff = HookParser.Parse(song.Pick(song.Style.Riffs)!, song.BarTicks);
        _answer = HookParser.Parse(song.Pick(song.Style.Riffs)!, song.BarTicks);
    }

    /// <summary>
    ///     True when the section is carried by the riff; choruses open up into chords unless the style says so.
    /// </summary>
    public bool Plays(SectionPlan plan)
    {
        return plan.Slot != SectionSlot.B || _song.Style.RiffInChorus;
    }

    /// <summary>Plays one bar of the riff on <paramref name="track" />.</summary>
    public void Generate(BarContext context, List<ScheduledNote> output, TrackRole track)
    {
        // Every fourth bar the last bar of the other riff answers, so the loop does not sound like a loop.
        var isTurnaround = context.BarInSection % TurnaroundBars == TurnaroundBars - 1;
        var riff = isTurnaround ? _answer : _riff;
        var barStart = (isTurnaround ? riff.Bars - 1 : context.BarInSection % riff.Bars) * context.BarTicks;
        foreach (var note in riff.Notes)
        {
            if (note.Tick < barStart || note.Tick >= barStart + context.BarTicks) continue;
            Play(context, output, track, note, note.Tick - barStart);
        }
    }

    private void Play(BarContext context, List<ScheduledNote> output, TrackRole track, HookNote note, int tick)
    {
        var isBass = track == TrackRole.Bass;
        var low = isBass ? BassLow : _song.TonicPitch + _song.Style.ChordLow;
        var root = MusicTheory.FoldIntoRange(_song.TonicPitch + context.ChordAt(tick).Chord.Root, low,
            low + Octave - 1);
        var pitch = root + Semitones(note);
        if (isBass && pitch > BassHigh) pitch -= Octave;
        var isMuted = !note.IsPowerChord && !note.Accent && note.Length <= MutedMaximumTicks;
        var length = note.Length * (isMuted ? MutedLength : ChordLegato);
        var velocity = note.IsPowerChord ? ChordVelocity : note.Accent ? AccentVelocity : StringVelocity;
        _song.Emit(output, track, context.Bar, tick, length, pitch, velocity, slide: note.Slide);
        if (!note.IsPowerChord || isBass) return;
        _song.Emit(output, track, context.Bar, tick, length, pitch + PerfectFifth, velocity);
        _song.Emit(output, track, context.Bar, tick, length, pitch + Octave, velocity);
    }

    private static int Semitones(HookNote note)
    {
        var major = MusicTheory.Scale(MusicalMode.Ionian);
        var octave = (int)Math.Floor(note.Degree / (double)DegreesPerOctave);
        return major[note.Degree - octave * DegreesPerOctave] + octave * Octave + note.Alteration;
    }
}
