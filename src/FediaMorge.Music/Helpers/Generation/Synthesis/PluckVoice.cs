// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Music.Models.Generation;

namespace FediaMorge.Music.Helpers.Generation.Synthesis;

/// <summary>
///     Karplus-Strong plucked string: a burst of filtered noise circulating through a delay line one period long,
///     gently low-passed on every pass. The physics fall out for free (high harmonics die first, low notes ring
///     longer), which is why it reads as a real guitar, bass or harp string where an oscillator with an envelope
///     never does. With <see cref="PluckPatch.Drive" /> the string goes through an amplifier and a speaker cabinet:
///     rock and metal guitar.
/// </summary>
public sealed class PluckVoice : SynthesizerVoice
{
    private const int BufferSize = 2048; // a power of two: indices wrap with a bit mask
    private const int BufferMask = BufferSize - 1;
    private const int BufferGuard = 4;
    private const float MinimumFrequency = 30f;
    private const float LoopFilterDelay = 0.5f; // the two-tap averaging loop filter adds half a sample of delay
    private const float SixtyDecibelsInLog10 = -3f; // 10^-3 = −60 dB
    private const float DecayReferencePitch = 48f;
    private const float DecayPitchRange = 60f;
    private const float LowNoteDecayBoost = 1.4f;
    private const float MinimumDecayScale = 0.5f;
    private const float MaximumDecayScale = 1.8f;
    private const float MinimumBlend = 0.5f;
    private const float BlendRange = 0.49f;
    private const float MinimumVelocityGain = 0.3f;
    private const float PanCentrePitch = 60f;
    private const float PanPitchRange = 40f;
    private const float MaximumPan = 0.35f;
    private const float BodyResonance = 0.35f;
    private const float BodyBoost = 2f;
    private const float MinimumPick = 0.02f;
    private const float MaximumPick = 0.5f;
    private const float MinimumSmoothing = 0.25f;
    private const float SmoothingRange = 0.7f;
    private const float BurstLoudness = 0.42f;
    private const float KillLoopGain = 0.9f;
    private const float EnergyFall = 0.95f;
    private const float SilentEnergy = 2e-4f;
    private const float DriveRange = 12f;
    private const uint SeedMultiplier = 747796405u; // PCG multiplier, spreads neighbouring seeds apart
    private const uint SeedOffset = 3u;
    private const float GlideSpeed = 3f; // the glide covers ~95% of the way within its time
    private const float LegatoEnergy = 0.02f;
    private const float VibratoRate = 5.6f;
    private const float VibratoDelaySeconds = 0.22f;
    private const float VibratoFadeSeconds = 0.3f;
    private readonly float[] _line = new float[BufferSize];

    private readonly PluckPatch _patch;
    private float _age;
    private float _blend;
    private StateVariableFilter _body;
    private StateVariableFilter _cabinet;
    private float _currentPitch;
    private float _energy;
    private float _glide;
    private bool _isReleased;
    private float _loopGain;
    private NoiseSource _noise;
    private float _pan;
    private float _period;
    private float _previous;
    private float _releaseGain;
    private float _velocityGain;
    private int _writeIndex;

    /// <summary>Creates a voice for <paramref name="patch" />.</summary>
    public PluckVoice(PluckPatch patch, int seed)
    {
        _patch = patch;
        _noise = new NoiseSource((uint)seed * SeedMultiplier + SeedOffset);
    }

    /// <inheritdoc />
    protected override void OnStart(in ScheduledNote note)
    {
        var frequency = MathF.Max(MinimumFrequency, SignalMath.PitchToFrequency(note.Pitch));
        _currentPitch = note.Pitch;
        _age = 0f;
        Tune(0f);

        // Higher notes decay a little faster, as on a real instrument.
        var decayScale = LowNoteDecayBoost - (note.Pitch - DecayReferencePitch) / DecayPitchRange;
        var decay = _patch.Decay * Math.Clamp(decayScale, MinimumDecayScale, MaximumDecayScale);
        _loopGain = MathF.Pow(10f, SixtyDecibelsInLog10 / (decay * frequency));
        _releaseGain = MathF.Pow(10f, SixtyDecibelsInLog10 / (_patch.ReleaseDecay * frequency));
        _blend = MinimumBlend + BlendRange * Math.Clamp(_patch.Brightness, 0f, 1f);
        _velocityGain = MinimumVelocityGain + (1f - MinimumVelocityGain) * note.Velocity;
        _isReleased = false;
        _energy = 1f;
        _pan = Math.Clamp((note.Pitch - PanCentrePitch) / PanPitchRange, -MaximumPan, MaximumPan);
        _body.Set(_patch.BodyFrequency, BodyResonance);
        _body.Reset();
        _cabinet.Set(_patch.CabinetCutoff, 0f);
        _cabinet.Reset();
        Excite(note.Velocity);
    }

