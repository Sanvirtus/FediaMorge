// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Music.Helpers.Generation.Theory;
using FediaMorge.Music.Models.Generation;

namespace FediaMorge.Music.Helpers.Generation.Composition;

/// <summary>
///     Writes the harmony tracks. Chords follow a rhythm pattern per section slot; tokens, one per grid step:
///     <c>X</c> full voicing, <c>x</c> soft full voicing, <c>1</c>–<c>9</c> one voicing note (1 = lowest, for
///     fingerpicking and Alberti figures), <c>B</c> the root an octave below the voicing, <c>R</c>/<c>5</c>/<c>O</c>
///     root, fifth, octave in the comp register (string ostinatos), <c>-</c> hold, <c>.</c> rest; <c>/</c> separates
///     bars. Pads hold an open voicing for each chord; arpeggios cycle through the voicing.
/// </summary>
public sealed class ChordGenerator
{
    private const int Octave = MusicEngineConstants.OctaveSemitones;
    private const int Beat = MusicEngineConstants.TicksPerBeat;
    private const float MinimumDynamics = 0.7f;
    private const float SoftVelocity = 0.45f;
    private const float OffDownbeatAccent = 0.85f;
    private const float CompVelocity = 0.8f;
    private const double CompLegato = 0.95;
    private const float StrumJitterBase = 0.94f;
    private const float StrumJitterRange = 0.12f;
    private const int RootFoldBelow = 5;
    private const int RootFoldAbove = 6;
    private const float PadBaseVelocity = 0.5f;
    private const float PadEnergyVelocity = 0.3f;
    private const int PadOverlapTicks = 2;
    private const float ArpeggioOnBeatVelocity = 0.85f;
    private const float ArpeggioOffBeatVelocity = 0.62f;
    private const float ArpeggioMinimumDynamics = 0.75f;
    private const double ArpeggioLegato = 0.85;
    private static readonly int[] DefaultArpeggioOrder = [0, 1, 2, 3];
    private readonly int[] _arpeggioOrder;
    private readonly AmbientLoops? _bells;
    private readonly Dictionary<SectionSlot, string[]> _patterns = [];

    private readonly SongComposer _song;

    /// <summary>Picks one comp pattern per section slot and the song's arpeggio figure.</summary>
    public ChordGenerator(SongComposer song)
    {
        _song = song;
        var patterns = song.Style.CompingPatterns;
        foreach (var slot in Enum.GetValues<SectionSlot>())
            _patterns[slot] = PatternBars.Split(patterns[song.Random.Next(patterns.Length)]);
        if (song.Style.ArpeggioMode == ArpeggioMode.BellLoops) _bells = new AmbientLoops(song);

        var arpeggioPatterns = song.Style.ArpeggioPatterns;
        _arpeggioOrder = arpeggioPatterns.Length > 0
            ? Array.ConvertAll(arpeggioPatterns[song.Random.Next(arpeggioPatterns.Length)].Split(' '), int.Parse)
            : DefaultArpeggioOrder;
    }

    /// <summary>Writes the comping of one bar.</summary>
    public void GenerateChords(BarContext context, List<ScheduledNote> output)
    {
        if (_song.ChordsPreset is null) return;
        if (_song.Riff is { } riff && riff.Plays(context.Section.Plan))
        {
            riff.Generate(context, output, TrackRole.Chords);
            return;
        }

        var bars = _patterns[context.Section.Plan.Slot];
        var pattern = bars[context.BarInSection % bars.Length];
        var stepTicks = context.BarTicks / (double)pattern.Length;
        var dynamics = MinimumDynamics + (1f - MinimumDynamics) * context.Energy;

        for (var step = 0; step < pattern.Length; step++)
        {
            var token = pattern[step];
            if (token is '-' or '.') continue;
            var hold = 1;
            while (step + hold < pattern.Length && pattern[step + hold] == '-') hold++;

            var tick = step * stepTicks;
            var span = context.ChordAt((int)tick);
            var length = hold * stepTicks * CompLegato;
            var accent = step == 0 ? 1f : OffDownbeatAccent;
            var velocity = (token == 'x' ? SoftVelocity : accent * CompVelocity) * dynamics;
            if (token is 'X' or 'x')
            {
                Strum(context, output, span.Voicing, tick, length, velocity, step % 2 == 1);
                continue;
            }

            _song.Emit(output, TrackRole.Chords, context.Bar, tick, length, SingleNote(token, span), velocity);
        }
    }

