// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Music.Helpers.Generation.Theory;
using FediaMorge.Music.Models.Generation;

namespace FediaMorge.Music.Helpers.Generation.Composition;

/// <summary>
///     Writes the bass track. Pattern tokens, one per grid step (the pattern's length sets the grid): <c>R</c> root,
///     <c>5</c> fifth, <c>O</c> octave, <c>U</c> octave reached by sliding up (808 trap bass), <c>3</c> third,
///     <c>2</c> second, <c>4</c> fourth, <c>L</c> the fifth below, <c>6</c> sixth, <c>7</c> seventh, <c>A</c>
///     chromatic approach into the next chord's root, <c>r</c> soft ghost root, <c>-</c> hold, <c>.</c> rest,
///     <c>/</c> next bar. <see cref="BassLineMode.Walking" /> instead improvises a jazz walking line;
///     <see
///         cref="BassLineMode.Drone" />
///     holds each chord's root.
/// </summary>
public sealed class BassGenerator
{
    private const int BassRange = 15;
    private const int RootHeadroom = 3;
    private const int PerfectFourth = 5;
    private const int MajorSecond = 2;
    private const int Octave = MusicEngineConstants.OctaveSemitones;
    private const int MajorSixth = 9;
    private const int Beat = MusicEngineConstants.TicksPerBeat;
    private const float MinimumDynamics = 0.75f;
    private const float GhostVelocity = 0.45f;
    private const float OffDownbeatVelocity = 0.82f;
    private const float VelocityJitterBase = 0.95f;
    private const float VelocityJitterRange = 0.1f;
    private const double PatternLegato = 0.92;
    private const double WalkLegato = 0.95;
    private const double DirectionFlipChance = 0.2;
    private const float StrongBeatAccent = 0.92f;
    private const float WeakBeatAccent = 0.8f;
    private const float WalkMinimumDynamics = 0.8f;
    private const double ChromaticApproachChance = 0.75;
    private const int FourthBelow = 5;
    private const int FifthAbove = 7;
    private const float DroneVelocity = 0.7f;
    private const int DroneOverlapTicks = 2;
    private readonly Dictionary<SectionSlot, string[]> _patterns = [];

    private readonly SongComposer _song;
    private int _walkPrevious;

    /// <summary>Picks one bass pattern per section slot.</summary>
    public BassGenerator(SongComposer song)
    {
        _song = song;
        foreach (var slot in Enum.GetValues<SectionSlot>())
        {
            if (song.Style.BassPatterns.Length > 0)
                _patterns[slot] = PatternBars.Split(song.Pick(song.Style.BassPatterns)!);
        }

        _walkPrevious = Root(song.ProgressionFor(SectionSlot.A).Spans[0].Chord);
    }

    /// <summary>Writes the bass of one bar.</summary>
    public void Generate(BarContext context, List<ScheduledNote> output)
    {
        if (_song.BassPreset is null) return;
        if (_song.Riff is { } riff && riff.Plays(context.Section.Plan))
        {
            riff.Generate(context, output, TrackRole.Bass);
            return;
        }

        switch (_song.Style.BassMode)
        {
            case BassLineMode.Walking:
                Walk(context, output);
                break;
            case BassLineMode.Drone:
                Drone(context, output);
                break;
            default:
                if (_patterns.TryGetValue(context.Section.Plan.Slot, out var bars))
                    Play(context, output, bars[context.BarInSection % bars.Length]);
                break;
        }
    }

    private int Root(Chord chord)
    {
        return MusicTheory.FoldIntoRange(_song.TonicPitch + chord.Root, _song.Style.BassLow,
            _song.Style.BassLow + BassRange - RootHeadroom);
    }

