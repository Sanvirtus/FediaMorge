// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Music.Models.Generation;

namespace FediaMorge.Music.Helpers.Generation.Instruments;

/// <summary>Bass instruments, synthetic and played.</summary>
public static partial class InstrumentLibrary
{
    /// <summary>Squelchy 303-style acid line.</summary>
    public static readonly InstrumentPreset AcidBass = Subtractive("Acid bass", new SubtractivePatch
    {
        Cutoff = 280, Resonance = 0.84f, KeyTrack = 0.2f, FilterEnvelopeOctaves = 3.4f, FilterAttack = 0.001f,
        FilterDecay = 0.17f, FilterSustain = 0f, FilterRelease = 0.1f, VelocityToCutoff = 0.9f,
        Attack = 0.002f, Decay = 0.2f, Sustain = 0.85f, Release = 0.06f, Drive = 0.55f, Gain = 0.15f,
        Glide = 0.055f, VelocitySensitivity = 0.4f
    }, mono: true, reverb: 0.1f, delay: 0.2f);

    /// <summary>Clean sine sub.</summary>
    public static readonly InstrumentPreset SubBass = Subtractive("Sub bass", new SubtractivePatch
    {
        Shape = OscillatorShape.Sine, SecondShape = OscillatorShape.Triangle, SecondMix = 0.18f, SecondSemitones = 12,
        Cutoff = 700, Attack = 0.005f, Decay = 0.4f, Sustain = 0.9f, Release = 0.12f, Gain = 0.42f, Glide = 0.025f,
        VelocitySensitivity = 0.3f
    }, mono: true, reverb: 0f);

    /// <summary>Plucky analog saw bass.</summary>
    public static readonly InstrumentPreset SawBass = Subtractive("Saw bass", new SubtractivePatch
    {
        Unison = 2, DetuneCents = 6, SubMix = 0.45f, Cutoff = 480, Resonance = 0.2f, KeyTrack = 0.3f,
        FilterEnvelopeOctaves = 1.6f, FilterDecay = 0.12f, FilterSustain = 0.2f,
        Attack = 0.003f, Decay = 0.2f, Sustain = 0.7f, Release = 0.08f, Gain = 0.3f
    }, mono: true, reverb: 0.05f);

    /// <summary>Detuned, driven drum-and-bass reese.</summary>
    public static readonly InstrumentPreset ReeseBass = Subtractive("Reese bass", new SubtractivePatch
    {
        Unison = 3, DetuneCents = 22, Spread = 0.3f, SubMix = 0.6f, Cutoff = 380, Resonance = 0.25f, KeyTrack = 0.2f,
        Attack = 0.01f, Decay = 0.3f, Sustain = 1f, Release = 0.15f, Drive = 0.6f, Gain = 0.17f, Glide = 0.08f
    }, mono: true, reverb: 0.05f);

    /// <summary>Growling dubstep bass; the style's wobble automation sweeps its filter.</summary>
    public static readonly InstrumentPreset WobbleBass = Subtractive("Wobble bass", new SubtractivePatch
    {
        Unison = 3, DetuneCents = 16, Spread = 0.5f, SecondShape = OscillatorShape.Square, SecondMix = 0.6f,
        SecondSemitones = 12, SubMix = 0.7f, Cutoff = 320, Resonance = 0.72f, KeyTrack = 0.1f,
        Attack = 0.004f, Decay = 0.3f, Sustain = 1f, Release = 0.06f, Drive = 1f, Gain = 0.2f, Glide = 0.05f,
        Formants = [new Formant(620, 0.8f, 0.7f), new Formant(1700, 0.8f, 0.7f)]
    }, mono: true, reverb: 0.05f);

    /// <summary>Long, distorted 808 boom with octave slides.</summary>
    public static readonly InstrumentPreset Bass808 = Subtractive("808 bass", new SubtractivePatch
    {
        Shape = OscillatorShape.Sine, SecondShape = OscillatorShape.Triangle, SecondMix = 0.1f, SecondSemitones = 12,
        Cutoff = 900, Attack = 0.002f, Decay = 1.6f, Sustain = 0.35f, Release = 0.3f, Drive = 0.45f, Gain = 0.45f,
        Glide = 0.07f, VelocitySensitivity = 0.3f
    }, mono: true, reverb: 0f);

    /// <summary>Galloping psytrance and electro bass: short and percussive.</summary>
    public static readonly InstrumentPreset RollingBass = Subtractive("Rolling bass", new SubtractivePatch
    {
        SubMix = 0.3f, Cutoff = 380, Resonance = 0.35f, KeyTrack = 0.3f, FilterEnvelopeOctaves = 2.4f,
        FilterDecay = 0.08f, FilterSustain = 0f, Attack = 0.002f, Decay = 0.12f, Sustain = 0f, Release = 0.05f,
        Drive = 0.3f, Gain = 0.32f
    }, mono: true, reverb: 0.03f);