    /// <summary>Holds an open voicing for each chord that starts in this bar.</summary>
    public void GeneratePad(BarContext context, List<ScheduledNote> output)
    {
        if (_song.PadPreset is null) return;
        var loopTick = MusicTheory.Modulo(context.SectionTick, context.Progression.LengthTicks);
        var padBass = _song.TonicPitch - Octave;
        var velocity = PadBaseVelocity + PadEnergyVelocity * context.Energy;
        foreach (var span in context.Progression.Spans)
        {
            // Only chords that start inside this bar: a chord spanning several bars is one held note.
            if (span.Start < loopTick || span.Start >= loopTick + context.BarTicks) continue;
            foreach (var note in Voicing.Open(span.Chord, _song.TonicPitch, padBass))
            {
                _song.Emit(output, TrackRole.Pad, context.Bar, span.Start - loopTick, span.Length + PadOverlapTicks,
                    note, velocity);
            }
        }
    }

    /// <summary>Writes the arpeggio of one bar.</summary>
    public void GenerateArpeggio(BarContext context, List<ScheduledNote> output)
    {
        if (_song.ArpeggioPreset is null) return;
        if (_bells is not null)
        {
            _bells.Generate(context, output);
            return;
        }

        var step = _song.Style.ArpeggioStepTicks;
        var stepsPerBar = context.BarTicks / step;
        var dynamics = ArpeggioMinimumDynamics + (1f - ArpeggioMinimumDynamics) * context.Energy;
        for (var stepIndex = 0; stepIndex < stepsPerBar; stepIndex++)
        {
            var tick = stepIndex * step;
            var voicing = context.ChordAt(tick).Voicing;
            if (voicing.Length == 0) continue;
            var index = ArpeggioIndex(context.Bar * stepsPerBar + stepIndex, voicing.Length * 2);
            var pitch = voicing[index % voicing.Length] + (index >= voicing.Length ? Octave : 0);
            var velocity = (tick % Beat == 0 ? ArpeggioOnBeatVelocity : ArpeggioOffBeatVelocity) * dynamics;
            _song.Emit(output, TrackRole.Arpeggio, context.Bar, tick, step * ArpeggioLegato, pitch, velocity);
        }
    }

    /// <summary>Strum: notes fanned out in time, up-strokes on off-beats.</summary>
    private void Strum(BarContext context, List<ScheduledNote> output, int[] voicing, double tick, double length,
        float velocity, bool isUpStroke)
    {
        for (var note = 0; note < voicing.Length; note++)
        {
            var order = isUpStroke ? voicing.Length - 1 - note : note;
            var jitter = StrumJitterBase + StrumJitterRange * (float)_song.Random.NextDouble();
            _song.Emit(output, TrackRole.Chords, context.Bar, tick, length, voicing[order], velocity * jitter,
                extraSeconds: note * _song.Style.Strum);
        }
    }

    private int SingleNote(char token, ChordSpan span)
    {
        var voicing = span.Voicing;
        var chordRoot = _song.TonicPitch + span.Chord.Root;
        var root = voicing.Length > 0
            ? MusicTheory.FoldIntoRange(chordRoot, voicing[0] - RootFoldBelow, voicing[0] + RootFoldAbove)
            : _song.TonicPitch;
        return token switch
        {
            'B' => MusicTheory.FoldIntoRange(chordRoot, voicing[0] - Octave, voicing[0] - 1),
            '5' => root + span.Chord.Fifth,
            'O' => root + Octave,
            >= '1' and <= '9' => voicing[Math.Min(voicing.Length - 1, token - '1')],
            _ => root
        };
    }

    private int ArpeggioIndex(int step, int range)
    {
        return _song.Style.ArpeggioMode switch
        {
            ArpeggioMode.UpDown => PingPong(step, range),
            ArpeggioMode.Pattern => _arpeggioOrder[step % _arpeggioOrder.Length] % range,
            _ => step % range
        };
    }

    private static int PingPong(int step, int range)
    {
        var period = Math.Max(1, range * 2 - 2);
        var position = step % period;
        return position < range ? position : period - position;
    }
}
