// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Music.Helpers.Generation.Theory;
using FediaMorge.Music.Models.Generation;

namespace FediaMorge.Music.Helpers.Generation.Composition;

/// <summary>
///     A 303-style acid sequence: 16 steps of root-heavy notes with octave jumps, accents (which open the filter wider)
///     and slides (the voice glides instead of retriggering). Generated once per song and played every bar, transposed
///     with the chords, with one step occasionally mutating: hypnotic but alive.
/// </summary>
public sealed class AcidLine
{
    private const int Steps = 16;
    private const int BaseLow = 36;
    private const int BaseHigh = 47;
    private const double RestChance = 0.22;
    private const double AccentChance = 0.3;
    private const double SlideChance = 0.22;
    private const int MutationBars = 4;
    private const double MutationChance = 0.6;
    private const double SlidingLength = 1.15;
    private const double StaccatoLength = 0.55;
    private const float NormalVelocity = 0.55f;
    private const float MinimumDynamics = 0.8f;

    // Semitones above the root, weighted toward the root and octave.
    private static readonly int[] PhrygianVocabulary = [0, 0, 0, 0, 12, 12, 1, 3, 7, 10, 13];
    private static readonly int[] MinorVocabulary = [0, 0, 0, 0, 12, 12, 3, 7, 10, 5, 15];
    private readonly bool[] _accents = new bool[Steps];
    private readonly int _base;
    private readonly int[] _degrees = new int[Steps];
    private readonly bool[] _rests = new bool[Steps];
    private readonly bool[] _slides = new bool[Steps];

    private readonly SongComposer _song;
    private readonly int[] _vocabulary;

    /// <summary>Rolls the song's sequence.</summary>
    public AcidLine(SongComposer song)
    {
        _song = song;
        _base = MusicTheory.FoldIntoRange(song.TonicPitch, BaseLow, BaseHigh);
        _vocabulary = song.Mode is MusicalMode.Phrygian or MusicalMode.PhrygianDominant
            ? PhrygianVocabulary
            : MinorVocabulary;
        for (var step = 0; step < Steps; step++) Roll(step);
        _rests[0] = false;
        _degrees[0] = 0;
        _accents[0] = true;
    }

    /// <summary>Plays the sequence over one bar.</summary>
    public void Generate(BarContext context, List<ScheduledNote> output)
    {
        // Every few bars one step changes: the "knob twiddling" variation.
        if (context.Bar % MutationBars == 0 && context.Bar > 0 && _song.Random.NextDouble() < MutationChance)
            Roll(1 + _song.Random.Next(Steps - 1));

        var stepTicks = context.BarTicks / (double)Steps;
        var dynamics = MinimumDynamics + (1f - MinimumDynamics) * context.Energy;
        for (var step = 0; step < Steps; step++)
        {
            if (_rests[step]) continue;
            var tick = step * stepTicks;
            var pitch = _base + context.ChordAt((int)tick).Chord.Root + _degrees[step];
            var next = (step + 1) % Steps;

            // A note that slides into the next one is held across it so the mono voice can glide; others are short.
            var length = !_rests[next] && _slides[next] ? stepTicks * SlidingLength : stepTicks * StaccatoLength;
            var velocity = (_accents[step] ? 1f : NormalVelocity) * dynamics;
            _song.Emit(output, TrackRole.Lead, context.Bar, tick, length, pitch, velocity, slide: _slides[step]);
        }
    }

    private void Roll(int step)
    {
        var random = _song.Random;
        _rests[step] = random.NextDouble() < RestChance;
        _degrees[step] = _vocabulary[random.Next(_vocabulary.Length)];
        _accents[step] = random.NextDouble() < AccentChance;
        _slides[step] = random.NextDouble() < SlideChance;
    }
}