    private void Play(BarContext context, List<ScheduledNote> output, string pattern)
    {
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
            var pitch = PitchFor(token, span, context.Progression);
            var velocity = (token == 'r' ? GhostVelocity : step == 0 ? 1f : OffDownbeatVelocity) * dynamics;
            velocity *= VelocityJitterBase + VelocityJitterRange * (float)_song.Random.NextDouble();
            _song.Emit(output, TrackRole.Bass, context.Bar, tick, hold * stepTicks * PatternLegato, pitch, velocity,
                slide: token == 'U');
        }
    }

    private int PitchFor(char token, ChordSpan span, Progression progression)
    {
        var root = Root(span.Chord);
        return token switch
        {
            '5' => root + span.Chord.Fifth,
            'O' or 'U' => root + Octave,
            '3' => root + span.Chord.Third,
            '2' => root + MajorSecond,
            '4' => root + PerfectFourth,
            'L' => root - PerfectFourth,
            '6' => root + MajorSixth,
            '7' => root + span.Chord.SeventhOrOctave,
            'A' => Root(progression.After(span).Chord) - 1,
            _ => root
        };
    }

    /// <summary>
    ///     Quarter-note walking bass: the root on each chord change, chord tones moving toward the next chord in
    ///     between, and a chromatic or dominant approach note on the last beat before every change. The line always
    ///     leans into where the harmony is going.
    /// </summary>
    private void Walk(BarContext context, List<ScheduledNote> output)
    {
        var beats = context.BarTicks / Beat;
        for (var beat = 0; beat < beats; beat++)
        {
            var tick = beat * Beat;
            var span = context.ChordAt(tick);
            var nextSpan = context.ChordAt(tick + Beat);
            var changesNext = nextSpan != span;
            var target = Root((changesNext ? nextSpan : context.Progression.After(span)).Chord);
            var isChordStart = MusicTheory.Modulo(context.SectionTick + tick, context.Progression.LengthTicks) ==
                               span.Start;
            var pitch = isChordStart ? Root(span.Chord) : changesNext ? Approach(target) : WalkStep(span, target);

            pitch = MusicTheory.FoldIntoRange(pitch, _song.Style.BassLow, _song.Style.BassLow + BassRange);
            var accent = beat % 2 == 0 ? StrongBeatAccent : WeakBeatAccent;
            var velocity = accent * (WalkMinimumDynamics + (1f - WalkMinimumDynamics) * context.Energy);
            _song.Emit(output, TrackRole.Bass, context.Bar, tick, Beat * WalkLegato, pitch, velocity);
            _walkPrevious = pitch;
        }
    }

    /// <summary>
    ///     The nearest chord tone that moves toward the target, or away from it when the line already sits on it, so it
    ///     has somewhere to approach from.
    /// </summary>
    private int WalkStep(ChordSpan span, int target)
    {
        var direction = Math.Sign(target - _walkPrevious);
        if (direction == 0 || _song.Random.NextDouble() < DirectionFlipChance)
            direction = _song.Random.Next(2) == 0 ? 1 : -1;
        var pitch = MusicTheory.Step(_walkPrevious, direction, _song.TonicPitch, span.ChordTones);
        return pitch == _walkPrevious
            ? MusicTheory.Step(_walkPrevious, direction, _song.TonicPitch, span.Scale)
            : pitch;
    }

    /// <summary>
    ///     The note leading into the next chord's root: a semitone above or below, or its dominant, whichever is
    ///     closest to where the line is now without repeating the previous note.
    /// </summary>
    private int Approach(int target)
    {
        int[] candidates = _song.Random.NextDouble() < ChromaticApproachChance
            ? [target - 1, target + 1]
            : [target - FourthBelow, target + FifthAbove];
        var best = candidates[0];
        var bestDistance = int.MaxValue;
        foreach (var candidate in candidates)
        {
            var distance = Math.Abs(candidate - _walkPrevious);
            if (distance == 0 || distance >= bestDistance) continue;
            best = candidate;
            bestDistance = distance;
        }

        return best;
    }

    private void Drone(BarContext context, List<ScheduledNote> output)
    {
        var loopTick = MusicTheory.Modulo(context.SectionTick, context.Progression.LengthTicks);
        foreach (var span in context.Progression.Spans)
        {
            if (span.Start < loopTick || span.Start >= loopTick + context.BarTicks) continue;
            _song.Emit(output, TrackRole.Bass, context.Bar, span.Start - loopTick, span.Length + DroneOverlapTicks,
                Root(span.Chord), DroneVelocity);
        }
    }
}