    /// <summary>A slid note keeps the string ringing and only moves the finger.</summary>
    protected override void OnLegato(in ScheduledNote note)
    {
        if (_isReleased || _energy < LegatoEnergy)
        {
            OnStart(note);
            return;
        }

        _age = 0f;
    }

    /// <inheritdoc />
    protected override void OnRelease()
    {
        _isReleased = true;
    }

    /// <inheritdoc />
    protected override void OnKill()
    {
        _isReleased = true;
        _releaseGain = KillLoopGain;
    }

    /// <inheritdoc />
    protected override void OnRender(float[] left, float[] right, int count)
    {
        Tune(count * SignalMath.SamplePeriod);
        var gain = _isReleased ? _releaseGain : _loopGain;
        var outputGain = _patch.Gain * _velocityGain;
        var leftPan = 1f - _pan;
        var rightPan = 1f + _pan;
        var drive = 1f + _patch.Drive * DriveRange;
        var makeup = 1f / MathF.Sqrt(drive);
        var peak = 0f;

        for (var sampleIndex = 0; sampleIndex < count; sampleIndex++)
        {
            var delayed = ReadDelayed();
            var filtered = gain * (_blend * delayed + (1f - _blend) * _previous);
            _previous = delayed;
            _line[_writeIndex] = filtered;
            _writeIndex = (_writeIndex + 1) & BufferMask;

            var output = delayed + _patch.Body * _body.Bandpass(delayed) * BodyBoost;
            if (_patch.Drive > 0f) output = _cabinet.Lowpass(SignalMath.SoftClip(output * drive)) * makeup;
            output *= outputGain;
            left[sampleIndex] += output * leftPan;
            right[sampleIndex] += output * rightPan;
            peak = MathF.Max(peak, MathF.Abs(delayed));
        }

        _energy = MathF.Max(peak, _energy * EnergyFall);
        if (_energy < SilentEnergy) IsActive = false;
    }

    /// <summary>Moves the string's length toward the current note, with the finger's vibrato.</summary>
    private void Tune(float seconds)
    {
        _age += seconds;
        _glide = _patch.Glide <= 0f ? 0f : MathF.Exp(-seconds * GlideSpeed / _patch.Glide);
        _currentPitch = Pitch + (_currentPitch - Pitch) * _glide;
        var fade = Math.Clamp((_age - VibratoDelaySeconds) / VibratoFadeSeconds, 0f, 1f);
        var vibrato = _patch.VibratoDepth * fade * SignalMath.Sine(_age * VibratoRate);
        var frequency = MathF.Max(MinimumFrequency,
            SignalMath.PitchToFrequency(_currentPitch + vibrato + PitchOffset));
        _period = MathF.Min(BufferSize - BufferGuard, SignalMath.SampleRate / frequency) - LoopFilterDelay;
    }

    private float ReadDelayed()
    {
        var readPosition = _writeIndex - _period;
        if (readPosition < 0f) readPosition += BufferSize;
        var index = (int)readPosition;
        var fraction = readPosition - index;
        var current = _line[index & BufferMask];
        var next = _line[(index + 1) & BufferMask];
        return current + (next - current) * fraction;
    }

    private void Excite(float velocity)
    {
        Array.Clear(_line);
        var length = (int)_period + 1;
        var pick = Math.Max(1, (int)(length * Math.Clamp(_patch.PickPosition, MinimumPick, MaximumPick)));

        // Softer playing = duller attack: a one-pole low-pass on the noise burst.
        var smoothing = MinimumSmoothing + SmoothingRange * _patch.Brightness * (0.5f + 0.5f * velocity);
        var state = 0f;
        for (var index = 0; index < length; index++)
        {
            state += smoothing * (_noise.NextBipolar() - state);
            _line[index] = state;
        }

        ShapeByPick(length, pick);
        _writeIndex = length;
        _previous = 0f;
    }

    /// <summary>
    ///     Subtracts a copy of the burst shifted round the loop, which removes the harmonics that have a node at the
    ///     pluck point. Shifting round the loop, not off its end, leaves no constant offset: that would thump under
    ///     every note. The burst then gets a fixed loudness, so no pluck jumps out by chance.
    /// </summary>
    private void ShapeByPick(int length, int pick)
    {
        Span<float> burst = stackalloc float[BufferSize];
        _line.AsSpan(0, length).CopyTo(burst);
        var power = 0f;
        for (var index = 0; index < length; index++)
        {
            var value = burst[index] - burst[(index + length - pick) % length];
            _line[index] = value;
            power += value * value;
        }

        var scale = BurstLoudness / MathF.Sqrt(power / length + SilentEnergy);
        for (var index = 0; index < length; index++) _line[index] *= scale;
    }
}
