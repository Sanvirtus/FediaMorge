// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Music.Models.Generation;

namespace FediaMorge.Music.Helpers.Generation.Instruments;

/// <summary>Keyboards and mallets: FM keys and bells, pianos, organs, accordions.</summary>
public static partial class InstrumentLibrary
{
    private const int OrganPolyphony = 12;

    /// <summary>Tine electric piano with suitcase tremolo.</summary>
    public static readonly InstrumentPreset ElectricPiano = FrequencyModulation("Electric piano",
        new FrequencyModulationPatch
        {
            ModulatorRatio = 1f, Index = 1.9f, IndexDecay = 1.1f, IndexSustain = 0.12f, VelocityToIndex = 0.7f,
            TineRatio = 14f, TineMix = 0.12f, TineDecay = 0.22f,
            Decay = 3f, Release = 0.45f, Gain = 0.2f, TremoloRate = 4.2f, TremoloDepth = 0.3f, StereoDetuneCents = 4f
        }, reverb: 0.3f, delay: 0.1f);

    /// <summary>Vibraphone with motor tremolo.</summary>
    public static readonly InstrumentPreset Vibes = FrequencyModulation("Vibraphone", new FrequencyModulationPatch
    {
        ModulatorRatio = 4f, Index = 1.1f, IndexDecay = 0.5f, IndexSustain = 0.05f, Decay = 3.2f, Release = 0.6f,
        Gain = 0.2f, TremoloRate = 5.5f, TremoloDepth = 0.35f
    }, reverb: 0.4f, delay: 0.15f);

    /// <summary>Glassy FM bell.</summary>
    public static readonly InstrumentPreset Bell = FrequencyModulation("Bell", new FrequencyModulationPatch
    {
        ModulatorRatio = 3.5f, Index = 2.6f, IndexDecay = 2f, IndexSustain = 0.1f, Decay = 4.5f, Release = 2f,
        Gain = 0.14f, StereoDetuneCents = 6f
    }, reverb: 0.6f, delay: 0.35f);

    /// <summary>Woody marimba.</summary>
    public static readonly InstrumentPreset Marimba = FrequencyModulation("Marimba", new FrequencyModulationPatch
    {
        ModulatorRatio = 10f, Index = 1.6f, IndexDecay = 0.04f, IndexSustain = 0f, Decay = 0.7f, Release = 0.3f,
        Gain = 0.24f
    }, reverb: 0.35f, delay: 0.2f);

    /// <summary>Thumb piano.</summary>
    public static readonly InstrumentPreset Kalimba = FrequencyModulation("Kalimba", new FrequencyModulationPatch
    {
        ModulatorRatio = 7f, Index = 1.3f, IndexDecay = 0.06f, IndexSustain = 0f, TineRatio = 5.4f, TineMix = 0.08f,
        TineDecay = 0.1f, Decay = 1.4f, Release = 0.4f, Gain = 0.22f
    }, reverb: 0.4f, delay: 0.3f);

    /// <summary>Caribbean steel pan.</summary>
    public static readonly InstrumentPreset SteelPan = FrequencyModulation("Steel pan", new FrequencyModulationPatch
    {
        ModulatorRatio = 2.01f, Index = 1.5f, IndexDecay = 0.2f, IndexSustain = 0.1f, TineRatio = 4.1f,
        TineMix = 0.06f, TineDecay = 0.15f, Decay = 1.6f, Release = 0.5f, Gain = 0.2f
    }, reverb: 0.35f, delay: 0.2f);

    /// <summary>Long, beating singing bowl for meditation.</summary>
    public static readonly InstrumentPreset SingingBowl = FrequencyModulation("Singing bowl",
        new FrequencyModulationPatch
        {
            ModulatorRatio = 2.76f, Index = 0.8f, IndexDecay = 3f, IndexSustain = 0.3f, Decay = 8f, Release = 4f,
            Gain = 0.12f, TremoloRate = 0.5f, TremoloDepth = 0.2f, StereoDetuneCents = 8f
        }, 8, reverb: 0.6f, delay: 0.2f);

    /// <summary>Concert grand.</summary>
    public static readonly InstrumentPreset GrandPiano = Piano("Piano", new PianoPatch { Brightness = 0.65f }, 0.35f);

    /// <summary>Soft, muffled felt piano.</summary>
    public static readonly InstrumentPreset FeltPiano = Piano("Felt piano",
        new PianoPatch { Brightness = 0.25f, DecayScale = 0.75f, Hammer = 0.4f, Gain = 0.36f }, 0.4f, 0.08f);

    /// <summary>Mellow jazz organ.</summary>
    public static readonly InstrumentPreset JazzOrgan = Organ("Jazz organ",
        new OrganPatch { Drawbars = [0.8f, 0.8f, 0.6f, 0f, 0f, 0f, 0f, 0f] }, OrganPolyphony, reverb: 0.25f);

    /// <summary>Full, screaming gospel organ.</summary>
    public static readonly InstrumentPreset GospelOrgan = Organ("Gospel organ", new OrganPatch
    {
        Drawbars = [1f, 1f, 1f, 0.5f, 0f, 0.4f, 0f, 0.3f], Percussion = 0.4f, RotaryRate = 6.5f, RotaryDepth = 0.3f,
        Gain = 0.07f
    }, OrganPolyphony, reverb: 0.3f);

    /// <summary>Reggae "bubble" organ.</summary>
    public static readonly InstrumentPreset BubbleOrgan = Organ("Bubble organ", new OrganPatch
    {
        Drawbars = [0.4f, 1f, 0.3f, 0.5f, 0f, 0.3f, 0f, 0f], Percussion = 0.5f, Release = 0.03f, Gain = 0.07f
    }, OrganPolyphony, 0.3f, delay: 0.15f);

    /// <summary>Musette accordion: two saw-like reeds beating against each other and a third an octave up.</summary>
    public static readonly InstrumentPreset Accordion = Subtractive("Accordion", new SubtractivePatch
    {
        Unison = 2, DetuneCents = 14f, Spread = 0.35f, SecondMix = 0.3f, SecondSemitones = 12f, NoiseMix = 0.015f,
        Cutoff = 3200f, KeyTrack = 0.4f, VelocityToCutoff = 0.8f, FilterEnvelopeOctaves = 0.6f, FilterSustain = 0.6f,
        Attack = 0.03f, Decay = 0.4f, Sustain = 0.85f, Release = 0.07f, Gain = 0.18f, Drift = 4f
    }, reverb: 0.3f);

    /// <summary>Tango bandoneon: narrow, nasal reeds in octaves that open up when the bellows are pushed.</summary>
    public static readonly InstrumentPreset Bandoneon = Subtractive("Bandoneon", new SubtractivePatch
    {
        Shape = OscillatorShape.Square, PulseWidth = 0.3f, Unison = 2, DetuneCents = 5f, Spread = 0.35f,
        SecondMix = 0.4f, SecondSemitones = 12f, NoiseMix = 0.015f, Cutoff = 3500f, KeyTrack = 0.4f,
        VelocityToCutoff = 0.8f, FilterEnvelopeOctaves = 0.6f, FilterSustain = 0.6f, Attack = 0.02f, Decay = 0.4f,
        Sustain = 0.85f, Release = 0.07f, Gain = 0.16f, Drift = 4f
    }, reverb: 0.25f);
}
