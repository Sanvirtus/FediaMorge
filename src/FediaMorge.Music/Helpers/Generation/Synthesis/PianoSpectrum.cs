// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Music.Models.Generation;

namespace FediaMorge.Music.Helpers.Generation.Synthesis;

/// <summary>What a struck piano note is made of: the pitch, loudness and decay of each of its sine waves.</summary>
public sealed class PianoSpectrum
{
    /// <summary>Sine waves in one note.</summary>
    public const int OscillatorCount = 32;

    private const int DoubledPartials = 10; // these come from two strings, the rest from one
    private const int PartialCount = OscillatorCount - DoubledPartials;
    private const float StrikePoint = 0.122f; // the hammer hits about an eighth of the way along the string
    private const float NodeFloor = 0.08f;
    private const float MiddleInharmonicity = 0.0004f; // at middle C
    private const float InharmonicityOctaves = 1.1f; // doublings for every octave up
    private const float MiddleC = 60f;
    private const float Octave = 12f;
    private const float SoftHammerFrequency = 420f;
    private const float HardHammerFrequency = 3600f;
    private const float HammerPitchFollow = 0.4f;
    private const float SlowShare = 0.3f;
    private const float SlowDecayRatio = 3.2f;
    private const float MiddleDecaySeconds = 4.2f;
    private const float DecayHalvingSemitones = 17f;
    private const float FrictionFrequency = 2600f; // partials around this pitch already die twice as fast
    private const float CentsPerOctave = 1200f;
    private const float MaximumFrequency = 15000f;
    private const float LevelBoost = 3f; // the partials rarely peak together

    /// <summary>Decay per sample of each sine wave.</summary>
    public float[] Decays { get; } = new float[OscillatorCount];

    /// <summary>Starting level of each sine wave.</summary>
    public float[] Levels { get; } = new float[OscillatorCount];

    /// <summary>Frequency of each sine wave relative to the note's.</summary>
    public float[] Ratios { get; } = new float[OscillatorCount];

    /// <summary>Works out the sound of one key.</summary>
    /// <param name="patch">The piano.</param>
    /// <param name="pitch">The key, a MIDI note.</param>
    /// <param name="velocity">How hard it is struck: a faster hammer is a brighter one.</param>
    /// <param name="loudness">Level of the whole note.</param>
    public void Strike(PianoPatch patch, float pitch, float velocity, float loudness)
    {
        var fundamental = SignalMath.PitchToFrequency(pitch);
        var octaves = (pitch - MiddleC) / Octave;
        var stiffness = MiddleInharmonicity * MathF.Pow(2f, octaves * InharmonicityOctaves);
        var hammer = (SoftHammerFrequency + (HardHammerFrequency - SoftHammerFrequency) * velocity * patch.Brightness)
                     * MathF.Pow(2f, octaves * HammerPitchFollow);
        var decaySeconds = MiddleDecaySeconds * patch.DecayScale *
                           MathF.Pow(2f, (MiddleC - pitch) / DecayHalvingSemitones);
        var detune = MathF.Pow(2f, patch.DetuneCents / CentsPerOctave);
        var total = 0f;
        for (var index = 0; index < PartialCount; index++)
        {
            var partial = index + 1;
            var ratio = partial * MathF.Sqrt(1f + stiffness * partial * partial);
            var frequency = fundamental * ratio;
            var node = NodeFloor + MathF.Abs(MathF.Sin(MathF.PI * partial * StrikePoint));
            var level = frequency > MaximumFrequency ? 0f : node * MathF.Exp(-frequency / hammer) / MathF.Sqrt(partial);
            var seconds = decaySeconds / (1f + frequency / FrictionFrequency);
            total += level;
            Set(index, ratio, level, seconds);
            if (index >= DoubledPartials) continue;
            Set(index, ratio, level * (1f - SlowShare), seconds);
            Set(PartialCount + index, ratio * detune, level * SlowShare, seconds * SlowDecayRatio);
        }

        var scale = total > 0f ? loudness / total * LevelBoost : 0f;
        for (var index = 0; index < OscillatorCount; index++) Levels[index] *= scale;
    }

    private void Set(int index, float ratio, float level, float seconds)
    {
        Ratios[index] = ratio;
        Levels[index] = level;
        Decays[index] = SignalMath.DecayCoefficient(seconds);
    }
}
