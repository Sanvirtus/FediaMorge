// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Runtime.CompilerServices;
using FediaMorge.Music.Models.Generation;

namespace FediaMorge.Music.Helpers.Generation.Synthesis;

/// <summary>
///     Renders a <see cref="SubtractivePatch" />. Pitch, vibrato and filter coefficients update at control rate
///     (every 8 samples); oscillators, filter and envelopes run per sample.
/// </summary>
public sealed class SubtractiveVoice : SynthesizerVoice
{
    private const int MaximumUnison = 7;
    private const int ControlInterval = 8; // a power of two: the control check is a bit mask
    private const uint SeedMultiplier = 2654435761u; // Knuth's multiplicative hash, spreads neighbouring seeds apart
    private const uint SeedOffset = 17u;
    private const float CentsPerOctave = 1200f;
    private const float EqualPowerScale = 1.4142f; // √2 restores unity gain at centre after the equal-power pan law
    private const float GlideTimeDivisor = 3f; // the smoothing reaches ~95% of the target within the glide time
    private const float DriveRange = 4f;
    private const float VibratoFadeSeconds = 0.4f;
    private const float KeyTrackCentrePitch = 60f;
    private const float AverageVelocity = 0.6f;
    private const float ScoopSeconds = 0.035f;
    private readonly float[] _detuneRatios = new float[MaximumUnison];
    private readonly FormantBank? _formants;
    private readonly float _glideCoefficient;
    private readonly float[] _leftGains = new float[MaximumUnison];

    private readonly SubtractivePatch _patch;
    private readonly float[] _phases = new float[MaximumUnison];
    private readonly PlayerDrift? _players;
    private readonly float[] _rightGains = new float[MaximumUnison];
    private readonly float _secondRatio;
    private readonly int _unison;
    private float _ageSeconds;
    private Envelope _amplitude;
    private float _baseIncrement;
    private float _currentPitch;
    private Envelope _filterEnvelope;
    private float _filterLevel;
    private bool _isLegato;
    private StateVariableFilter _leftFilter;
    private NoiseSource _noise;
    private StateVariableFilter _rightFilter;

    private float _secondPhase;
    private float _subPhase;
    private float _targetPitch;
    private float _velocity;
    private float _velocityGain;
    private float _vibratoPhase;

    /// <summary>Creates a voice for <paramref name="patch" />.</summary>
    public SubtractiveVoice(SubtractivePatch patch, int seed)
    {
        _patch = patch;
        _noise = new NoiseSource((uint)seed * SeedMultiplier + SeedOffset);
        _unison = Math.Clamp(patch.Unison, 1, MaximumUnison);
        var normalization = 1f / MathF.Sqrt(_unison);
        for (var voiceIndex = 0; voiceIndex < _unison; voiceIndex++)
        {
            var offset = _unison == 1 ? 0f : voiceIndex / (float)(_unison - 1) * 2f - 1f;
            _detuneRatios[voiceIndex] = MathF.Pow(2f, offset * patch.DetuneCents / CentsPerOctave);
            var pan = offset * patch.Spread;
            _leftGains[voiceIndex] = MathF.Sqrt(0.5f * (1f - pan)) * normalization * EqualPowerScale;
            _rightGains[voiceIndex] = MathF.Sqrt(0.5f * (1f + pan)) * normalization * EqualPowerScale;
        }

        if (patch.Drift > 0f) _players = new PlayerDrift(patch, _unison, seed);
        _secondRatio = SignalMath.SemitonesToRatio(patch.SecondSemitones);
        _glideCoefficient = patch.Glide > 0f
            ? MathF.Pow(SignalMath.SmoothingCoefficient(patch.Glide / GlideTimeDivisor), ControlInterval)
            : 0f;
        if (patch.Formants.Length > 0) _formants = new FormantBank(patch.Formants);
        _amplitude.Set(patch.Attack, patch.Decay, patch.Sustain, patch.Release);
        _filterEnvelope.Set(patch.FilterAttack, patch.FilterDecay, patch.FilterSustain, patch.FilterRelease);
    }

    /// <inheritdoc />
    protected override void OnStart(in ScheduledNote note)
    {
        _isLegato = false;
        _currentPitch = note.Pitch;
        _targetPitch = note.Pitch;
        SetVelocity(note.Velocity);
        _ageSeconds = 0f;
        _amplitude.Trigger();
        _filterEnvelope.Trigger();
        if (Retriggered) return;

        // Fresh note: random start phases (identical unison phases would sum into one loud comb-filtered "zap" on
        // every note-on) and a clean filter. A retriggered, still-sounding voice keeps both: jumping them
        // mid-waveform is an audible click.
        for (var voiceIndex = 0; voiceIndex < _unison; voiceIndex++) _phases[voiceIndex] = _noise.NextUnipolar();
        _formants?.Reset();
        _leftFilter.Reset();
        _rightFilter.Reset();
    }

    /// <inheritdoc />
    protected override void OnLegato(in ScheduledNote note)
    {
        _isLegato = true;
        _targetPitch = note.Pitch;
        SetVelocity(note.Velocity);
        if (!_amplitude.IsActive || _amplitude.IsReleasing) _amplitude.Trigger();
    }

    /// <inheritdoc />
    protected override void OnRelease()
    {
        _amplitude.Release();
        _filterEnvelope.Release();
    }

    /// <inheritdoc />
    protected override void OnKill()
    {
        _amplitude.Kill();
    }

