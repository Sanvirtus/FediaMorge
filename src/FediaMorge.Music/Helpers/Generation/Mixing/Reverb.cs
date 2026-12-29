// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Music.Helpers.Generation.Synthesis;

namespace FediaMorge.Music.Helpers.Generation.Mixing;

/// <summary>
///     Stereo Freeverb (the classic Schroeder-Moorer design: 8 damped feedback combs into 4 allpasses per channel, the
///     right channel's delays offset for decorrelation) with a pre-delay and a band-limited input, so the tail stays
///     airy rather than boomy or fizzy. This is what puts the instruments in a room instead of in a box.
/// </summary>
public sealed class Reverb
{
    private const int StereoSpread = 23;
    private const float InputGain = 0.015f;
    private const float MinimumFeedback = 0.7f;
    private const float FeedbackRange = 0.28f;
    private const float DampingScale = 0.4f;
    private const float InputLowpass = 7000f;
    private const float InputHighpass = 180f;
    private const float DefaultPreDelaySeconds = 0.02f;
    private static readonly int[] CombTuning = [1116, 1188, 1277, 1356, 1422, 1491, 1557, 1617];
    private static readonly int[] AllpassTuning = [556, 441, 341, 225];
    private readonly ReverbAllpass[] _leftAllpasses = new ReverbAllpass[AllpassTuning.Length];

    private readonly ReverbComb[] _leftCombs = new ReverbComb[CombTuning.Length];
    private readonly float[] _preDelay;
    private readonly ReverbAllpass[] _rightAllpasses = new ReverbAllpass[AllpassTuning.Length];
    private readonly ReverbComb[] _rightCombs = new ReverbComb[CombTuning.Length];
    private StateVariableFilter _inputHighpass;
    private StateVariableFilter _inputLowpass;
    private int _preDelayIndex;

    /// <summary>Creates a reverb with the given room size and damping (both 0–1).</summary>
    public Reverb(float roomSize, float damping, float preDelaySeconds = DefaultPreDelaySeconds)
    {
        var feedback = MinimumFeedback + FeedbackRange * roomSize;
        var damp = damping * DampingScale;
        for (var comb = 0; comb < CombTuning.Length; comb++)
        {
            _leftCombs[comb] = new ReverbComb(CombTuning[comb], feedback, damp);
            _rightCombs[comb] = new ReverbComb(CombTuning[comb] + StereoSpread, feedback, damp);
        }

        for (var allpass = 0; allpass < AllpassTuning.Length; allpass++)
        {
            _leftAllpasses[allpass] = new ReverbAllpass(AllpassTuning[allpass]);
            _rightAllpasses[allpass] = new ReverbAllpass(AllpassTuning[allpass] + StereoSpread);
        }

        _preDelay = new float[Math.Max(1, (int)(preDelaySeconds * SignalMath.SampleRate))];
        _inputLowpass.Set(InputLowpass, 0f);
        _inputHighpass.Set(InputHighpass, 0f);
    }

    /// <summary>Processes a mono send into the stereo wet buffers (overwriting them).</summary>
    public void Process(float[] input, float[] leftOutput, float[] rightOutput, int count)
    {
        for (var index = 0; index < count; index++)
        {
            var delayed = _preDelay[_preDelayIndex];
            _preDelay[_preDelayIndex] = input[index];
            if (++_preDelayIndex >= _preDelay.Length) _preDelayIndex = 0;

            var send = _inputHighpass.Highpass(_inputLowpass.Lowpass(delayed)) * InputGain;
            var left = 0f;
            var right = 0f;
            for (var comb = 0; comb < _leftCombs.Length; comb++)
            {
                left += _leftCombs[comb].Process(send);
                right += _rightCombs[comb].Process(send);
            }

            for (var allpass = 0; allpass < _leftAllpasses.Length; allpass++)
            {
                left = _leftAllpasses[allpass].Process(left);
                right = _rightAllpasses[allpass].Process(right);
            }

            leftOutput[index] = left;
            rightOutput[index] = right;
        }
    }
}
