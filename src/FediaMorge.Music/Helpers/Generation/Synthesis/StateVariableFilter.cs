// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Runtime.CompilerServices;

namespace FediaMorge.Music.Helpers.Generation.Synthesis;

/// <summary>
///     Topology-preserving state-variable filter (Andrew Simper's formulation): stable and in tune under fast cutoff
///     modulation and high resonance, which filter envelopes, acid lines and build-up sweeps need. One instance filters
///     one channel.
/// </summary>
public struct StateVariableFilter
{
    private const float MinimumCutoff = 16f;
    private const float MaximumCutoffFraction = 0.45f; // of the sample rate, safely under Nyquist
    private const float ButterworthDamping = 1.4142f; // √2: no resonance peak

    private const float
        ResonanceDampingRange = 1.36f; // leaves a little damping at full resonance, so it never self-oscillates

    private float _firstState;
    private float _secondState;
    private float _firstGain;
    private float _secondGain;
    private float _thirdGain;
    private float _damping;

    /// <summary>Sets the cutoff and resonance (0 = gentle, approaching 1 = sharp peak).</summary>
    public void Set(float cutoffFrequency, float resonance)
    {
        cutoffFrequency = Math.Clamp(cutoffFrequency, MinimumCutoff, SignalMath.SampleRate * MaximumCutoffFraction);
        var warped = MathF.Tan(MathF.PI * cutoffFrequency * SignalMath.SamplePeriod);
        _damping = ButterworthDamping - ResonanceDampingRange * Math.Clamp(resonance, 0f, 1f);
        _firstGain = 1f / (1f + warped * (warped + _damping));
        _secondGain = warped * _firstGain;
        _thirdGain = warped * _secondGain;
    }

    /// <summary>Clears the filter memory (only for silent voices; mid-sound it would click).</summary>
    public void Reset()
    {
        _firstState = 0f;
        _secondState = 0f;
    }

    /// <summary>Filters one sample, keeping the low frequencies.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public float Lowpass(float input)
    {
        Tick(input, out _, out var low);
        return low;
    }

    /// <summary>Filters one sample, keeping the band around the cutoff.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public float Bandpass(float input)
    {
        Tick(input, out var band, out _);
        return band;
    }

    /// <summary>Filters one sample, keeping the high frequencies.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public float Highpass(float input)
    {
        Tick(input, out var band, out var low);
        return input - _damping * band - low;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void Tick(float input, out float band, out float low)
    {
        var difference = input - _secondState;
        band = _firstGain * _firstState + _secondGain * difference;
        low = _secondState + _secondGain * _firstState + _thirdGain * difference;
        _firstState = 2f * band - _firstState;
        _secondState = 2f * low - _secondState;
    }
}
