// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Music.Helpers.Generation.Synthesis;

/// <summary>
///     Hand drums (congas, bongos, darbuka) and wooden or metal blocks (cowbell, clave): the latin, afro and
///     middle-eastern percussion layer.
/// </summary>
public sealed partial class DrumVoice
{
    private const float HighCongaFrequency = 330f;
    private const float LowCongaFrequency = 220f;
    private const float BongoFrequency = 470f;
    private const float DarbukaFrequency = 260f;
    private const float CongaPan = 0.25f;
    private const float BongoPan = 0.4f;
    private const float DarbukaPan = -0.15f;
    private const float CongaDecaySeconds = 0.28f;
    private const float BongoDecaySeconds = 0.13f;
    private const float DarbukaDecaySeconds = 0.32f;
    private const float HandPitchSeconds = 0.012f;
    private const float HandSweep = 0.35f;
    private const float SlapDecaySeconds = 0.012f;
    private const float SlapBandFrequency = 2200f;
    private const float DarbukaSlapBandFrequency = 4200f; // the "tek": a bright, ringing rim slap
    private const float SlapResonance = 0.3f;
    private const float SlapLevel = 0.9f;
    private const float HandOvertoneRatio = 1.59f; // first membrane overtone
    private const float HandOvertoneLevel = 0.3f;
    private const float HandGain = 1.5f;
    private const float CowbellLow = 587f;
    private const float CowbellHigh = 845f; // the two detuned squares of the 808 cowbell
    private const float CowbellDecaySeconds = 0.22f;
    private const float CowbellBandFrequency = 2400f;
    private const float CowbellResonance = 0.5f;
    private const float CowbellLevel = 0.55f;
    private const float CowbellPan = -0.2f;
    private const float ClaveFrequency = 2500f;
    private const float ClaveDecaySeconds = 0.05f;
    private const float ClavePan = 0.3f;
    private const float BlockGain = 1.1f;

    private void StartHandDrum()
    {
        float decay;
        (_frequency, _pan, decay) = _piece switch
        {
            DrumPiece.Conga => (HighCongaFrequency, CongaPan, CongaDecaySeconds),
            DrumPiece.LowConga => (LowCongaFrequency, -CongaPan, CongaDecaySeconds),
            DrumPiece.Bongo => (BongoFrequency, BongoPan, BongoDecaySeconds),
            _ => (DarbukaFrequency, DarbukaPan, DarbukaDecaySeconds)
        };
        _frequency *= _kit.HandDrumTune;
        _pitchCoefficient = SignalMath.SmoothingCoefficient(HandPitchSeconds);
        _amplitudeCoefficient = SignalMath.DecayCoefficient(decay);
        _noiseCoefficient = SignalMath.DecayCoefficient(SlapDecaySeconds);
        var slapBand = _piece == DrumPiece.Darbuka ? DarbukaSlapBandFrequency : SlapBandFrequency;
        _firstFilter.Set(slapBand, SlapResonance);
    }

    private void StartBlock()
    {
        var isCowbell = _piece == DrumPiece.Cowbell;
        _amplitudeCoefficient = SignalMath.DecayCoefficient(isCowbell ? CowbellDecaySeconds : ClaveDecaySeconds);
        _firstFilter.Set(CowbellBandFrequency, CowbellResonance);
        _pan = isCowbell ? CowbellPan : ClavePan;
    }

    private float RenderHandDrum(float[] left, float[] right, int count)
    {
        var velocityGain = StandardMinimumVelocityGain + (1f - StandardMinimumVelocityGain) * _velocity;
        var gain = _kit.PercussionGain * HandGain * velocityGain;
        for (var index = 0; index < count; index++)
        {
            var frequency = _frequency * (1f + HandSweep * _pitchEnvelope);
            _pitchEnvelope *= _pitchCoefficient;
            _phase += frequency * SignalMath.SamplePeriod;
            _secondPhase += frequency * HandOvertoneRatio * SignalMath.SamplePeriod;
            var membrane = SignalMath.Sine(_phase) + HandOvertoneLevel * SignalMath.Sine(_secondPhase);
            var body = membrane * _amplitudeEnvelope;
            _amplitudeEnvelope *= _amplitudeCoefficient;
            var slap = _firstFilter.Bandpass(_noise.NextBipolar()) * _noiseEnvelope * SlapLevel;
            _noiseEnvelope *= _noiseCoefficient;
            Write(left, right, index, SignalMath.SoftClip(body + slap) * gain);
        }

        return _amplitudeEnvelope;
    }

    private float RenderBlock(float[] left, float[] right, int count)
    {
        var velocityGain = StandardMinimumVelocityGain + (1f - StandardMinimumVelocityGain) * _velocity;
        var gain = _kit.PercussionGain * BlockGain * velocityGain;
        var isCowbell = _piece == DrumPiece.Cowbell;
        for (var index = 0; index < count; index++)
        {
            float tone;
            if (isCowbell)
            {
                _phase = AdvanceDrumPhase(_phase, CowbellLow);
                _secondPhase = AdvanceDrumPhase(_secondPhase, CowbellHigh);
                var squares = (_phase < 0.5f ? 1f : -1f) + (_secondPhase < 0.5f ? 1f : -1f);
                tone = _firstFilter.Bandpass(squares) * CowbellLevel;
            }
            else
            {
                _phase = AdvanceDrumPhase(_phase, ClaveFrequency);
                tone = SignalMath.Sine(_phase);
            }

            Write(left, right, index, tone * _amplitudeEnvelope * gain);
            _amplitudeEnvelope *= _amplitudeCoefficient;
        }

        return _amplitudeEnvelope;
    }

    private static float AdvanceDrumPhase(float phase, float frequency)
    {
        phase += frequency * SignalMath.SamplePeriod;
        return phase >= 1f ? phase - 1f : phase;
    }
}
