// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Music.Helpers.Generation.Synthesis;

/// <summary>
///     Risers, reverse cymbals and wind: shapes driven by the note's own length rather than a fixed decay.
/// </summary>
public sealed partial class DrumVoice
{
    private const float SweepPanRange = 0.2f;
    private const float WindGain = 0.22f;
    private const float SweepGain = 0.3f;
    private const float SweepMinimumVelocityGain = 0.4f;
    private const float ReverseCymbalCutSeconds = 0.03f; // cut dead on the downbeat it leads into
    private const float WindFadeSeconds = 3f;
    private const float RiserFadeSeconds = 0.3f;
    private const float RiserBaseCutoff = 250f;
    private const float RiserOctaves = 5.5f;
    private const float ReverseCymbalCutoff = 6000f;
    private const float WindSwellSeconds = 2.5f;
    private const float WindWanderRate = 0.05f;
    private const float WindBaseCutoff = 380f;
    private const float WindCutoffRange = 950f;
    private const float ReverseResonance = 0.1f;
    private const float SweepResonance = 0.55f;
    private const float SweepBandBoost = 2f;
    private const int SweepControlMask = 15; // retune the filter every 16 samples

    private float RenderSweep(float[] left, float[] right, int count)
    {
        if (_ageSamples == 0)
        {
            _phase = _noise.NextUnipolar();
            _pan = _piece == DrumPiece.Wind ? 0f : _noise.NextBipolar() * SweepPanRange;
        }

        var velocityGain = SweepMinimumVelocityGain + (1f - SweepMinimumVelocityGain) * _velocity;
        var gain = (_piece == DrumPiece.Wind ? WindGain : SweepGain) * velocityGain;
        var fadeCoefficient = SignalMath.DecayCoefficient(_piece switch
        {
            DrumPiece.ReverseCymbal => ReverseCymbalCutSeconds,
            DrumPiece.Wind => WindFadeSeconds,
            _ => RiserFadeSeconds
        });
        var isReverse = _piece == DrumPiece.ReverseCymbal;
        for (var index = 0; index < count; index++)
        {
            var elapsed = _ageSamples + index;
            var envelope = SweepShape(elapsed, out var cutoff);
            if (elapsed >= _gate || _isKilled)
            {
                _noiseEnvelope *= fadeCoefficient;
                envelope *= _noiseEnvelope;
            }

            if ((index & SweepControlMask) == 0)
                _firstFilter.Set(cutoff, isReverse ? ReverseResonance : SweepResonance);
            var noise = _noise.NextBipolar();
            var filtered = isReverse ? _firstFilter.Highpass(noise) : _firstFilter.Bandpass(noise) * SweepBandBoost;
            Write(left, right, index, filtered * envelope * gain);
        }

        return _ageSamples + count < _gate ? 1f : _noiseEnvelope;
    }

    private float SweepShape(int elapsed, out float cutoff)
    {
        var progress = Math.Min(1f, elapsed / (float)_gate);
        switch (_piece)
        {
            case DrumPiece.Riser:
                cutoff = RiserBaseCutoff * MathF.Pow(2f, RiserOctaves * progress);
                return progress * progress;
            case DrumPiece.ReverseCymbal:
                cutoff = ReverseCymbalCutoff;
                return progress * progress * progress;
            default: // wind: slow swells, the cutoff wandering on a slow oscillator
                _phase += WindWanderRate * SignalMath.SamplePeriod;
                cutoff = WindBaseCutoff + WindCutoffRange * (0.5f + 0.5f * SignalMath.Sine(_phase));
                return Math.Min(1f, elapsed / (WindSwellSeconds * SignalMath.SampleRate));
        }
    }
}
