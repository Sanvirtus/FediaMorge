// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Music.Models.Generation;

namespace FediaMorge.Music.Helpers.Generation.Synthesis;

/// <summary>
///     Synthesizes one hit of any <see cref="DrumPiece" />; each piece is its own small recipe (pitch-dropped sine
///     kick, tone-plus-noise snare, multi-burst clap, square-cluster metallic hats…). This file holds the dispatch
///     and the state; the partial files hold the recipes.
/// </summary>
public sealed partial class DrumVoice : SynthesizerVoice
{
    private const float Silence = 1e-4f;
    private const float KillSeconds = 0.015f;
    private const int ClapBursts = 3;
    private const uint SeedMultiplier = 3266489917u; // xxHash prime, spreads neighbouring seeds apart
    private const uint SeedOffset = 11u;

    private readonly DrumKit _kit;
    private int _ageSamples;
    private float _amplitudeCoefficient;
    private float _amplitudeEnvelope;
    private int _burst;
    private StateVariableFilter _firstFilter;
    private float _frequency;
    private int _gate;
    private bool _isKilled;
    private NoiseSource _noise;
    private float _noiseCoefficient;
    private float _noiseEnvelope;
    private float _pan;
    private float _phase;
    private DrumPiece _piece;
    private float _pitchCoefficient;
    private float _pitchEnvelope;
    private StateVariableFilter _secondFilter;
    private float _secondPhase;
    private float _thirdPhase;
    private float _toneCoefficient;
    private float _toneEnvelope;
    private float _velocity;

    /// <summary>Creates a drum voice playing <paramref name="kit" />.</summary>
    public DrumVoice(DrumKit kit, int seed)
    {
        _kit = kit;
        _noise = new NoiseSource((uint)seed * SeedMultiplier + SeedOffset);
    }

    /// <inheritdoc />
    protected override void OnStart(in ScheduledNote note)
    {
        _piece = note.Drum;
        _velocity = note.Velocity;
        _ageSamples = 0;
        _gate = Math.Max(1, note.Length);
        _phase = 0f;
        _secondPhase = 0f;
        _thirdPhase = 0f;
        _burst = 0;
        _isKilled = false;
        _firstFilter.Reset();
        _secondFilter.Reset();
        _pan = 0f;
        _amplitudeEnvelope = 1f;
        _noiseEnvelope = 1f;
        _toneEnvelope = 1f;
        _pitchEnvelope = 1f;
        StartPiece(note.Pitch);
        if (IsAcousticPiece) StrikeAcoustic();
        else if (IsAcousticCymbal) StrikeCymbal();
    }

    /// <inheritdoc />
    protected override void OnRelease()
    {
        // One-shots ignore their gate; only the long effects end with it.
    }

    /// <inheritdoc />
    protected override void OnKill()
    {
        _isKilled = true;
        _amplitudeCoefficient = SignalMath.DecayCoefficient(KillSeconds);
        _noiseCoefficient = _amplitudeCoefficient;
        _toneCoefficient = _amplitudeCoefficient;

        // A clap killed between its bursts goes straight to its (now fast) tail; otherwise it would wait forever
        // for bursts that never come.
        if (_piece != DrumPiece.Clap) return;
        _burst = ClapBursts;
        _noiseEnvelope = MathF.Min(_noiseEnvelope, _amplitudeEnvelope);
    }

    /// <inheritdoc />
    protected override void OnRender(float[] left, float[] right, int count)
    {
        var level = _piece switch
        {
            _ when IsAcousticPiece => RenderAcoustic(left, right, count),
            _ when IsAcousticCymbal => RenderCymbal(left, right, count),
            DrumPiece.Kick => RenderKick(left, right, count),
            DrumPiece.Snare => RenderSnare(left, right, count),
            DrumPiece.Clap or DrumPiece.FingerSnap => RenderClap(left, right, count),
            DrumPiece.Rim => RenderRim(left, right, count),
            DrumPiece.TomLow or DrumPiece.TomMid or DrumPiece.TomHigh or DrumPiece.Taiko => RenderTom(left, right,
                count),
            DrumPiece.Timpani => RenderTimpani(left, right, count),
            DrumPiece.Riser or DrumPiece.ReverseCymbal or DrumPiece.Wind => RenderSweep(left, right, count),
            DrumPiece.Conga or DrumPiece.LowConga or DrumPiece.Bongo or DrumPiece.Darbuka => RenderHandDrum(left, right,
                count),
            DrumPiece.Cowbell or DrumPiece.Clave => RenderBlock(left, right, count),
            _ => RenderMetalOrNoise(left, right, count)
        };
        _ageSamples += count;
        if (level < Silence) IsActive = false;
    }

    private void StartPiece(float pitch)
    {
        switch (_piece)
        {
            case DrumPiece.Kick or DrumPiece.Snare or DrumPiece.Clap or DrumPiece.Rim or DrumPiece.FingerSnap:
                StartSkin();
                break;
            case DrumPiece.TomLow or DrumPiece.TomMid or DrumPiece.TomHigh or DrumPiece.Taiko:
                StartTom(pitch);
                break;
            case DrumPiece.Timpani:
                StartTimpani(pitch);
                break;
            case DrumPiece.Conga or DrumPiece.LowConga or DrumPiece.Bongo or DrumPiece.Darbuka:
                StartHandDrum();
                break;
            case DrumPiece.Cowbell or DrumPiece.Clave:
                StartBlock();
                break;
            default:
                StartMetalOrNoise();
                break;
        }
    }

    private void Write(float[] left, float[] right, int index, float sample)
    {
        left[index] += sample * (1f - _pan);
        right[index] += sample * (1f + _pan);
    }
}
