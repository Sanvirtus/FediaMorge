// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Music.Helpers.Generation.Synthesis;

/// <summary>Cymbals, hats, tambourine and shaker.</summary>
public sealed partial class DrumVoice
{
    private const float HatBandFrequency = 9500f;
    private const float HatHighpass = 6500f;
    private const float HatPan = 0.22f;
    private const float RideTune = 0.78f;
    private const float RideMetal = 0.9f;
    private const float RideBandFrequency = 6200f;
    private const float RideHighpass = 3200f;
    private const float RidePan = -0.25f;
    private const float RideBellLevel = 0.5f;
    private const float RideBellDecaySeconds = 0.7f;
    private const float RideBellFrequency = 3150f;
    private const float RideBellMix = 0.25f;
    private const float CrashTune = 1.1f;
    private const float CrashMetal = 0.45f;
    private const float CrashNoise = 0.7f;
    private const float CrashBandFrequency = 9000f;
    private const float CrashHighpass = 3500f;
    private const float CrashPanRange = 0.35f;
    private const float CrashAttackSeconds = 0.003f;
    private const float TambourineTune = 2.2f;
    private const float TambourineMetal = 0.6f;
    private const float TambourineNoise = 0.5f;
    private const float TambourineDecaySeconds = 0.18f;
    private const float TambourineBandFrequency = 10000f;
    private const float TambourineHighpass = 7500f;
    private const float TambourineGain = 0.7f;
    private const float TambourinePan = -0.3f;
    private const float ShakerDecaySeconds = 0.07f;
    private const float ShakerBandFrequency = 7000f;
    private const float ShakerHighpass = 4000f;
    private const float ShakerGain = 0.55f;
    private const float ShakerPan = 0.35f;
    private const float ShakerAttackSeconds = 0.012f;
    private const float MetalBandResonance = 0.25f;
    private const float MetalBandBoost = 1.5f;
    private const float MetalDryLevel = 0.3f;

    private const float MetalMinimumVelocityGain = 0.2f;

    // The six square-wave frequencies of the classic 808 cymbal circuit: summed, they make an inharmonic metallic
    // cluster that reads as "cymbal" far better than plain noise.
    private static readonly float[] MetalFrequencies = [205.3f, 304.4f, 369.6f, 522.7f, 540f, 800f];

    private readonly float[] _metalPhases = new float[MetalFrequencies.Length];
    private float _attackSamples;
    private float _metalMix;
    private float _metalTune;
    private float _noiseMix;
    private float _pieceGain;

    private void StartMetalOrNoise()
    {
        Array.Clear(_metalPhases);
        _attackSamples = 0f;
        switch (_piece)
        {
            case DrumPiece.ClosedHat or DrumPiece.OpenHat:
                var hatDecay = _piece == DrumPiece.OpenHat ? _kit.OpenHatDecay : _kit.ClosedHatDecay;
                SetMetal(_kit.HatTune, 1f, _kit.CymbalNoise, hatDecay, HatBandFrequency, HatHighpass, _kit.HatGain,
                    HatPan);
                break;
            case DrumPiece.Ride:
                SetMetal(_kit.HatTune * RideTune, RideMetal, _kit.CymbalNoise, _kit.RideDecay, RideBandFrequency,
                    RideHighpass, _kit.RideGain, RidePan);
                _toneEnvelope = RideBellLevel;
                _toneCoefficient = SignalMath.DecayCoefficient(RideBellDecaySeconds);
                break;
            case DrumPiece.Crash:
                SetMetal(_kit.HatTune * CrashTune, CrashMetal, CrashNoise, _kit.CrashDecay, CrashBandFrequency,
                    CrashHighpass, _kit.CrashGain, _noise.NextBipolar() * CrashPanRange);
                _attackSamples = CrashAttackSeconds * SignalMath.SampleRate;
                break;
            case DrumPiece.Tambourine:
                SetMetal(_kit.HatTune * TambourineTune, TambourineMetal, TambourineNoise, TambourineDecaySeconds,
                    TambourineBandFrequency, TambourineHighpass, _kit.PercussionGain * TambourineGain, TambourinePan);
                break;
            default: // shaker
                SetMetal(1f, 0f, 1f, ShakerDecaySeconds, ShakerBandFrequency, ShakerHighpass,
                    _kit.PercussionGain * ShakerGain, ShakerPan);
                _attackSamples = ShakerAttackSeconds * SignalMath.SampleRate;
                break;
        }
    }

    private void SetMetal(float tune, float metal, float noise, float decay, float bandFrequency, float highpass,
        float gain, float pan)
    {
        _metalTune = tune;
        _metalMix = metal;
        _noiseMix = noise;
        _amplitudeCoefficient = SignalMath.DecayCoefficient(decay);
        _firstFilter.Set(bandFrequency, MetalBandResonance);
        _secondFilter.Set(highpass, GentleResonance);
        _pieceGain = gain;
        _pan = pan;
    }

    private float RenderMetalOrNoise(float[] left, float[] right, int count)
    {
        var gain = _pieceGain * (MetalMinimumVelocityGain + (1f - MetalMinimumVelocityGain) * _velocity);
        for (var index = 0; index < count; index++)
        {
            var raw = NextMetal() + _noise.NextBipolar() * _noiseMix;
            var shaped = _secondFilter.Highpass(_firstFilter.Bandpass(raw) * MetalBandBoost + raw * MetalDryLevel);
            if (_toneEnvelope > Silence && _piece == DrumPiece.Ride)
            {
                // The ride's bell: a clear ping on top of the wash.
                shaped += SignalMath.Sine(_phase) * _toneEnvelope * RideBellMix;
                _phase += RideBellFrequency * _metalTune * SignalMath.SamplePeriod;
                _toneEnvelope *= _toneCoefficient;
            }

            float envelope;
            var elapsed = _ageSamples + index;
            if (elapsed < _attackSamples && !_isKilled)
                envelope = _amplitudeEnvelope * (elapsed / _attackSamples);
            else
            {
                envelope = _amplitudeEnvelope;
                _amplitudeEnvelope *= _amplitudeCoefficient;
            }

            Write(left, right, index, shaped * envelope * gain);
        }

        return _amplitudeEnvelope;
    }

    private float NextMetal()
    {
        if (_metalMix <= 0f) return 0f;
        var metal = 0f;
        for (var partial = 0; partial < MetalFrequencies.Length; partial++)
        {
            _metalPhases[partial] += MetalFrequencies[partial] * _metalTune * SignalMath.SamplePeriod;
            if (_metalPhases[partial] >= 1f) _metalPhases[partial] -= 1f;
            metal += _metalPhases[partial] < 0.5f ? 1f : -1f;
        }

        return metal * _metalMix / MetalFrequencies.Length;
    }
}
