// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Music.Helpers.Generation.Synthesis;

/// <summary>Toms, taiko and timpani: the deep, pitched skins.</summary>
public sealed partial class DrumVoice
{
    private const float LowTomFrequency = 88f;
    private const float MidTomFrequency = 125f;
    private const float HighTomFrequency = 175f;
    private const float TaikoFrequency = 62f;
    private const float TomPan = 0.3f;
    private const float TaikoPitchSeconds = 0.05f;
    private const float TomPitchSeconds = 0.06f;
    private const float TaikoDecaySeconds = 0.95f;
    private const float TaikoSkinSeconds = 0.16f;
    private const float TomSkinSeconds = 0.05f;
    private const float TaikoSkinCutoff = 450f;
    private const float TomSkinCutoff = 1200f;
    private const float TaikoGain = 1.8f;
    private const float TomGain = 1.3f;
    private const float TaikoSweep = 1.1f;
    private const float TomSweep = 0.55f;
    private const float TaikoSkinLevel = 1.2f;
    private const float TomSkinLevel = 0.5f;
    private const float TomDrive = 1.3f;
    private const float DefaultTimpaniPitch = 41f; // F2, a typical timpani note
    private const float TimpaniPitchSeconds = 0.12f;
    private const float TimpaniDecaySeconds = 2.4f;
    private const float TimpaniMalletSeconds = 0.05f;
    private const float TimpaniMalletCutoff = 700f;
    private const float TimpaniGain = 1.4f;
    private const float TimpaniMinimumVelocityGain = 0.25f;
    private const float TimpaniSettle = 0.025f;
    private const float TimpaniSecondMode = 1.505f; // a kettle drum's modes sit near a fifth and an octave
    private const float TimpaniThirdMode = 1.99f;
    private const float TimpaniSecondLevel = 0.45f;
    private const float TimpaniThirdLevel = 0.25f;

    private void StartTom(float pitch)
    {
        (_frequency, _pan) = _piece switch
        {
            DrumPiece.TomLow => (LowTomFrequency, -TomPan),
            DrumPiece.TomMid => (MidTomFrequency, 0f),
            DrumPiece.TomHigh => (HighTomFrequency, TomPan),
            _ => (TaikoFrequency, 0f)
        };

        // A tuned tom (pitch given) follows the song's key instead.
        if (pitch > 0 && _piece != DrumPiece.Taiko) _frequency = SignalMath.PitchToFrequency(pitch);

        var isTaiko = _piece == DrumPiece.Taiko;
        _pitchCoefficient = SignalMath.SmoothingCoefficient(isTaiko ? TaikoPitchSeconds : TomPitchSeconds);
        _amplitudeCoefficient = SignalMath.DecayCoefficient(isTaiko ? TaikoDecaySeconds : _kit.TomDecay);
        _noiseCoefficient = SignalMath.DecayCoefficient(isTaiko ? TaikoSkinSeconds : TomSkinSeconds);
        _firstFilter.Set(isTaiko ? TaikoSkinCutoff : TomSkinCutoff, GentleResonance);
    }

    private void StartTimpani(float pitch)
    {
        _frequency = SignalMath.PitchToFrequency(pitch > 0 ? pitch : DefaultTimpaniPitch);
        _pitchCoefficient = SignalMath.SmoothingCoefficient(TimpaniPitchSeconds);
        _amplitudeCoefficient = SignalMath.DecayCoefficient(TimpaniDecaySeconds);
        _noiseCoefficient = SignalMath.DecayCoefficient(TimpaniMalletSeconds);
        _firstFilter.Set(TimpaniMalletCutoff, GentleResonance);
    }

    private float RenderTom(float[] left, float[] right, int count)
    {
        var isTaiko = _piece == DrumPiece.Taiko;
        var velocityGain = StandardMinimumVelocityGain + (1f - StandardMinimumVelocityGain) * _velocity;
        var gain = _kit.PercussionGain * (isTaiko ? TaikoGain : TomGain) * velocityGain;
        var sweep = isTaiko ? TaikoSweep : TomSweep;
        var skinLevel = isTaiko ? TaikoSkinLevel : TomSkinLevel;
        for (var index = 0; index < count; index++)
        {
            var frequency = _frequency * (1f + sweep * _pitchEnvelope);
            _pitchEnvelope *= _pitchCoefficient;
            _phase += frequency * SignalMath.SamplePeriod;
            var body = SignalMath.Sine(_phase) * _amplitudeEnvelope;
            _amplitudeEnvelope *= _amplitudeCoefficient;
            var skin = _firstFilter.Lowpass(_noise.NextBipolar()) * _noiseEnvelope * skinLevel;
            _noiseEnvelope *= _noiseCoefficient;
            Write(left, right, index, SignalMath.SoftClip((body + skin) * TomDrive) * gain);
        }

        return _amplitudeEnvelope;
    }

    private float RenderTimpani(float[] left, float[] right, int count)
    {
        var velocityGain = TimpaniMinimumVelocityGain + (1f - TimpaniMinimumVelocityGain) * _velocity;
        var gain = _kit.PercussionGain * TimpaniGain * velocityGain;
        for (var index = 0; index < count; index++)
        {
            // A slight downward settle in pitch right after the strike.
            var frequency = _frequency * (1f + TimpaniSettle * _pitchEnvelope);
            _pitchEnvelope *= _pitchCoefficient;
            var increment = frequency * SignalMath.SamplePeriod;
            var tone = SignalMath.Sine(_phase)
                       + TimpaniSecondLevel * SignalMath.Sine(_secondPhase)
                       + TimpaniThirdLevel * SignalMath.Sine(_thirdPhase);
            _phase += increment;
            _secondPhase += increment * TimpaniSecondMode;
            _thirdPhase += increment * TimpaniThirdMode;
            var mallet = _firstFilter.Lowpass(_noise.NextBipolar()) * _noiseEnvelope;
            _noiseEnvelope *= _noiseCoefficient;
            var sample = (tone * _amplitudeEnvelope + mallet) * gain;
            _amplitudeEnvelope *= _amplitudeCoefficient;
            left[index] += sample;
            right[index] += sample;
        }

        return _amplitudeEnvelope;
    }
}
