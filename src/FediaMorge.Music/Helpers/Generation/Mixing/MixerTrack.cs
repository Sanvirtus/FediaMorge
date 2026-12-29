// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Music.Helpers.Generation.Synthesis;
using FediaMorge.Music.Models.Generation;

namespace FediaMorge.Music.Helpers.Generation.Mixing;

/// <summary>
///     One mixer channel: a fixed voice pool for one instrument, its level and pan, effect sends and sidechain depth,
///     plus automatable low- and high-pass filters for intros, build-ups and breakdowns. Voices are allocated once per
///     song; nothing allocates while rendering.
/// </summary>
public sealed class MixerTrack
{
    private const int VoiceSeedStride = 31;
    private const float OpenLowpass = 20000f;
    private const float LowpassBypass = 19000f;
    private const float HighpassBypass = 25f;
    private const float LowpassResonance = 0.15f;
    private const float HighpassResonance = 0.1f;
    private readonly Amplifier? _amplifier;
    private readonly bool _isMono;

    private readonly SynthesizerVoice[] _voices;
    private float _highpassFrequency;
    private StateVariableFilter _leftHighpass;
    private StateVariableFilter _leftLowpass;
    private float _lowpassFrequency = OpenLowpass;
    private SynthesizerVoice? _openHatVoice;
    private StateVariableFilter _rightHighpass;
    private StateVariableFilter _rightLowpass;

    /// <summary>Creates a track for <paramref name="role" /> playing <paramref name="preset" />.</summary>
    public MixerTrack(TrackRole role, InstrumentPreset preset, int seed)
    {
        Role = role;
        Preset = preset;
        _isMono = preset.Mono;
        if (preset.Amplifier is not null) _amplifier = new Amplifier(preset.Amplifier);
        _voices = new SynthesizerVoice[Math.Max(1, preset.Polyphony)];
        for (var index = 0; index < _voices.Length; index++)
            _voices[index] = preset.Create(seed * VoiceSeedStride + index);
        Gain = preset.Gain;
        Pan = preset.Pan;
        ReverbSend = preset.Reverb;
        DelaySend = preset.Delay;
    }

    /// <summary>What the track plays.</summary>
    public TrackRole Role { get; }

    /// <summary>The instrument.</summary>
    public InstrumentPreset Preset { get; }

    /// <summary>Level.</summary>
    public float Gain { get; set; }

    /// <summary>Stereo position.</summary>
    public float Pan { get; set; }

    /// <summary>Reverb send.</summary>
    public float ReverbSend { get; set; }

    /// <summary>Delay send.</summary>
    public float DelaySend { get; set; }

    /// <summary>0–1: how deeply the kick ducks this track (the dance-music "pumping").</summary>
    public float Sidechain { get; set; }

    /// <summary>Applied to every voice each block (tape wow).</summary>
    public float PitchOffset { get; set; }

    /// <summary>Applied to every voice each block (sweeps, wobble).</summary>
    public float CutoffScale { get; set; } = 1f;

    /// <summary>The rendered block, left channel.</summary>
    public float[] Left { get; } = new float[MusicEngineConstants.BlockSize];

    /// <summary>The rendered block, right channel.</summary>
    public float[] Right { get; } = new float[MusicEngineConstants.BlockSize];

    /// <summary>
    ///     Sets the automation filters; a low-pass above 19 kHz and a high-pass below 25 Hz are bypassed.
    /// </summary>
    public void SetFilters(float lowpassFrequency, float highpassFrequency)
    {
        _lowpassFrequency = lowpassFrequency;
        _highpassFrequency = highpassFrequency;
        if (lowpassFrequency < LowpassBypass)
        {
            _leftLowpass.Set(lowpassFrequency, LowpassResonance);
            _rightLowpass.Set(lowpassFrequency, LowpassResonance);
        }

        if (highpassFrequency > HighpassBypass)
        {
            _leftHighpass.Set(highpassFrequency, HighpassResonance);
            _rightHighpass.Set(highpassFrequency, HighpassResonance);
        }
    }

    /// <summary>Starts a note on a free (or the oldest) voice.</summary>
    public void Trigger(in ScheduledNote note)
    {
        if (_isMono)
        {
            var voice = _voices[0];
            if (note.Slide && voice.IsActive) voice.Legato(note);
            else voice.Start(note);
            return;
        }

        // Closed and open hats share one choke group, like a real hi-hat: any new hat hit cuts a ringing open hat.
        if (note.Drum is DrumPiece.ClosedHat or DrumPiece.OpenHat && _openHatVoice is { IsActive: true })
            _openHatVoice.Kill();

        var allocated = Allocate();
        allocated.Start(note);

        // Remember the open hat, and forget it the moment its voice is reused for anything else, or the next hat
        // would choke that unrelated sound instead.
        if (note.Drum == DrumPiece.OpenHat) _openHatVoice = allocated;
        else if (ReferenceEquals(allocated, _openHatVoice)) _openHatVoice = null;
    }

    /// <summary>
    ///     Renders every active voice into <see cref="Left" /> and <see cref="Right" /> (overwriting) and applies the
    ///     filters.
    /// </summary>
    public void Render(int count)
    {
        Array.Clear(Left, 0, count);
        Array.Clear(Right, 0, count);
        foreach (var voice in _voices)
        {
            if (!voice.IsActive) continue;
            voice.PitchOffset = PitchOffset;
            voice.CutoffScale = CutoffScale;
            voice.Render(Left, Right, count);
        }

        _amplifier?.Process(Left, Right, count);
        if (_lowpassFrequency < LowpassBypass)
        {
            for (var index = 0; index < count; index++)
            {
                Left[index] = _leftLowpass.Lowpass(Left[index]);
                Right[index] = _rightLowpass.Lowpass(Right[index]);
            }
        }

        if (_highpassFrequency <= HighpassBypass) return;
        for (var index = 0; index < count; index++)
        {
            Left[index] = _leftHighpass.Highpass(Left[index]);
            Right[index] = _rightHighpass.Highpass(Right[index]);
        }
    }

    /// <summary>A free voice if there is one, otherwise the oldest.</summary>
    private SynthesizerVoice Allocate()
    {
        var oldest = _voices[0];
        foreach (var voice in _voices)
        {
            if (!voice.IsActive) return voice;
            if (voice.Age > oldest.Age) oldest = voice;
        }

        return oldest;
    }
}
