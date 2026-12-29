// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Music.Models.Generation;

namespace FediaMorge.Music.Helpers.Generation.Mixing;

/// <summary>Per-block mixing: sidechain pump, track gains, pans and sends, effects and master.</summary>
public sealed partial class SongRenderer
{
    private const int Block = MusicEngineConstants.BlockSize;
    private const float DuckSmoothing = 0.025f;
    private const float EqualPowerScale = 1.4142f; // √2 restores unity gain at centre after the equal-power pan law
    private const float ReverbReturnBoost = 3f;
    private const float FadeInSeconds = 0.05f;
    private const float LeadSidechainShare = 0.4f;
    private const float ArpeggioPan = 0.25f;
    private readonly PingPongDelay _delay;
    private readonly float[] _delayInput = new float[Block];
    private readonly float[] _delayLeft = new float[Block];
    private readonly float[] _delayRight = new float[Block];
    private readonly float[] _duckBuffer = new float[Block];
    private readonly float _duckRelease;
    private readonly MasterBus _master;
    private readonly float[] _mixLeft = new float[Block];
    private readonly float[] _mixRight = new float[Block];

    private readonly Reverb _reverb;
    private readonly float[] _reverbInput = new float[Block];
    private readonly float[] _reverbLeft = new float[Block];
    private readonly float[] _reverbRight = new float[Block];
    private float _duck;
    private float _duckSmooth;
    private float _fadeIn;

    /// <summary>
    ///     Overall level of each role in the mix: the melody sits clearly on top, drums and bass carry the weight,
    ///     chords and pads support underneath, the arpeggio sparkles without cluttering.
    /// </summary>
    private static float RoleGain(TrackRole role)
    {
        return role switch
        {
            TrackRole.Drums => 0.85f,
            TrackRole.Bass => 0.9f,
            TrackRole.Chords => 0.75f,
            TrackRole.Pad => 0.5f,
            TrackRole.Lead => 1.55f,
            TrackRole.Arpeggio => 1.35f,
            _ => 0.5f
        };
    }

    private void ConfigureMix(MusicStyle style)
    {
        foreach (var track in _activeTracks)
        {
            track.Gain *= RoleGain(track.Role);
            track.Sidechain = track.Role switch
            {
                TrackRole.Bass or TrackRole.Pad or TrackRole.Chords or TrackRole.Arpeggio => style.Sidechain,
                TrackRole.Lead => style.Sidechain * LeadSidechainShare,
                _ => 0f
            };
            if (track.Role == TrackRole.Arpeggio && style.ArpeggioMode != ArpeggioMode.BellLoops)
                track.Pan = ArpeggioPan;
        }
    }

    private void RenderBlock(float[] left, float[] right, int offset, int count)
    {
        Automate();
        for (var index = 0; index < count; index++)
        {
            _duck *= _duckRelease;
            _duckSmooth += (_duck - _duckSmooth) * DuckSmoothing;
            _duckBuffer[index] = _duckSmooth;
        }

        Array.Clear(_mixLeft, 0, count);
        Array.Clear(_mixRight, 0, count);
        Array.Clear(_reverbInput, 0, count);
        Array.Clear(_delayInput, 0, count);
        foreach (var track in _activeTracks) MixTrack(track, count);

        var style = Song.Style;
        _reverb.Process(_reverbInput, _reverbLeft, _reverbRight, count);
        _delay.Process(_delayInput, _delayLeft, _delayRight, count);
        var reverbReturn = style.ReverbReturn * ReverbReturnBoost;
        for (var index = 0; index < count; index++)
        {
            _mixLeft[index] += _reverbLeft[index] * reverbReturn + _delayLeft[index] * style.DelayReturn;
            _mixRight[index] += _reverbRight[index] * reverbReturn + _delayRight[index] * style.DelayReturn;
        }

        _master.Process(_mixLeft, _mixRight, count);
        var fadeStep = 1f / (FadeInSeconds * MusicEngineConstants.SampleRate);
        for (var index = 0; index < count; index++)
        {
            if (_fadeIn < 1f) _fadeIn = MathF.Min(1f, _fadeIn + fadeStep);
            var gain = _fadeIn * FadeOut(Position + index);
            left[offset + index] = _mixLeft[index] * gain;
            right[offset + index] = _mixRight[index] * gain;
        }
    }

    /// <summary>
    ///     Gain of the closing fade: full until the cadence starts, then a raised-cosine curve that holds the chord at
    ///     first and lands softly on silence exactly at the last frame.
    /// </summary>
    private float FadeOut(long sample)
    {
        if (sample <= _fadeOutStart) return 1f;
        var progress = Math.Min(1.0, (sample - _fadeOutStart) / (double)(TotalFrames - _fadeOutStart));
        return (float)(0.5 * (1 + Math.Cos(Math.PI * progress)));
    }

    private void MixTrack(MixerTrack track, int count)
    {
        track.Render(count);
        var angle = (Math.Clamp(track.Pan, -1f, 1f) + 1f) * MathF.PI / 4f;
        var leftPan = MathF.Cos(angle) * EqualPowerScale;
        var rightPan = MathF.Sin(angle) * EqualPowerScale;
        for (var index = 0; index < count; index++)
        {
            var gain = track.Gain * (1f - track.Sidechain * _duckBuffer[index]);
            var leftSample = track.Left[index] * gain * leftPan;
            var rightSample = track.Right[index] * gain * rightPan;
            _mixLeft[index] += leftSample;
            _mixRight[index] += rightSample;
            var mono = (leftSample + rightSample) * 0.5f;
            _reverbInput[index] += mono * track.ReverbSend;
            _delayInput[index] += mono * track.DelaySend;
        }
    }
}
