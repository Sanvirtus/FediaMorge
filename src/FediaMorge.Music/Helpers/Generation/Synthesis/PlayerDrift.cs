// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Music.Models.Generation;

namespace FediaMorge.Music.Helpers.Generation.Synthesis;

/// <summary>
///     The small imperfections of the players in a section: each has a vibrato of slightly different speed, and a pitch
///     and loudness that never stand quite still. Without them a string section sounds like a synthesizer.
/// </summary>
public sealed class PlayerDrift
{
    private const float CentsPerSemitone = 100f;
    private const float NaturalLogOfSemitone = 0.0577623f; // ln(2) / 12: turns small semitone offsets into ratios
    private const float WanderSpeed = 9f; // how quickly a player drifts, per second
    private const float WanderBoost = 9f; // smoothing shrinks the noise; this restores its range
    private const float LevelDepth = 0.12f;
    private const float RateSpread = 0.16f;
    private const uint SeedMultiplier = 3266489917u;
    private const uint SeedOffset = 11u;
    private readonly float _depth;
    private readonly float[] _levelWander;
    private readonly float[] _phases;
    private readonly float[] _pitchWander;
    private readonly float[] _rates;
    private readonly float _vibrato;
    private NoiseSource _noise;

    /// <summary>Seats <paramref name="players" /> players.</summary>
    public PlayerDrift(SubtractivePatch patch, int players, int seed)
    {
        _noise = new NoiseSource((uint)seed * SeedMultiplier + SeedOffset);
        _depth = patch.Drift / CentsPerSemitone;
        _vibrato = patch.VibratoDepth;
        Ratios = new float[players];
        Levels = new float[players];
        _levelWander = new float[players];
        _phases = new float[players];
        _pitchWander = new float[players];
        _rates = new float[players];
        for (var player = 0; player < players; player++)
        {
            Ratios[player] = 1f;
            Levels[player] = 1f;
            _phases[player] = _noise.NextUnipolar();
            _rates[player] = patch.VibratoRate * (1f + RateSpread * _noise.NextBipolar());
        }
    }

    /// <summary>Loudness of each player around 1.</summary>
    public float[] Levels { get; }

    /// <summary>Pitch of each player as a frequency ratio around 1.</summary>
    public float[] Ratios { get; }

    /// <summary>Moves every player on by <paramref name="seconds" />.</summary>
    /// <param name="seconds">Time since the last call.</param>
    /// <param name="vibratoStrength">0 to 1: how far into its vibrato the note is.</param>
    public void Advance(float seconds, float vibratoStrength)
    {
        var smoothing = seconds * WanderSpeed;
        for (var player = 0; player < Ratios.Length; player++)
        {
            _pitchWander[player] += smoothing * (_noise.NextBipolar() - _pitchWander[player]);
            _levelWander[player] += smoothing * (_noise.NextBipolar() - _levelWander[player]);
            _phases[player] += _rates[player] * seconds;
            if (_phases[player] >= 1f) _phases[player] -= 1f;
            var semitones = _pitchWander[player] * WanderBoost * _depth +
                            _vibrato * vibratoStrength * SignalMath.Sine(_phases[player]);
            Ratios[player] = 1f + semitones * NaturalLogOfSemitone;
            Levels[player] = 1f + _levelWander[player] * WanderBoost * LevelDepth;
        }
    }
}
