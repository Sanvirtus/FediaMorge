// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Music.Models.Generation;

namespace FediaMorge.Music.Helpers.Generation.Instruments;

/// <summary>Reeds, voices and low brass.</summary>
public static partial class InstrumentLibrary
{
    /// <summary>A woody clarinet: hollow, with only odd harmonics.</summary>
    public static readonly InstrumentPreset Clarinet = Subtractive("Clarinet", new SubtractivePatch
    {
        Shape = OscillatorShape.Square, Cutoff = 1900, Resonance = 0.05f, KeyTrack = 0.5f, NoiseMix = 0.015f,
        Attack = 0.03f, Decay = 0.2f, Sustain = 0.9f, Release = 0.09f, Gain = 0.1f, VibratoRate = 5.4f,
        VibratoDepth = 0.12f, VibratoDelay = 0.2f, Glide = 0.05f, Scoop = 0.8f,
        Formants = [new Formant(1500, 0.5f, 0.5f)]
    }, mono: true, reverb: 0.3f);

    /// <summary>A loud double reed: zurna, shawm or bombard.</summary>
    public static readonly InstrumentPreset DoubleReed = Subtractive("Double reed", new SubtractivePatch
    {
        Shape = OscillatorShape.Square, PulseWidth = 0.14f, Cutoff = 3800, KeyTrack = 0.2f, Attack = 0.02f,
        Decay = 0.2f, Sustain = 0.92f, Release = 0.07f, Gain = 0.06f, VibratoRate = 5.6f, VibratoDepth = 0.22f,
        VibratoDelay = 0.2f, Glide = 0.05f, Scoop = 0.5f,
        Formants = [new Formant(1050, 1.4f, 0.7f), new Formant(2800, 1f, 0.6f)]
    }, mono: true, reverb: 0.35f);

    /// <summary>Tin whistle: a thin, pure pipe with a chiff.</summary>
    public static readonly InstrumentPreset TinWhistle = Subtractive("Tin whistle", new SubtractivePatch
    {
        Shape = OscillatorShape.Sine, SecondShape = OscillatorShape.Triangle, SecondMix = 0.25f, SecondSemitones = 12,
        NoiseMix = 0.05f, Cutoff = 6000, Attack = 0.018f, Decay = 0.1f, Sustain = 0.9f, Release = 0.05f, Gain = 0.13f,
        VibratoRate = 5.2f, VibratoDepth = 0.1f, VibratoDelay = 0.3f, Glide = 0.015f
    }, mono: true, reverb: 0.35f);

    /// <summary>A bowed two-string erhu: nasal, with wide slides and vibrato.</summary>
    public static readonly InstrumentPreset Erhu = Subtractive("Erhu", new SubtractivePatch
    {
        Cutoff = 3000, KeyTrack = 0.2f, NoiseMix = 0.02f, Attack = 0.06f, Decay = 0.2f, Sustain = 0.95f,
        Release = 0.15f, Gain = 0.075f, VibratoRate = 5.6f, VibratoDepth = 0.32f, VibratoDelay = 0.2f, Glide = 0.11f,
        Scoop = 0.7f, Formants = [new Formant(850, 1.6f, 0.75f), new Formant(1900, 0.8f, 0.6f)]
    }, mono: true, reverb: 0.45f);

    /// <summary>A solo voice singing "ah".</summary>
    public static readonly InstrumentPreset Voice = Subtractive("Voice", new SubtractivePatch
    {
        Drift = 14, NoiseMix = 0.02f, Cutoff = 1400, KeyTrack = 0.3f, Attack = 0.05f, Decay = 0.4f, Sustain = 0.8f,
        Release = 0.12f, Gain = 0.16f, VibratoRate = 5.4f, VibratoDepth = 0.35f, VibratoDelay = 0.3f, Glide = 0.05f,
        Scoop = 0.8f,
        Formants = [new Formant(750, 1.2f, 0.7f), new Formant(1150, 0.9f, 0.75f), new Formant(2800, 0.5f, 0.7f)]
    }, mono: true, reverb: 0.4f, delay: 0.15f);

    /// <summary>A gospel or disco backing choir with a quick attack.</summary>
    public static readonly InstrumentPreset BackingVocals = Subtractive("Backing vocals", new SubtractivePatch
    {
        Unison = 5, DetuneCents = 12, Drift = 13, Spread = 0.9f, NoiseMix = 0.03f, Cutoff = 800, KeyTrack = 0.1f,
        Attack = 0.05f, Decay = 0.4f, Sustain = 0.9f, Release = 0.16f, Gain = 0.075f, VibratoRate = 5.5f,
        VibratoDepth = 0.3f, VibratoDelay = 0.15f, Scoop = 0.5f,
        Formants = [new Formant(740, 2.6f, 0.83f), new Formant(1150, 1.9f, 0.86f), new Formant(2750, 1.5f, 0.82f)]
    }, 12, reverb: 0.45f);

    /// <summary>A tuba on the beat.</summary>
    public static readonly InstrumentPreset Tuba = Subtractive("Tuba", new SubtractivePatch
    {
        Cutoff = 260, Resonance = 0.1f, KeyTrack = 0.4f, FilterEnvelopeOctaves = 1.4f, FilterAttack = 0.02f,
        FilterDecay = 0.12f, FilterSustain = 0.5f, SubMix = 0.1f, NoiseMix = 0.01f, Attack = 0.02f, Decay = 0.3f,
        Sustain = 0.7f, Release = 0.08f, Gain = 0.42f, Scoop = 0.3f
    }, mono: true, reverb: 0.15f);

    /// <summary>A trombone section voice.</summary>
    public static readonly InstrumentPreset Trombone = Subtractive("Trombone", new SubtractivePatch
    {
        Drift = 4, Cutoff = 480, KeyTrack = 0.7f, FilterEnvelopeOctaves = 1.9f, FilterAttack = 0.055f,
        FilterDecay = 0.3f, FilterSustain = 0.75f, VelocityToCutoff = 0.9f, NoiseMix = 0.015f, Attack = 0.04f,
        Decay = 0.2f, Sustain = 0.9f, Release = 0.09f, Gain = 0.13f, VibratoRate = 5f, VibratoDepth = 0.12f,
        VibratoDelay = 0.3f, Glide = 0.07f, Scoop = 0.5f,
        Formants = [new Formant(550, 0.9f, 0.45f), new Formant(1400, 0.4f, 0.4f)]
    }, mono: true, reverb: 0.3f);
}
