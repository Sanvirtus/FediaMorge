// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Music.Models.Generation;

namespace FediaMorge.Music.Helpers.Generation.Instruments;

/// <summary>Sounds that belong to one corner of the club or the street.</summary>
public static partial class InstrumentLibrary
{
    private const float CowbellInterval = 6.3f; // the two squares of the 808 cowbell, 540 and 800 Hz apart

    /// <summary>The 808 cowbell played as a melody: the signature of phonk.</summary>
    public static readonly InstrumentPreset CowbellLead = Subtractive("808 cowbell", new SubtractivePatch
    {
        Shape = OscillatorShape.Square, SecondShape = OscillatorShape.Square, SecondMix = 0.8f,
        SecondSemitones = CowbellInterval, Cutoff = 3600, KeyTrack = 0.4f, Attack = 0.001f, Decay = 0.32f,
        Sustain = 0f, Release = 0.12f, Drive = 0.5f, Gain = 0.13f, Formants = [new Formant(2400, 0.8f, 0.5f)]
    }, mono: true, reverb: 0.25f, delay: 0.12f);

    /// <summary>An 808 pushed far into distortion.</summary>
    public static readonly InstrumentPreset DistortedSub = Subtractive("Distorted 808", new SubtractivePatch
    {
        Shape = OscillatorShape.Sine, SecondMix = 0.12f, Cutoff = 1500, Attack = 0.002f, Decay = 1.2f, Sustain = 0.5f,
        Release = 0.12f, Drive = 2.2f, Gain = 0.4f, Glide = 0.09f, VelocitySensitivity = 0.3f
    }, mono: true, reverb: 0f);

    /// <summary>The hollow organ bass of UK garage and 90s house.</summary>
    public static readonly InstrumentPreset OrganBass = FrequencyModulation("Organ bass", new FrequencyModulationPatch
    {
        ModulatorRatio = 2f, Index = 1.6f, IndexDecay = 0.12f, IndexSustain = 0.25f, Attack = 0.003f, Decay = 0.7f,
        Sustain = 0.35f, Release = 0.07f, Gain = 0.45f, StereoDetuneCents = 0f
    }, 2, reverb: 0.03f);

    /// <summary>The donk: a hard, short FM bass on the off-beat of 90s dance.</summary>
    public static readonly InstrumentPreset DonkBass = FrequencyModulation("Euro bass", new FrequencyModulationPatch
    {
        ModulatorRatio = 1f, Index = 4.5f, IndexDecay = 0.16f, IndexSustain = 0.1f, Attack = 0.002f, Decay = 0.5f,
        Sustain = 0.2f, Release = 0.05f, Gain = 0.4f, StereoDetuneCents = 0f
    }, 2, reverb: 0.03f);

    /// <summary>A picked rock bass through a warm, slightly dirty amp.</summary>
    public static readonly InstrumentPreset PickedBass = Subtractive("Picked bass", new SubtractivePatch
    {
        Shape = OscillatorShape.Saw, SecondShape = OscillatorShape.Triangle, SecondMix = 0.4f, Cutoff = 420f,
        KeyTrack = 0.5f, FilterEnvelopeOctaves = 1.8f, FilterDecay = 0.15f, Attack = 0.002f, Decay = 1.4f,
        Sustain = 0.6f, Release = 0.05f, Gain = 0.4f, Drive = 0.3f
    }, BassPolyphony, reverb: 0.03f);

    /// <summary>A hard dance lead: a stack of saws driven until it screams.</summary>
    public static readonly InstrumentPreset HardLead = Subtractive("Hard lead", new SubtractivePatch
    {
        Unison = 5, DetuneCents = 20, Spread = 0.8f, SecondShape = OscillatorShape.Square, SecondMix = 0.4f,
        SecondSemitones = -12, Cutoff = 5200, Resonance = 0.15f, Attack = 0.004f, Decay = 0.4f, Sustain = 0.85f,
        Release = 0.18f, Drive = 1.2f, Gain = 0.075f, Glide = 0.05f
    }, mono: true, reverb: 0.4f, delay: 0.25f);

    /// <summary>The bright, compressed piano of house and eurodance riffs.</summary>
    public static readonly InstrumentPreset DancePiano = Piano("Dance piano",
        new PianoPatch { Brightness = 0.95f, DecayScale = 0.8f, Hammer = 0.35f, Gain = 0.24f, DetuneCents = 3f }, 0.25f,
        0.1f);

    /// <summary>A saloon upright, years after its last tuning.</summary>
    public static readonly InstrumentPreset HonkyTonkPiano = Piano("Honky-tonk piano",
        new PianoPatch { Brightness = 0.8f, DecayScale = 0.85f, Hammer = 0.4f, Gain = 0.24f, DetuneCents = 16f }, 0.2f);

    /// <summary>A harmonium: reeds and bellows.</summary>
    public static readonly InstrumentPreset Harmonium = Organ("Harmonium", new OrganPatch
    {
        Drawbars = [0.6f, 1f, 0.2f, 0.8f, 0.2f, 0.5f, 0.2f, 0.2f], Percussion = 0f, KeyClick = 0f, Attack = 0.12f,
        Release = 0.25f, RotaryRate = 0.3f, RotaryDepth = 0.06f, ReedDetuneCents = 9f, Gain = 0.045f
    }, OrganPolyphony, reverb: 0.3f);

    /// <summary>Violins of a disco or Philadelphia soul record: quick and bright.</summary>
    public static readonly InstrumentPreset DiscoStrings = Subtractive("Disco strings", new SubtractivePatch
    {
        Unison = 6, DetuneCents = 9, Drift = 8, Spread = 0.9f, Cutoff = 3000, KeyTrack = 0.3f, NoiseMix = 0.02f,
        Attack = 0.06f, Decay = 0.5f, Sustain = 0.9f, Release = 0.18f, Gain = 0.07f, VibratoRate = 5.7f,
        VibratoDepth = 0.22f, VibratoDelay = 0.08f, Scoop = 0.2f,
        Formants = [new Formant(500, 0.5f, 0.4f), new Formant(2900, 0.6f, 0.3f)]
    }, 12, reverb: 0.45f);
}
