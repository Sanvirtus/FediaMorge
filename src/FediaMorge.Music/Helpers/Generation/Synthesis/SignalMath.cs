// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Runtime.CompilerServices;

namespace FediaMorge.Music.Helpers.Generation.Synthesis;

/// <summary>
///     Small shared signal-processing building blocks: table sine, band-limiting, pitch conversion, saturation.
/// </summary>
public static class SignalMath
{
    /// <summary>Samples per second as a float, for per-sample math.</summary>
    public const float SampleRate = MusicEngineConstants.SampleRate;

    /// <summary>Seconds per sample.</summary>
    public const float SamplePeriod = 1f / MusicEngineConstants.SampleRate;

    /// <summary>
    ///     Highest phase increment an oscillator partial may have before it would alias (just under half the sample
    ///     rate).
    /// </summary>
    public const float MaximumPhaseIncrement = 0.45f;

    private const int SineTableSize = 4096;
    private const float ConcertPitchFrequency = 440f;
    private const float ConcertPitchNote = 69f;
    private const float SixtyDecibelsInNepers = 6.9078f; // ln(1000): a level falling by 60 dB
    private const float SoftClipLimit = 3f;
    private const float SoftClipNumerator = 27f;
    private const float SoftClipDenominatorSlope = 9f;
    private const float MinimumTimeConstant = 1e-5f;
    private const float DecibelsPerGainDecade = 20f;
    private static readonly float[] SineTable = BuildSineTable();

    /// <summary>Sine of a phase measured in cycles (wrapped to [0, 1)), from a linearly interpolated table.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static float Sine(float phase)
    {
        var position = (phase - MathF.Floor(phase)) * SineTableSize;
        var index = (int)position;
        if (index >= SineTableSize) index = 0;
        var fraction = position - index;
        return SineTable[index] + (SineTable[index + 1] - SineTable[index]) * fraction;
    }

    /// <summary>
    ///     PolyBLEP residual (polynomial band-limited step): subtracted at a waveform jump, it removes most of the
    ///     aliasing a naive saw or square produces.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static float BandLimitedStep(float phase, float increment)
    {
        if (phase < increment)
        {
            var position = phase / increment;
            return position + position - position * position - 1f;
        }

        if (phase > 1f - increment)
        {
            var position = (phase - 1f) / increment;
            return position * position + position + position + 1f;
        }

        return 0f;
    }

    /// <summary>Frequency in hertz of a MIDI note number (69 = A 440 Hz).</summary>
    public static float PitchToFrequency(float pitch)
    {
        return ConcertPitchFrequency * MathF.Pow(2f, (pitch - ConcertPitchNote) / MusicEngineConstants.OctaveSemitones);
    }

    /// <summary>Smooth tanh-like saturation (Padé approximant), exactly ±1 beyond ±3.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static float SoftClip(float value)
    {
        if (value > SoftClipLimit) return 1f;
        if (value < -SoftClipLimit) return -1f;
        var squared = value * value;
        return value * (SoftClipNumerator + squared) / (SoftClipNumerator + SoftClipDenominatorSlope * squared);
    }

    /// <summary>Per-sample multiplier that lowers a level by 60 dB over <paramref name="seconds" />.</summary>
    public static float DecayCoefficient(float seconds)
    {
        return seconds <= 0f ? 0f : MathF.Exp(-SixtyDecibelsInNepers / (seconds * SampleRate));
    }

    /// <summary>One-pole smoothing coefficient with the given time constant.</summary>
    public static float SmoothingCoefficient(float seconds)
    {
        return MathF.Exp(-1f / (MathF.Max(seconds, MinimumTimeConstant) * SampleRate));
    }

    /// <summary>Linear gain of a level in decibels.</summary>
    public static float DecibelsToGain(float decibels)
    {
        return MathF.Pow(10f, decibels / DecibelsPerGainDecade);
    }

    /// <summary>Level in decibels of a linear gain.</summary>
    public static float GainToDecibels(float gain)
    {
        return DecibelsPerGainDecade * MathF.Log10(gain);
    }

    /// <summary>Frequency ratio of an interval in semitones.</summary>
    public static float SemitonesToRatio(float semitones)
    {
        return MathF.Pow(2f, semitones / MusicEngineConstants.OctaveSemitones);
    }

    private static float[] BuildSineTable()
    {
        var table = new float[SineTableSize + 1]; // one extra entry so interpolation never wraps
        for (var index = 0; index <= SineTableSize; index++)
            table[index] = (float)Math.Sin(2 * Math.PI * index / SineTableSize);
        return table;
    }
}