    /// <summary>8-bit triangle bass.</summary>
    public static readonly InstrumentPreset ChipBass = Subtractive("Chip bass", new SubtractivePatch
    {
        Shape = OscillatorShape.Triangle, Cutoff = 12000, KeyTrack = 0f, Attack = 0.001f, Decay = 0.2f,
        Sustain = 1f, Release = 0.03f, Gain = 0.35f, VelocitySensitivity = 0.2f
    }, mono: true, reverb: 0f);

    /// <summary>Short bowed or synthetic low strings for ostinatos.</summary>
    public static readonly InstrumentPreset LowStrings = Subtractive("Low strings", new SubtractivePatch
    {
        Unison = 2, DetuneCents = 8, SubMix = 0.5f, Cutoff = 600, KeyTrack = 0.4f, FilterEnvelopeOctaves = 1.5f,
        FilterDecay = 0.12f, Attack = 0.005f, Decay = 0.15f, Sustain = 0.35f, Release = 0.1f, Gain = 0.36f
    }, BassPolyphony, reverb: 0.25f);

    /// <summary>Bowed cello.</summary>
    public static readonly InstrumentPreset Cello = Subtractive("Cello", new SubtractivePatch
    {
        Unison = 2, DetuneCents = 6, Cutoff = 900, KeyTrack = 0.5f, Attack = 0.12f, Decay = 0.5f, Sustain = 0.9f,
        Release = 0.4f, Gain = 0.16f, VibratoRate = 5f, VibratoDepth = 0.06f
    }, BassPolyphony, reverb: 0.4f);

    /// <summary>Plucked acoustic upright bass.</summary>
    public static readonly InstrumentPreset UprightBass = Pluck("Upright bass", new PluckPatch
    {
        Decay = 1.6f, Brightness = 0.2f, PickPosition = 0.35f, Body = 0.6f, BodyFrequency = 100f, Gain = 1.5f,
        ReleaseDecay = 0.14f, Glide = 0.05f
    }, BassPolyphony, reverb: 0.1f, amplifier: new AmplifierPatch
    {
        Drive = 0.8f, Tightness = 30f, CabinetCutoff = 500f, Presence = 0f, Level = 1.3f
    });

    /// <summary>
    ///     The same double bass heard from across the room: a round, short "thump" that leaves the middle of the mix to
    ///     the piano and the horns (swing, ska, country, sampled loops).
    /// </summary>
    public static readonly InstrumentPreset RoundUprightBass = Subtractive("Round upright bass", new SubtractivePatch
    {
        Shape = OscillatorShape.Triangle, NoiseMix = 0.04f, Cutoff = 330f, KeyTrack = 0.6f,
        FilterEnvelopeOctaves = 1.8f, FilterDecay = 0.07f, Attack = 0.004f, Decay = 1.1f, Sustain = 0.1f,
        Release = 0.08f, Gain = 0.42f, Scoop = 0.35f
    }, BassPolyphony, reverb: 0.1f);

    /// <summary>
    ///     Fingered electric bass (disco, soul, reggae): a round fundamental with just enough edge to follow the line.
    ///     A plucked-string model was tried here and always read as a synthesizer once the drums came in.
    /// </summary>
    public static readonly InstrumentPreset ElectricBass = Subtractive("Electric bass", new SubtractivePatch
    {
        Shape = OscillatorShape.Triangle, SecondShape = OscillatorShape.Saw, SecondMix = 0.3f, Cutoff = 340f,
        KeyTrack = 0.55f, FilterEnvelopeOctaves = 1.8f, FilterDecay = 0.13f, Attack = 0.003f, Decay = 1.6f,
        Sustain = 0.33f, Release = 0.06f, Gain = 0.42f
    }, BassPolyphony, reverb: 0.03f);

    /// <summary>Bright, snappy slap bass (funk).</summary>
    public static readonly InstrumentPreset SlapBass = Subtractive("Slap bass", new SubtractivePatch
    {
        Shape = OscillatorShape.Saw, SecondShape = OscillatorShape.Triangle, SecondMix = 0.3f, Cutoff = 320f,
        KeyTrack = 0.5f, FilterEnvelopeOctaves = 3.2f, FilterDecay = 0.07f, Attack = 0.002f, Decay = 1.4f,
        Sustain = 0.3f, Release = 0.05f, Gain = 0.4f
    }, BassPolyphony, reverb: 0.03f);
}