    /// <inheritdoc />
    protected override void OnRender(float[] left, float[] right, int count)
    {
        for (var sampleIndex = 0; sampleIndex < count; sampleIndex++)
        {
            if ((sampleIndex & (ControlInterval - 1)) == 0) UpdateControl(sampleIndex);
            _filterLevel = _filterEnvelope.Next();
            RenderOscillators(out var leftSample, out var rightSample);
            leftSample = _leftFilter.Lowpass(leftSample);
            rightSample = _rightFilter.Lowpass(rightSample);
            _formants?.Process(ref leftSample, ref rightSample);
            if (_patch.Drive > 0f)
            {
                // Saturation adds harmonics and grit; dividing by √drive keeps perceived loudness roughly level.
                var drive = 1f + _patch.Drive * DriveRange;
                var makeup = 1f / MathF.Sqrt(drive);
                leftSample = SignalMath.SoftClip(leftSample * drive) * makeup;
                rightSample = SignalMath.SoftClip(rightSample * drive) * makeup;
            }

            var level = _amplitude.Next() * _patch.Gain * _velocityGain;
            left[sampleIndex] += leftSample * level;
            right[sampleIndex] += rightSample * level;
        }

        _ageSeconds += count * SignalMath.SamplePeriod;
        if (!_amplitude.IsActive) IsActive = false;
    }

    private void SetVelocity(float velocity)
    {
        _velocity = velocity;
        _velocityGain = 1f - _patch.VelocitySensitivity + _patch.VelocitySensitivity * velocity;
    }

    private void RenderOscillators(out float leftSample, out float rightSample)
    {
        leftSample = 0f;
        rightSample = 0f;
        for (var voiceIndex = 0; voiceIndex < _unison; voiceIndex++)
        {
            var increment = _baseIncrement * _detuneRatios[voiceIndex];
            if (_players is not null) increment *= _players.Ratios[voiceIndex];
            var sample = Oscillate(_patch.Shape, ref _phases[voiceIndex], increment, _patch.PulseWidth);
            if (_players is not null) sample *= _players.Levels[voiceIndex];
            leftSample += sample * _leftGains[voiceIndex];
            rightSample += sample * _rightGains[voiceIndex];
        }

        var shared = 0f;
        if (_patch.SecondMix > 0f)
        {
            shared += Oscillate(_patch.SecondShape, ref _secondPhase, _baseIncrement * _secondRatio, 0.5f) *
                      _patch.SecondMix;
        }

        if (_patch.SubMix > 0f)
        {
            _subPhase += _baseIncrement * 0.5f;
            if (_subPhase >= 1f) _subPhase -= 1f;
            shared += SignalMath.Sine(_subPhase) * _patch.SubMix;
        }

        if (_patch.NoiseMix > 0f) shared += _noise.NextBipolar() * _patch.NoiseMix;
        leftSample += shared;
        rightSample += shared;
    }

    private void UpdateControl(int sampleIndex)
    {
        _currentPitch = _glideCoefficient > 0f
            ? _targetPitch + (_currentPitch - _targetPitch) * _glideCoefficient
            : _targetPitch;

        var vibrato = 0f;
        if (_players is not null)
        {
            var strength = Math.Clamp((_ageSeconds - _patch.VibratoDelay) / VibratoFadeSeconds, 0f, 1f);
            _players.Advance(ControlInterval * SignalMath.SamplePeriod, strength);
        }
        else if (_patch.VibratoDepth > 0f)
        {
            _vibratoPhase += _patch.VibratoRate * SignalMath.SamplePeriod * ControlInterval;
            var fadeIn = Math.Clamp((_ageSeconds - _patch.VibratoDelay) / VibratoFadeSeconds, 0f, 1f);
            vibrato = _patch.VibratoDepth * fadeIn * SignalMath.Sine(_vibratoPhase);
        }

        var pitch = _currentPitch + vibrato + PitchOffset;
        if (_patch.Scoop > 0f && !_isLegato)
            pitch -= _patch.Scoop * MathF.Exp(-(_ageSeconds + sampleIndex * SignalMath.SamplePeriod) / ScoopSeconds);
        _baseIncrement = MathF.Min(SignalMath.PitchToFrequency(pitch) * SignalMath.SamplePeriod,
            SignalMath.MaximumPhaseIncrement);
        var octaves = _patch.KeyTrack * (pitch - KeyTrackCentrePitch) / MusicEngineConstants.OctaveSemitones
                      + _patch.FilterEnvelopeOctaves * _filterLevel;
        var cutoff = _patch.Cutoff * CutoffScale * MathF.Pow(2f, octaves)
                     * (1f + _patch.VelocityToCutoff * (_velocity - AverageVelocity));
        _leftFilter.Set(cutoff, _patch.Resonance);
        _rightFilter.Set(cutoff, _patch.Resonance);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static float Oscillate(OscillatorShape shape, ref float phase, float increment, float pulseWidth)
    {
        var position = phase;
        float value;
        switch (shape)
        {
            case OscillatorShape.Saw:
                value = 2f * position - 1f - SignalMath.BandLimitedStep(position, increment);
                break;
            case OscillatorShape.Square:
                var fallingEdge = position + 1f - pulseWidth;
                if (fallingEdge >= 1f) fallingEdge -= 1f;
                value = (position < pulseWidth ? 1f : -1f)
                        + SignalMath.BandLimitedStep(position, increment)
                        - SignalMath.BandLimitedStep(fallingEdge, increment);
                break;
            case OscillatorShape.Triangle:
                value = 1f - 4f * MathF.Abs(position - 0.5f);
                break;
            default:
                value = SignalMath.Sine(position);
                break;
        }

        position += increment;
        if (position >= 1f) position -= 1f;
        phase = position;
        return value;
    }
}
