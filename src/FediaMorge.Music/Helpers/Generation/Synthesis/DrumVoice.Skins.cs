// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Music.Helpers.Generation.Synthesis;

/// <summary>Kick, snare, clap, finger snap and rim: the backbeat.</summary>
public sealed partial class DrumVoice
{
    private const float KickClickDecaySeconds = 0.005f;
    private const float KickDriveRange = 2.5f;
    private const float KickMinimumVelocityGain = 0.35f;
    private const float BrushDecayStretch = 1.4f;
    private const float BrushBandFrequency = 3500f;
    private const float BrushAttackSeconds = 0.012f;
    private const float BrushLevel = 0.9f;
    private const float SnareMinimumVelocityGain = 0.25f;
    private const float SnareOvertoneRatio = 1.62f; // the shell's first inharmonic mode
    private const float SnareOvertoneLevel = 0.6f;
    private const float ClapBurstDecaySeconds = 0.012f;
    private const float ClapBandFrequency = 1150f;
    private const float ClapResonance = 0.45f;
    private const float ClapPan = -0.08f;
    private const float ClapBurstSpacingSeconds = 0.0105f;
    private const float ClapBoost = 2.2f;
    private const float SnapBandFrequency = 2800f;
    private const float SnapDecaySeconds = 0.07f;
    private const float SnapPan = 0.18f;
    private const float RimToneDecaySeconds = 0.04f;
    private const float RimClickDecaySeconds = 0.02f;
    private const float RimBandFrequency = 3800f;
    private const float RimResonance = 0.4f;
    private const float RimPan = 0.12f;
    private const float RimToneFrequency = 1700f;
    private const float RimToneLevel = 0.6f;
    private const float RimClickBoost = 1.5f;
    private const float GentleResonance = 0.1f;
    private const float StandardMinimumVelocityGain = 0.3f;

    private void StartSkin()
    {
        switch (_piece)
        {
            case DrumPiece.Kick:
                _pitchCoefficient = SignalMath.SmoothingCoefficient(_kit.KickPitchDecay);
                _amplitudeCoefficient = SignalMath.DecayCoefficient(_kit.KickDecay);
                _noiseCoefficient = SignalMath.DecayCoefficient(KickClickDecaySeconds);
                break;
            case DrumPiece.Snare:
                _toneCoefficient = SignalMath.DecayCoefficient(_kit.SnareToneDecay);
                var wireDecay = _kit.Brushes ? _kit.SnareNoiseDecay * BrushDecayStretch : _kit.SnareNoiseDecay;
                _noiseCoefficient = SignalMath.DecayCoefficient(wireDecay);
                if (_kit.Brushes) _noiseEnvelope = 0f;
                _firstFilter.Set(_kit.Brushes ? BrushBandFrequency : _kit.SnareNoiseHighpass, GentleResonance);
                break;
            case DrumPiece.Clap:
                _amplitudeCoefficient = SignalMath.DecayCoefficient(ClapBurstDecaySeconds);
                _noiseCoefficient = SignalMath.DecayCoefficient(_kit.ClapDecay);
                _firstFilter.Set(ClapBandFrequency, ClapResonance);
                _pan = ClapPan;
                break;
            case DrumPiece.FingerSnap:
                _burst = ClapBursts; // one sharp burst straight into the tail
                _noiseCoefficient = SignalMath.DecayCoefficient(SnapDecaySeconds);
                _firstFilter.Set(SnapBandFrequency, ClapResonance);
                _pan = SnapPan;
                break;
            default:
                _toneCoefficient = SignalMath.DecayCoefficient(RimToneDecaySeconds);
                _noiseCoefficient = SignalMath.DecayCoefficient(RimClickDecaySeconds);
                _firstFilter.Set(RimBandFrequency, RimResonance);
                _pan = RimPan;
                break;
        }
    }

