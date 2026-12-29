// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Music.Helpers.Generation.Synthesis;

namespace FediaMorge.Music.Helpers.Generation.Mixing;

/// <summary>
///     Tempo-synced stereo ping-pong echo: each repeat lands on the opposite side, darkening as it decays (a low-pass
///     in the feedback path, like tape or a dub space-echo), so the repeats sit behind the dry sound instead of
///     cluttering it.
/// </summary>
public sealed class PingPongDelay
{
    private const float MaximumDelaySeconds = 2.5f;
    private const float MaximumFeedback = 0.85f;
    private readonly int _delaySamples;
    private readonly float _feedback;

    private readonly float[] _left;
    private readonly float[] _right;
    private int _index;
    private StateVariableFilter _leftTone;
    private StateVariableFilter _rightTone;

    /// <summary>Creates a delay with the given time, feedback and feedback low-pass.</summary>
    public PingPongDelay(float delaySeconds, float feedback, float toneFrequency)
    {
        _delaySamples = Math.Clamp((int)(delaySeconds * SignalMath.SampleRate), 1,
            (int)(MaximumDelaySeconds * SignalMath.SampleRate));
        _left = new float[_delaySamples];
        _right = new float[_delaySamples];
        _feedback = Math.Clamp(feedback, 0f, MaximumFeedback);
        _leftTone.Set(toneFrequency, 0f);
        _rightTone.Set(toneFrequency, 0f);
    }

    /// <summary>Processes a mono send into the stereo wet buffers (overwriting them).</summary>
    public void Process(float[] input, float[] leftOutput, float[] rightOutput, int count)
    {
        for (var index = 0; index < count; index++)
        {
            var delayedLeft = _left[_index];
            var delayedRight = _right[_index];
            _left[_index] = input[index] + _rightTone.Lowpass(delayedRight) * _feedback;
            _right[_index] = _leftTone.Lowpass(delayedLeft) * _feedback;
            if (++_index >= _delaySamples) _index = 0;
            leftOutput[index] = delayedLeft;
            rightOutput[index] = delayedRight;
        }
    }
}
