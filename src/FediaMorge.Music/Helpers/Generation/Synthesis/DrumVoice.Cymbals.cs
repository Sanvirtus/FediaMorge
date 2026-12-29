// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Music.Helpers.Generation.Synthesis;

/// <summary>
///     Recipes of the acoustic cymbals: a ringing plate, a stick and a wash of noise that darkens as it fades.
/// </summary>
public sealed partial class DrumVoice
{
    private const uint HatSeed = 101u;
    private const uint RideSeed = 202u;
    private const uint CrashSeed = 303u;
    private const float HatLowestMode = 2600f;
    private const float RideLowestMode = 420f;
    private const float CrashLowestMode = 380f;
    private const float HighestMode = 12500f;
    private const float HatWashFrequency = 7200f;
    private const float RideWashFrequency = 5200f;
    private const float CrashWashFrequency = 3600f;
    private const float HatWashLevel = 1f;
    private const float RideWashLevel = 0.4f;
    private const float CrashWashLevel = 1.1f;
    private const float PlateLevel = 1f;
    private const float RidePlateLevel = 1.3f;
    private const float CymbalHighpass = 450f;
    private const float StickPingSeconds = 0.012f;
    private const float StickPingLevel = 0.6f;
    private const float WashShare = 0.6f; // the wash is gone before the plate stops ringing
    private readonly CymbalPlate _plate = new();
    private float _plateLevel;
    private float _washLevel;

    private bool IsAcousticCymbal => _kit.Acoustic && _piece switch
    {
        DrumPiece.ClosedHat or DrumPiece.OpenHat or DrumPiece.Ride or DrumPiece.Crash => true,
        _ => false
    };

    private void StrikeCymbal()
    {
        switch (_piece)
        {
            case DrumPiece.Ride:
                SetCymbal(RideSeed, RideLowestMode, _kit.RideDecay, RideWashFrequency, RideWashLevel, _kit.RideGain);
                _plateLevel = RidePlateLevel;
                _pan = RidePan;
                break;
            case DrumPiece.Crash:
                SetCymbal(CrashSeed, CrashLowestMode, _kit.CrashDecay, CrashWashFrequency, CrashWashLevel,
                    _kit.CrashGain);
                break;
            default:
                var decay = _piece == DrumPiece.OpenHat ? _kit.OpenHatDecay : _kit.ClosedHatDecay;
                SetCymbal(HatSeed, HatLowestMode, decay, HatWashFrequency, HatWashLevel, _kit.HatGain);
                _pan = HatPan;
                break;
        }
    }

    private void SetCymbal(uint seed, float lowest, float seconds, float washFrequency, float washLevel, float gain)
    {
        _plate.Strike(lowest * _kit.HatTune, HighestMode, seconds, seed);
        _plateLevel = PlateLevel;
        _washLevel = washLevel;
        _pieceGain = gain;
        _amplitudeCoefficient = SignalMath.DecayCoefficient(seconds);
        _noiseCoefficient = SignalMath.DecayCoefficient(seconds * WashShare);
        _toneCoefficient = SignalMath.DecayCoefficient(StickPingSeconds);
        _firstFilter.Set(washFrequency, GentleResonance);
        _secondFilter.Set(CymbalHighpass, GentleResonance);
    }

    private float RenderCymbal(float[] left, float[] right, int count)
    {
        var gain = _pieceGain * (MetalMinimumVelocityGain + (1f - MetalMinimumVelocityGain) * _velocity);
        for (var index = 0; index < count; index++)
        {
            var noise = _noise.NextBipolar();
            var wash = _firstFilter.Highpass(noise) * _noiseEnvelope * _washLevel;
            _noiseEnvelope *= _noiseCoefficient;
            var stick = noise * _toneEnvelope * StickPingLevel;
            _toneEnvelope *= _toneCoefficient;
            var plate = _secondFilter.Highpass(_plate.Next()) * KilledLevel() * _plateLevel;
            Write(left, right, index, (plate + wash + stick) * gain);
        }

        return _amplitudeEnvelope;
    }
}
