// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Music.Helpers.Generation.Synthesis;

/// <summary>
///     Attack-decay-sustain-release envelope: linear attack (punchy, click-free with the 1 ms minimum), exponential
///     decay and release (how real instruments fade). Retriggering continues from the current level instead of snapping
///     to zero, so fast repeated notes never click.
/// </summary>
public struct Envelope
{
    private const float MinimumAttackSeconds = 0.001f;
    private const float KillSeconds = 0.012f;
    private const float Silence = 1e-4f;

    private float _attackStep;
    private float _decayCoefficient;
    private float _releaseCoefficient;
    private float _sustain;
    private float _level;
    private EnvelopeStage _stage;

    /// <summary>True until the release has faded out.</summary>
    public readonly bool IsActive => _stage != EnvelopeStage.Idle;

    /// <summary>True while fading out after the note ended.</summary>
    public readonly bool IsReleasing => _stage == EnvelopeStage.Release;

    /// <summary>Sets the times (seconds) and the sustain level (0–1).</summary>
    public void Set(float attack, float decay, float sustain, float release)
    {
        _attackStep = 1f / (MathF.Max(attack, MinimumAttackSeconds) * SignalMath.SampleRate);
        _decayCoefficient = SignalMath.DecayCoefficient(decay);
        _releaseCoefficient = SignalMath.DecayCoefficient(release);
        _sustain = sustain;
    }

    /// <summary>Starts (or restarts) the attack.</summary>
    public void Trigger()
    {
        _stage = EnvelopeStage.Attack;
    }

    /// <summary>Starts the release.</summary>
    public void Release()
    {
        if (_stage != EnvelopeStage.Idle) _stage = EnvelopeStage.Release;
    }

    /// <summary>Fades out within about 10 ms: voice stealing and hi-hat choke.</summary>
    public void Kill()
    {
        if (_stage == EnvelopeStage.Idle) return;
        _releaseCoefficient = SignalMath.DecayCoefficient(KillSeconds);
        _stage = EnvelopeStage.Release;
    }

    /// <summary>Advances one sample and returns the level.</summary>
    public float Next()
    {
        switch (_stage)
        {
            case EnvelopeStage.Attack:
                _level += _attackStep;
                if (_level < 1f) break;
                _level = 1f;
                _stage = EnvelopeStage.Decay;
                break;
            case EnvelopeStage.Decay:
                _level = _sustain + (_level - _sustain) * _decayCoefficient;
                if (_level - _sustain >= Silence) break;
                _level = _sustain;
                _stage = _sustain <= Silence ? EnvelopeStage.Idle : EnvelopeStage.Sustain;
                break;
            case EnvelopeStage.Release:
                _level *= _releaseCoefficient;
                if (_level >= Silence) break;
                _level = 0f;
                _stage = EnvelopeStage.Idle;
                break;
        }

        return _level;
    }
}
