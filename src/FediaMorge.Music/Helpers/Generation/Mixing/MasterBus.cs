// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Music.Helpers.Generation.Synthesis;

namespace FediaMorge.Music.Helpers.Generation.Mixing;

/// <summary>
///     Final stage: rumble and DC cut, optional lo-fi colouring (dull top end, vinyl crackle and hiss), a stereo-linked
///     glue compressor that evens out the level between quiet intros and full drops, a soft clipper so peaks round off
///     instead of distorting, and an optional bitcrusher for chiptune grit.
/// </summary>
public sealed class MasterBus
{
    private const float AttackSeconds = 0.008f;
    private const float ReleaseSeconds = 0.25f;
    private const float DefaultThresholdDecibels = -16f;
    private const float DefaultRatio = 2.5f;
    private const float HalfMakeup = 0.5f;
    private const float RumbleCutoff = 30f;
    private const float LoFiResonance = 0.1f;
    private const float CrackleBand = 2500f;
    private const float CrackleResonance = 0.3f;
    private const uint NoiseSeed = 0xC0FFEEu;
    private const float PopChance = 0.00035f;
    private const float PopLevel = 0.5f;
    private const float PopRing = 0.6f;
    private const float PopDecay = 0.6f;
    private const float HissLevel = 0.0035f;
    private const float RightPopLevel = 0.8f;
    private const float EnvelopeFloor = 1e-6f;
    private const float OutputCeiling = 0.97f;
    private const int CrushHoldSamples = 2; // halves the effective sample rate: the console's grainy top end
    private readonly float _attack = SignalMath.SmoothingCoefficient(AttackSeconds);
    private readonly float _crushStep;

    private readonly bool _isLoFi;
    private readonly float _makeupDecibels;
    private readonly float _ratio;
    private readonly float _release = SignalMath.SmoothingCoefficient(ReleaseSeconds);
    private readonly float _thresholdDecibels;
    private readonly float _trim;
    private float _crackle;
    private StateVariableFilter _crackleTone;
    private int _crushCounter;
    private float _envelope;
    private float _heldLeft;
    private float _heldRight;
    private StateVariableFilter _leftLoFi;
    private StateVariableFilter _leftRumble;
    private NoiseSource _noise = new(NoiseSeed);
    private StateVariableFilter _rightLoFi;
    private StateVariableFilter _rightRumble;

    /// <summary>Creates the master chain.</summary>
    public MasterBus(bool isLoFi, float loFiCutoff, float trimDecibels, int crushBits,
        float thresholdDecibels = DefaultThresholdDecibels, float ratio = DefaultRatio)
    {
        _isLoFi = isLoFi;
        _trim = SignalMath.DecibelsToGain(trimDecibels);
        _thresholdDecibels = thresholdDecibels;
        _ratio = ratio;
        _makeupDecibels = -thresholdDecibels * (1f - 1f / ratio) * HalfMakeup;
        _crushStep = crushBits > 0 ? 2f / (1 << crushBits) : 0f; // the full −1…1 range split into 2^bits levels
        _leftRumble.Set(RumbleCutoff, 0f);
        _rightRumble.Set(RumbleCutoff, 0f);
        _leftLoFi.Set(loFiCutoff, LoFiResonance);
        _rightLoFi.Set(loFiCutoff, LoFiResonance);
        _crackleTone.Set(CrackleBand, CrackleResonance);
    }

    /// <summary>Processes the mixed block in place.</summary>
    public void Process(float[] left, float[] right, int count)
    {
        for (var index = 0; index < count; index++)
        {
            var leftSample = _leftRumble.Highpass(left[index]);
            var rightSample = _rightRumble.Highpass(right[index]);
            if (_isLoFi) ApplyLoFi(ref leftSample, ref rightSample);

            var gain = CompressorGain(MathF.Max(MathF.Abs(leftSample), MathF.Abs(rightSample)));
            leftSample = SignalMath.SoftClip(leftSample * gain) * OutputCeiling;
            rightSample = SignalMath.SoftClip(rightSample * gain) * OutputCeiling;
            if (_crushStep > 0f) Crush(ref leftSample, ref rightSample);
            left[index] = leftSample;
            right[index] = rightSample;
        }
    }

    /// <summary>Vinyl: rare dust pops ringing through a little band-pass, over a faint bed of surface hiss.</summary>
    private void ApplyLoFi(ref float leftSample, ref float rightSample)
    {
        leftSample = _leftLoFi.Lowpass(leftSample);
        rightSample = _rightLoFi.Lowpass(rightSample);
        if (_noise.NextUnipolar() < PopChance) _crackle = _noise.NextBipolar() * PopLevel;
        var pop = _crackleTone.Bandpass(_crackle) * PopRing;
        _crackle *= PopDecay;
        var hiss = _noise.NextBipolar() * HissLevel;
        leftSample += pop + hiss;
        rightSample += pop * RightPopLevel + hiss;
    }

    private float CompressorGain(float peak)
    {
        var coefficient = peak > _envelope ? _attack : _release;
        _envelope = peak + (_envelope - peak) * coefficient;
        var over = SignalMath.GainToDecibels(_envelope + EnvelopeFloor) - _thresholdDecibels;
        var gainDecibels = (over > 0f ? -over * (1f - 1f / _ratio) : 0f) + _makeupDecibels;
        return SignalMath.DecibelsToGain(gainDecibels) * _trim;
    }

    private void Crush(ref float leftSample, ref float rightSample)
    {
        if (_crushCounter++ % CrushHoldSamples == 0)
        {
            _heldLeft = MathF.Round(leftSample / _crushStep) * _crushStep;
            _heldRight = MathF.Round(rightSample / _crushStep) * _crushStep;
        }

        leftSample = _heldLeft;
        rightSample = _heldRight;
    }
}
