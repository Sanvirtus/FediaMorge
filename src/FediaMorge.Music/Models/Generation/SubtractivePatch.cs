// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Music.Models.Generation;

/// <summary>
///     Sound design for the subtractive voice, a classic analog-style architecture: a unison oscillator stack
///     (detuned and spread across the stereo field: the "supersaw" width), an optional second oscillator, a sub
///     oscillator and noise, into a resonant low-pass filter with its own envelope, then an amp envelope. Pads,
///     strings, brass, leads, every synth bass and the acid line are all presets of this one voice.
/// </summary>
public sealed class SubtractivePatch
{
    /// <summary>Waveform of the unison stack.</summary>
    public OscillatorShape Shape { get; init; } = OscillatorShape.Saw;

    /// <summary>Duty cycle of the square wave (0.5 = square, smaller = thinner pulse).</summary>
    public float PulseWidth { get; init; } = 0.5f;

    /// <summary>Number of stacked, detuned oscillators (1–7).</summary>
    public int Unison { get; init; } = 1;

    /// <summary>Spread of the unison detune, cents from the outermost voice to the centre.</summary>
    public float DetuneCents { get; init; }

    /// <summary>Stereo spread of the unison stack (0 = mono, 1 = hard left and right).</summary>
    public float Spread { get; init; }

    /// <summary>Waveform of the second oscillator.</summary>
    public OscillatorShape SecondShape { get; init; } = OscillatorShape.Saw;

    /// <summary>Level of the second oscillator.</summary>
    public float SecondMix { get; init; }

    /// <summary>Tuning of the second oscillator, semitones.</summary>
    public float SecondSemitones { get; init; }

    /// <summary>Sine one octave below: weight without mud.</summary>
    public float SubMix { get; init; }

    /// <summary>White noise level (breath, bow, air).</summary>
    public float NoiseMix { get; init; }

    /// <summary>Filter cutoff at middle C, hertz.</summary>
    public float Cutoff { get; init; } = 2000f;

    /// <summary>Filter resonance (0–1).</summary>
    public float Resonance { get; init; } = 0.1f;

    /// <summary>How much the cutoff follows the played pitch (1 = fully).</summary>
    public float KeyTrack { get; init; } = 0.5f;

    /// <summary>How much harder playing opens the filter.</summary>
    public float VelocityToCutoff { get; init; } = 0.3f;

    /// <summary>How far (in octaves) the filter envelope opens the cutoff at its peak.</summary>
    public float FilterEnvelopeOctaves { get; init; }

    /// <summary>Filter envelope attack, seconds.</summary>
    public float FilterAttack { get; init; } = 0.005f;

    /// <summary>Filter envelope decay, seconds.</summary>
    public float FilterDecay { get; init; } = 0.3f;

    /// <summary>Filter envelope sustain level.</summary>
    public float FilterSustain { get; init; }

    /// <summary>Filter envelope release, seconds.</summary>
    public float FilterRelease { get; init; } = 0.3f;

    /// <summary>Amp attack, seconds.</summary>
    public float Attack { get; init; } = 0.005f;

    /// <summary>Amp decay, seconds.</summary>
    public float Decay { get; init; } = 0.3f;

    /// <summary>Amp sustain level.</summary>
    public float Sustain { get; init; } = 0.8f;

    /// <summary>Amp release, seconds.</summary>
    public float Release { get; init; } = 0.3f;

    /// <summary>Saturation after the filter (0 = clean).</summary>
    public float Drive { get; init; }

    /// <summary>Output level.</summary>
    public float Gain { get; init; } = 0.3f;

    /// <summary>How much velocity changes loudness (0 = not at all).</summary>
    public float VelocitySensitivity { get; init; } = 0.6f;

    /// <summary>Vibrato speed, hertz.</summary>
    public float VibratoRate { get; init; } = 5f;

    /// <summary>Vibrato depth, semitones.</summary>
    public float VibratoDepth { get; init; }

    /// <summary>Seconds before the vibrato fades in.</summary>
    public float VibratoDelay { get; init; } = 0.3f;

    /// <summary>Portamento time for legato (slide) notes, seconds.</summary>
    public float Glide { get; init; }

    /// <summary>
    ///     Semitones a note starts below its pitch before settling: the lip of a brass player, the swell of a voice.
    /// </summary>
    public float Scoop { get; init; }

    /// <summary>
    ///     Cents each unison voice wanders on its own, with its own vibrato: several players instead of one detuned
    ///     synthesizer. For a single voice, the unsteadiness of a bow or a breath.
    /// </summary>
    public float Drift { get; init; }

    /// <summary>Body or throat resonances added to the filtered sound.</summary>
    public Formant[] Formants { get; init; } = [];
}
