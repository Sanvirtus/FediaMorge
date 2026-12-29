// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Music.Helpers.Generation.Synthesis;

/// <summary>Recipes of the acoustic kits: struck skins with a beater, a stick and rattling wires.</summary>
public sealed partial class DrumVoice
{
    private const float AcousticKickOvertones = 0.32f;
    private const float AcousticKickStretch = 0.45f;
    private const float BeaterSeconds = 0.022f;
    private const float BeaterFrequency = 1900f;
    private const float BeaterResonance = 0.25f;
    private const float BeaterLevel = 5f;
    private const float AcousticSnareOvertones = 0.72f;
    private const float AcousticSnareStretch = 0.12f;
    private const float WireHighpass = 1300f;
    private const float WireBand = 4600f;
    private const float WireBandLevel = 0.9f;
    private const float WireBodyLevel = 0.55f;
    private const float WireSofteningVelocity = 0.35f; // ghost notes are mostly wires, barely any stick
    private const float StickSeconds = 0.006f;
    private const float StickLevel = 0.9f;
    private const float AcousticTomOvertones = 0.4f;
    private const float AcousticTomStretch = 0.22f;
    private readonly DrumMembrane _membrane = new();

    private bool IsAcousticPiece => _kit.Acoustic && _piece switch
    {
        DrumPiece.Snare => !_kit.Brushes,
        DrumPiece.Kick or DrumPiece.TomLow or DrumPiece.TomMid or DrumPiece.TomHigh => true,
        _ => false
    };

    private void StrikeAcoustic()
    {
        switch (_piece)
        {
            case DrumPiece.Kick:
                _membrane.Strike(_kit.KickEndFrequency, _kit.KickDecay, AcousticKickOvertones, AcousticKickStretch);
                _amplitudeCoefficient = SignalMath.DecayCoefficient(_kit.KickDecay);
                _noiseCoefficient = SignalMath.DecayCoefficient(BeaterSeconds);
                _firstFilter.Set(BeaterFrequency, BeaterResonance);
                break;
            case DrumPiece.Snare:
                _membrane.Strike(_kit.SnareToneFrequency, _kit.SnareToneDecay, AcousticSnareOvertones,
                    AcousticSnareStretch * _velocity);
                _amplitudeCoefficient = SignalMath.DecayCoefficient(_kit.SnareNoiseDecay);
                _noiseCoefficient = _amplitudeCoefficient;
                _toneCoefficient = SignalMath.DecayCoefficient(StickSeconds);
                _firstFilter.Set(WireHighpass, GentleResonance);
                _secondFilter.Set(WireBand, GentleResonance);
                break;
            default:
                _membrane.Strike(_frequency, _kit.TomDecay, AcousticTomOvertones, AcousticTomStretch);
                break;
        }
    }

    private float RenderAcoustic(float[] left, float[] right, int count)
    {
        return _piece switch
        {
            DrumPiece.Kick => RenderAcousticKick(left, right, count),
            DrumPiece.Snare => RenderAcousticSnare(left, right, count),
            _ => RenderAcousticTom(left, right, count)
        };
    }

    private float RenderAcousticKick(float[] left, float[] right, int count)
    {
        var gain = _kit.KickGain * (KickMinimumVelocityGain + (1f - KickMinimumVelocityGain) * _velocity);
        var drive = 1f + _kit.KickDrive;
        for (var index = 0; index < count; index++)
        {
            var beater = _firstFilter.Bandpass(_noise.NextBipolar()) * _noiseEnvelope * _kit.KickClick * BeaterLevel;
            _noiseEnvelope *= _noiseCoefficient;
            var body = _membrane.Next() * KilledLevel();
            Write(left, right, index, SignalMath.SoftClip((body + beater) * drive) * gain);
        }

        return _amplitudeEnvelope;
    }

    private float RenderAcousticSnare(float[] left, float[] right, int count)
    {
        var gain = _kit.SnareGain * (SnareMinimumVelocityGain + (1f - SnareMinimumVelocityGain) * _velocity);
        var headLevel = (1f - _kit.SnareNoiseMix) * (WireSofteningVelocity + (1f - WireSofteningVelocity) * _velocity);
        for (var index = 0; index < count; index++)
        {
            var noise = _noise.NextBipolar();
            var body = _firstFilter.Highpass(noise);
            var wires = (body * WireBodyLevel + _secondFilter.Bandpass(noise) * WireBandLevel) * _noiseEnvelope;
            _noiseEnvelope *= _noiseCoefficient;
            var stick = noise * _toneEnvelope * _velocity * StickLevel;
            _toneEnvelope *= _toneCoefficient;
            var head = _membrane.Next() * KilledLevel() * headLevel;
            Write(left, right, index, (head + (wires + stick) * _kit.SnareNoiseMix) * gain);
        }

        return MathF.Max(_amplitudeEnvelope, _noiseEnvelope);
    }

    private float RenderAcousticTom(float[] left, float[] right, int count)
    {
        var velocityGain = StandardMinimumVelocityGain + (1f - StandardMinimumVelocityGain) * _velocity;
        var gain = _kit.PercussionGain * TomGain * velocityGain;
        for (var index = 0; index < count; index++)
        {
            var skin = _firstFilter.Lowpass(_noise.NextBipolar()) * _noiseEnvelope * TomSkinLevel;
            _noiseEnvelope *= _noiseCoefficient;
            var body = _membrane.Next() * KilledLevel();
            Write(left, right, index, SignalMath.SoftClip((body + skin) * TomDrive) * gain);
        }

        return _amplitudeEnvelope;
    }

    /// <summary>1 while the drum rings by itself; falls to silence once the voice is cut off.</summary>
    private float KilledLevel()
    {
        _amplitudeEnvelope *= _amplitudeCoefficient;
        return _isKilled ? _amplitudeEnvelope : 1f;
    }
}
