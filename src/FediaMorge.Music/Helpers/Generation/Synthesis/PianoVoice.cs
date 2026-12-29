// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Runtime.Intrinsics;
using FediaMorge.Music.Models.Generation;

namespace FediaMorge.Music.Helpers.Generation.Synthesis;

/// <summary>
///     Additive piano. A note is a bank of up to 32 decaying sine waves, eight at a time in one SIMD vector: the
///     string's partials, stretched slightly sharp as in real stiff wire, with the ones that have a node under the
///     hammer missing. The lowest partials come twice, from two strings that are not quite in tune: one fades
///     quickly, the other keeps ringing, which gives the piano its loud strike and its long, gently beating tail. A
///     knock of the hammer and the wood sits under the attack.
/// </summary>
public sealed class PianoVoice : SynthesizerVoice
{
    private const int Lanes = 8;
    private const int BankCount = PianoSpectrum.OscillatorCount / Lanes;
    private const float LoudnessCurve = 1.3f;
    private const float KnockDecaySeconds = 0.028f;
    private const float KnockBaseFrequency = 260f;
    private const float KnockVelocityFrequency = 700f;
    private const float KnockResonance = 0.25f;
    private const float DamperSeconds = 0.3f;
    private const float KillSeconds = 0.02f;
    private const float PanCentrePitch = 60f;
    private const float PanPitchRange = 36f;
    private const float PanWidth = 0.35f;
    private const float Silence = 1e-4f;
    private const float InaudiblePartial = 1e-9f;
    private const float RetuneThreshold = 1e-4f;
    private const uint SeedMultiplier = 2891336453u; // LCG multiplier, spreads neighbouring seeds apart
    private const uint SeedOffset = 7u;
    private readonly Vector256<float>[] _cosines = new Vector256<float>[BankCount];
    private readonly Vector256<float>[] _imaginary = new Vector256<float>[BankCount];
    private readonly PianoPatch _patch;
    private readonly Vector256<float>[] _real = new Vector256<float>[BankCount];
    private readonly Vector256<float>[] _sines = new Vector256<float>[BankCount];
    private readonly PianoSpectrum _spectrum = new();
    private float _damperSeconds;
    private float _knockCoefficient;
    private StateVariableFilter _knockFilter;
    private float _knockLevel;
    private NoiseSource _noise;
    private float _pan;
    private float _tunedOffset;

    /// <summary>Creates a voice for <paramref name="patch" />.</summary>
    public PianoVoice(PianoPatch patch, int seed)
    {
        _patch = patch;
        _noise = new NoiseSource((uint)seed * SeedMultiplier + SeedOffset);
    }

    /// <inheritdoc />
    protected override void OnStart(in ScheduledNote note)
    {
        var velocity = note.Velocity;
        _damperSeconds = 0f;
        _spectrum.Strike(_patch, note.Pitch, velocity, MathF.Pow(velocity, LoudnessCurve) * _patch.Gain);
        for (var bank = 0; bank < BankCount; bank++)
        {
            _real[bank] = Vector256<float>.Zero;
            _imaginary[bank] = Vector256.Create(_spectrum.Levels, bank * Lanes);
        }

        Tune();
        _knockLevel = _patch.Hammer * velocity;
        _knockCoefficient = SignalMath.DecayCoefficient(KnockDecaySeconds);
        _knockFilter.Set(KnockBaseFrequency + KnockVelocityFrequency * velocity, KnockResonance);
        _knockFilter.Reset();
        _pan = Math.Clamp((note.Pitch - PanCentrePitch) / PanPitchRange, -1f, 1f) * PanWidth;
    }

    /// <inheritdoc />
    protected override void OnRelease()
    {
        // The damper falls on the strings: everything fades within about 0.3 s.
        _damperSeconds = DamperSeconds;
        Tune();
    }

    /// <inheritdoc />
    protected override void OnKill()
    {
        _damperSeconds = KillSeconds;
        Tune();
    }

    /// <inheritdoc />
    protected override void OnRender(float[] left, float[] right, int count)
    {
        if (MathF.Abs(PitchOffset - _tunedOffset) > RetuneThreshold) Tune();
        var leftPan = 1f - _pan;
        var rightPan = 1f + _pan;
        for (var sampleIndex = 0; sampleIndex < count; sampleIndex++)
        {
            var sample = Vector256.Sum(NextPartials());
            if (_knockLevel > Silence)
            {
                sample += _knockFilter.Lowpass(_noise.NextBipolar()) * _knockLevel;
                _knockLevel *= _knockCoefficient;
            }

            left[sampleIndex] += sample * leftPan;
            right[sampleIndex] += sample * rightPan;
        }

        if (Loudness() < Silence) IsActive = false;
    }

    /// <summary>Turns every oscillator by one sample; the rotation also shrinks it, which is the decay.</summary>
    private Vector256<float> NextPartials()
    {
        var sum = Vector256<float>.Zero;
        for (var bank = 0; bank < BankCount; bank++)
        {
            var real = _real[bank];
            var imaginary = _imaginary[bank];
            _imaginary[bank] = imaginary * _cosines[bank] - real * _sines[bank];
            real = real * _cosines[bank] + imaginary * _sines[bank];
            _real[bank] = real;
            sum += real;
        }

        return sum;
    }

    /// <summary>
    ///     Adds up what still rings, and stops the partials that no longer do: left alone they would shrink into the
    ///     range of numbers that processors handle many times slower.
    /// </summary>
    private float Loudness()
    {
        var total = 0f;
        for (var bank = 0; bank < BankCount; bank++)
        {
            var levels = Vector256.Abs(_real[bank]) + Vector256.Abs(_imaginary[bank]);
            var isRinging = Vector256.GreaterThan(levels, Vector256.Create(InaudiblePartial));
            _real[bank] = Vector256.ConditionalSelect(isRinging, _real[bank], Vector256<float>.Zero);
            _imaginary[bank] = Vector256.ConditionalSelect(isRinging, _imaginary[bank], Vector256<float>.Zero);
            total += Vector256.Sum(levels);
        }

        return total;
    }

    /// <summary>Works out the rotation of every oscillator from its frequency and decay.</summary>
    private void Tune()
    {
        _tunedOffset = PitchOffset;
        Span<float> cosines = stackalloc float[PianoSpectrum.OscillatorCount];
        Span<float> sines = stackalloc float[PianoSpectrum.OscillatorCount];
        var fundamental = SignalMath.PitchToFrequency(Pitch + PitchOffset);
        var damper = _damperSeconds > 0f ? SignalMath.DecayCoefficient(_damperSeconds) : 1f;
        for (var index = 0; index < PianoSpectrum.OscillatorCount; index++)
        {
            var angle = MathF.Tau * fundamental * _spectrum.Ratios[index] * SignalMath.SamplePeriod;
            var decay = _spectrum.Decays[index] * damper;
            cosines[index] = MathF.Cos(angle) * decay;
            sines[index] = MathF.Sin(angle) * decay;
        }

        for (var bank = 0; bank < BankCount; bank++)
        {
            _cosines[bank] = Vector256.Create(cosines.Slice(bank * Lanes, Lanes));
            _sines[bank] = Vector256.Create(sines.Slice(bank * Lanes, Lanes));
        }
    }
}
