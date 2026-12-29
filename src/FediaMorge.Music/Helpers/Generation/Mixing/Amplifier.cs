// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Music.Helpers.Generation.Synthesis;
using FediaMorge.Music.Models.Generation;

namespace FediaMorge.Music.Helpers.Generation.Mixing;

/// <summary>
///     A guitar amplifier for a whole track: bass cut, two saturating stages with a filter between them, and a speaker
///     cabinet. Double tracking feeds the other side a slightly late, slowly drifting copy through its own cabinet,
///     which the ear hears as a second player.
/// </summary>
public sealed class Amplifier
{
    private const float Bias = 0.18f; // pushes one half of the wave harder: the even harmonics of a tube
    private const float SecondStageGain = 2.2f;
    private const float InterstageCutoff = 6500f;
    private const float InterstageHighpass = 70f;
    private const float CabinetBottom = 85f;
    private const float CabinetResonance = 0.3f;
    private const float PresenceFrequency = 2500f;
    private const float PresenceResonance = 0.4f;
    private const float RightCabinetRatio = 0.88f;
    private const float DoubleDelaySeconds = 0.017f;
    private const float DoubleDriftSeconds = 0.0009f;
    private const float DoubleDriftRate = 0.23f;
    private const int DoubleBufferSize = 2048; // a power of two: indices wrap with a bit mask
    private const int DoubleBufferMask = DoubleBufferSize - 1;
    private readonly float[] _double = new float[DoubleBufferSize];
    private readonly AmplifierPatch _patch;
    private StateVariableFilter _bottom;
    private float _drift;
    private StateVariableFilter _input;
    private StateVariableFilter _interstage;
    private StateVariableFilter _interstageBottom;
    private StateVariableFilter _leftCabinet;
    private StateVariableFilter _leftSpeaker;
    private StateVariableFilter _presence;
    private StateVariableFilter _rightCabinet;
    private StateVariableFilter _rightSpeaker;
    private int _writeIndex;

    /// <summary>Sets the knobs.</summary>
    public Amplifier(AmplifierPatch patch)
    {
        _patch = patch;
        _input.Set(patch.Tightness, 0f);
        _interstage.Set(InterstageCutoff, 0f);
        _interstageBottom.Set(InterstageHighpass, 0f);
        _bottom.Set(CabinetBottom, 0f);
        _presence.Set(PresenceFrequency, PresenceResonance);
        _leftCabinet.Set(patch.CabinetCutoff, CabinetResonance);
        _leftSpeaker.Set(patch.CabinetCutoff, 0f);
        _rightCabinet.Set(patch.CabinetCutoff * RightCabinetRatio, CabinetResonance);
        _rightSpeaker.Set(patch.CabinetCutoff * RightCabinetRatio, 0f);
    }

    /// <summary>Replaces the clean strings in the buffers with the amplified sound.</summary>
    public void Process(float[] left, float[] right, int count)
    {
        for (var index = 0; index < count; index++)
        {
            var sample = Distort((left[index] + right[index]) * 0.5f);
            _double[_writeIndex] = sample;
            var other = _patch.DoubleTracked ? ReadDouble() : sample;
            _writeIndex = (_writeIndex + 1) & DoubleBufferMask;
            left[index] = _leftSpeaker.Lowpass(_leftCabinet.Lowpass(sample)) * _patch.Level;
            right[index] = _rightSpeaker.Lowpass(_rightCabinet.Lowpass(other)) * _patch.Level;
        }
    }

    private float Distort(float sample)
    {
        var first = SignalMath.SoftClip(_input.Highpass(sample) * _patch.Drive + Bias);
        var driven = _interstage.Lowpass(_interstageBottom.Highpass(first)) * SecondStageGain;
        var second = _bottom.Highpass(SignalMath.SoftClip(driven));
        return second + _presence.Bandpass(second) * _patch.Presence;
    }

    private float ReadDouble()
    {
        _drift += DoubleDriftRate * SignalMath.SamplePeriod;
        if (_drift >= 1f) _drift -= 1f;
        var seconds = DoubleDelaySeconds + DoubleDriftSeconds * SignalMath.Sine(_drift);
        var position = _writeIndex - seconds * SignalMath.SampleRate + DoubleBufferSize;
        var index = (int)position;
        var current = _double[index & DoubleBufferMask];
        var next = _double[(index + 1) & DoubleBufferMask];
        return current + (next - current) * (position - index);
    }
}
