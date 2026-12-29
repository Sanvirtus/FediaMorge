// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Music.Models.Generation;

namespace FediaMorge.Music.Helpers.Generation.Synthesis;

/// <summary>Renders a <see cref="FrequencyModulationPatch" />: electric pianos, mallets, bells.</summary>
public sealed class FrequencyModulationVoice : SynthesizerVoice
{
    private const float RadiansToCycles = 1f / (2f * MathF.PI);
    private const float CentsPerHalfOctaveSpread = 2400f; // half the detune goes to each side
    private const float VelocityIndexBoost = 1.3f;
    private const float MinimumVelocityGain = 0.35f;
    private const int TremoloPhaseSteps = 100;
    private readonly float _indexCoefficient;
    private readonly float _leftDetune;

    private readonly FrequencyModulationPatch _patch;
    private readonly float _rightDetune;
    private readonly float _tineCoefficient;
    private Envelope _amplitude;
    private float _indexEnvelope;

    private float _leftCarrier;
    private float _modulator;
    private float _peakIndex;
    private float _rightCarrier;
    private float _tine;
    private float _tineEnvelope;
    private float _tremoloPhase;
    private float _velocityGain;

    /// <summary>Creates a voice for <paramref name="patch" />.</summary>
    public FrequencyModulationVoice(FrequencyModulationPatch patch, int seed)
    {
        _patch = patch;
        _indexCoefficient = SignalMath.DecayCoefficient(patch.IndexDecay);
        _tineCoefficient = SignalMath.DecayCoefficient(patch.TineDecay);
        _leftDetune = MathF.Pow(2f, -patch.StereoDetuneCents / CentsPerHalfOctaveSpread);
        _rightDetune = MathF.Pow(2f, patch.StereoDetuneCents / CentsPerHalfOctaveSpread);
        _tremoloPhase = Math.Abs(seed % TremoloPhaseSteps) / (float)TremoloPhaseSteps;
        _amplitude.Set(patch.Attack, patch.Decay, patch.Sustain, patch.Release);
    }

    /// <inheritdoc />
    protected override void OnStart(in ScheduledNote note)
    {
        _indexEnvelope = 1f;
        _tineEnvelope = 1f;
        var velocityScale = 1f - _patch.VelocityToIndex + _patch.VelocityToIndex * note.Velocity * VelocityIndexBoost;
        _peakIndex = _patch.Index * velocityScale * RadiansToCycles;
        _velocityGain = MinimumVelocityGain + (1f - MinimumVelocityGain) * note.Velocity;
        if (!Retriggered)
        {
            _leftCarrier = 0f;
            _rightCarrier = 0f;
            _modulator = 0f;
            _tine = 0f;
        }

        _amplitude.Trigger();
    }

    /// <inheritdoc />
    protected override void OnRelease()
    {
        _amplitude.Release();
    }

    /// <inheritdoc />
    protected override void OnKill()
    {
        _amplitude.Kill();
    }

    /// <inheritdoc />
    protected override void OnRender(float[] left, float[] right, int count)
    {
        var increment = SignalMath.PitchToFrequency(Pitch + PitchOffset) * SignalMath.SamplePeriod;
        var carrierIncrement = increment * _patch.CarrierRatio;
        var modulatorIncrement = increment * _patch.ModulatorRatio;
        var tremoloIncrement = _patch.TremoloRate * SignalMath.SamplePeriod;

        for (var sampleIndex = 0; sampleIndex < count; sampleIndex++)
        {
            var index = _peakIndex * (_patch.IndexSustain + (1f - _patch.IndexSustain) * _indexEnvelope);
            _indexEnvelope *= _indexCoefficient;
            var modulation = SignalMath.Sine(_modulator) * index;
            _modulator = Wrap(_modulator + modulatorIncrement);

            var leftSample = SignalMath.Sine(_leftCarrier + modulation);
            var rightSample = SignalMath.Sine(_rightCarrier + modulation);
            _leftCarrier = Wrap(_leftCarrier + carrierIncrement * _leftDetune);
            _rightCarrier = Wrap(_rightCarrier + carrierIncrement * _rightDetune);

            var tine = NextTine(increment);
            var leftPan = 1f;
            var rightPan = 1f;
            if (_patch.TremoloDepth > 0f)
            {
                _tremoloPhase += tremoloIncrement;
                var oscillation = SignalMath.Sine(_tremoloPhase) * _patch.TremoloDepth;
                leftPan = 1f - oscillation;
                rightPan = 1f + oscillation;
            }

            var level = _amplitude.Next() * _patch.Gain * _velocityGain;
            left[sampleIndex] += (leftSample + tine) * level * leftPan;
            right[sampleIndex] += (rightSample + tine) * level * rightPan;
        }

        if (!_amplitude.IsActive) IsActive = false;
    }

    private float NextTine(float increment)
    {
        if (_patch.TineMix <= 0f) return 0f;
        var tine = SignalMath.Sine(_tine) * _patch.TineMix * _tineEnvelope;
        _tineEnvelope *= _tineCoefficient;
        _tine = Wrap(_tine + MathF.Min(increment * _patch.TineRatio, SignalMath.MaximumPhaseIncrement));
        return tine;
    }

    private static float Wrap(float phase)
    {
        return phase >= 1f ? phase - 1f : phase;
    }
}