    private float RenderKick(float[] left, float[] right, int count)
    {
        var gain = _kit.KickGain * (KickMinimumVelocityGain + (1f - KickMinimumVelocityGain) * _velocity);
        var drive = 1f + _kit.KickDrive * KickDriveRange;
        for (var index = 0; index < count; index++)
        {
            var frequency = _kit.KickEndFrequency + (_kit.KickStartFrequency - _kit.KickEndFrequency) * _pitchEnvelope;
            _pitchEnvelope *= _pitchCoefficient;
            _phase += frequency * SignalMath.SamplePeriod;
            var body = SignalMath.Sine(_phase) * _amplitudeEnvelope;
            _amplitudeEnvelope *= _amplitudeCoefficient;
            var click = _noise.NextBipolar() * _noiseEnvelope * _kit.KickClick;
            _noiseEnvelope *= _noiseCoefficient;
            var sample = SignalMath.SoftClip((body + click) * drive) * gain;
            left[index] += sample;
            right[index] += sample;
        }

        return _amplitudeEnvelope;
    }

    private float RenderSnare(float[] left, float[] right, int count)
    {
        var gain = _kit.SnareGain * (SnareMinimumVelocityGain + (1f - SnareMinimumVelocityGain) * _velocity);
        var toneMix = _kit.Brushes ? 0f : 1f - _kit.SnareNoiseMix;
        var brushAttackSamples = BrushAttackSeconds * SignalMath.SampleRate;
        var attackStep = 1f / brushAttackSamples;
        for (var index = 0; index < count; index++)
        {
            var shell = SignalMath.Sine(_phase) + SnareOvertoneLevel * SignalMath.Sine(_secondPhase);
            var tone = shell * _toneEnvelope * toneMix;
            _phase += _kit.SnareToneFrequency * SignalMath.SamplePeriod;
            _secondPhase += _kit.SnareToneFrequency * SnareOvertoneRatio * SignalMath.SamplePeriod;
            _toneEnvelope *= _toneCoefficient;

            float wires;
            if (_kit.Brushes)
            {
                // Brush swish: a soft ramp-in, band-passed, with no stick crack.
                var isRamping = _ageSamples + index < brushAttackSamples && !_isKilled;
                _noiseEnvelope = isRamping
                    ? MathF.Min(1f, _noiseEnvelope + attackStep)
                    : _noiseEnvelope * _noiseCoefficient;
                wires = _firstFilter.Bandpass(_noise.NextBipolar()) * _noiseEnvelope * BrushLevel;
            }
            else
            {
                wires = _firstFilter.Highpass(_noise.NextBipolar()) * _noiseEnvelope * _kit.SnareNoiseMix;
                _noiseEnvelope *= _noiseCoefficient;
            }

            var sample = (tone + wires) * gain;
            left[index] += sample;
            right[index] += sample;
        }

        return MathF.Max(_toneEnvelope * toneMix, _noiseEnvelope);
    }

    private float RenderClap(float[] left, float[] right, int count)
    {
        var gain = _kit.ClapGain * (StandardMinimumVelocityGain + (1f - StandardMinimumVelocityGain) * _velocity);
        var burstSpacing = (int)(ClapBurstSpacingSeconds * SignalMath.SampleRate);
        for (var index = 0; index < count; index++)
        {
            // Three quick bursts then a tail: several hands, not one.
            var elapsed = _ageSamples + index;
            if (_burst < ClapBursts && elapsed >= (_burst + 1) * burstSpacing && !_isKilled)
            {
                _burst++;
                _amplitudeEnvelope = 1f;
            }

            var isBursting = _burst < ClapBursts;
            var envelope = isBursting ? _amplitudeEnvelope : _noiseEnvelope;
            if (isBursting) _amplitudeEnvelope *= _amplitudeCoefficient;
            else _noiseEnvelope *= _noiseCoefficient;
            Write(left, right, index, _firstFilter.Bandpass(_noise.NextBipolar()) * envelope * gain * ClapBoost);
        }

        return _burst < ClapBursts ? 1f : _noiseEnvelope;
    }

    private float RenderRim(float[] left, float[] right, int count)
    {
        var gain = _kit.PercussionGain * (StandardMinimumVelocityGain + (1f - StandardMinimumVelocityGain) * _velocity);
        for (var index = 0; index < count; index++)
        {
            var tone = SignalMath.Sine(_phase) * _toneEnvelope;
            _phase += RimToneFrequency * SignalMath.SamplePeriod;
            _toneEnvelope *= _toneCoefficient;
            var click = _firstFilter.Bandpass(_noise.NextBipolar()) * _noiseEnvelope * RimClickBoost;
            _noiseEnvelope *= _noiseCoefficient;
            Write(left, right, index, (tone * RimToneLevel + click) * gain);
        }

        return MathF.Max(_toneEnvelope, _noiseEnvelope);
    }
}
