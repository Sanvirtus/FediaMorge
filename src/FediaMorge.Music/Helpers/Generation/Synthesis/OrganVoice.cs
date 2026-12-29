// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Music.Models.Generation;

namespace FediaMorge.Music.Helpers.Generation.Synthesis;

/// <summary>
///     Drawbar tonewheel organ: additive sines at the drawbar footages, key-click and percussion transients, and a
///     rotary-speaker style left/right amplitude wobble: the bubbling reggae organ, the blues and jazz comp. With a
///     detuned second reed bank and a slow attack it becomes an accordion.
/// </summary>
public sealed class OrganVoice : SynthesizerVoice
{
    private const int PercussionDrawbar = 3; // the 4' drawbar carries the percussion blip
    private const float CentsPerOctave = 1200f;
    private const float EnvelopeDecay = 0.1f;
    private const float MinimumVelocityGain = 0.6f;
    private const float PercussionDecaySeconds = 0.35f;
    private const float ClickDecaySeconds = 0.006f;
    private const float Silence = 1e-4f;
    private const int RotaryPhaseSteps = 97;
    private const uint SeedMultiplier = 1103515245u; // classic LCG multiplier, spreads neighbouring seeds apart
    private const uint SeedOffset = 12345u;
    private static readonly float[] Footages = [0.5f, 1f, 1.5f, 2f, 3f, 4f, 5f, 8f];
    private readonly float _clickCoefficient = SignalMath.DecayCoefficient(ClickDecaySeconds);

    private readonly OrganPatch _patch;
    private readonly float _percussionCoefficient = SignalMath.DecayCoefficient(PercussionDecaySeconds);
    private readonly float[] _phases = new float[Footages.Length];
    private readonly float[] _reedPhases = new float[Footages.Length];
    private readonly float _reedRatio;
    private Envelope _amplitude;
    private float _click;
    private NoiseSource _noise;
    private float _percussion;
    private float _rotaryPhase;
    private float _velocityGain;

    /// <summary>Creates a voice for <paramref name="patch" />.</summary>
    public OrganVoice(OrganPatch patch, int seed)
    {
        _patch = patch;
        _noise = new NoiseSource((uint)seed * SeedMultiplier + SeedOffset);
        _rotaryPhase = Math.Abs(seed % RotaryPhaseSteps) / (float)RotaryPhaseSteps;
        _reedRatio = MathF.Pow(2f, patch.ReedDetuneCents / CentsPerOctave);
        _amplitude.Set(patch.Attack, EnvelopeDecay, 1f, patch.Release);
    }

    /// <inheritdoc />
    protected override void OnStart(in ScheduledNote note)
    {
        _percussion = _patch.Percussion;
        _click = _patch.KeyClick;
        _velocityGain = MinimumVelocityGain + (1f - MinimumVelocityGain) * note.Velocity;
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
        var rotaryIncrement = _patch.RotaryRate * SignalMath.SamplePeriod;

        for (var sampleIndex = 0; sampleIndex < count; sampleIndex++)
        {
            var sample = RenderDrawbars(increment);
            _percussion *= _percussionCoefficient;
            if (_click > Silence)
            {
                sample += _noise.NextBipolar() * _click;
                _click *= _clickCoefficient;
            }

            _rotaryPhase += rotaryIncrement;
            var wobble = SignalMath.Sine(_rotaryPhase) * _patch.RotaryDepth;
            var level = _amplitude.Next() * _patch.Gain * _velocityGain;
            left[sampleIndex] += sample * level * (1f - wobble);
            right[sampleIndex] += sample * level * (1f + wobble);
        }

        if (!_amplitude.IsActive) IsActive = false;
    }

    private float RenderDrawbars(float increment)
    {
        var sample = 0f;
        var hasReeds = _patch.ReedDetuneCents != 0f;
        for (var drawbar = 0; drawbar < Footages.Length; drawbar++)
        {
            var level = _patch.Drawbars[drawbar];
            var isPercussive = drawbar == PercussionDrawbar && _percussion > Silence;
            if (level <= 0f && !isPercussive) continue;
            var drawbarIncrement = increment * Footages[drawbar];
            if (drawbarIncrement >= SignalMath.MaximumPhaseIncrement) continue;
            var tone = SignalMath.Sine(_phases[drawbar]);
            sample += tone * level;
            if (drawbar == PercussionDrawbar) sample += tone * _percussion;
            _phases[drawbar] = Advance(_phases[drawbar], drawbarIncrement);
            if (!hasReeds) continue;
            sample += SignalMath.Sine(_reedPhases[drawbar]) * level;
            _reedPhases[drawbar] = Advance(_reedPhases[drawbar], drawbarIncrement * _reedRatio);
        }

        return sample;
    }

    private static float Advance(float phase, float increment)
    {
        phase += increment;
        return phase >= 1f ? phase - 1f : phase;
    }
}
