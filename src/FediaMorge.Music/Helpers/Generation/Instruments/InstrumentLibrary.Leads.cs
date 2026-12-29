// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Music.Models.Generation;

namespace FediaMorge.Music.Helpers.Generation.Instruments;

/// <summary>Solo voices: synth leads, winds, reeds and horns.</summary>
public static partial class InstrumentLibrary
{
    /// <summary>Classic gliding analog lead.</summary>
    public static readonly InstrumentPreset SynthLead = Subtractive("Synth lead", new SubtractivePatch
    {
        Unison = 2, DetuneCents = 8, Spread = 0.3f, SecondShape = OscillatorShape.Square, SecondMix = 0.3f,
        SecondSemitones = -12, Cutoff = 2400, Resonance = 0.25f, KeyTrack = 0.4f, FilterEnvelopeOctaves = 1f,
        FilterDecay = 0.4f, FilterSustain = 0.3f, Attack = 0.01f, Decay = 0.4f, Sustain = 0.75f, Release = 0.3f,
        Gain = 0.14f, VibratoRate = 5.5f, VibratoDepth = 0.12f, VibratoDelay = 0.35f, Glide = 0.06f
    }, mono: true, reverb: 0.3f, delay: 0.3f);

    /// <summary>Reedy melodica (dub, lo-fi).</summary>
    public static readonly InstrumentPreset Melodica = Subtractive("Melodica", new SubtractivePatch
    {
        Shape = OscillatorShape.Square, PulseWidth = 0.42f, SecondMix = 0.25f, Cutoff = 1700, Resonance = 0.1f,
        NoiseMix = 0.03f, Attack = 0.03f, Decay = 0.2f, Sustain = 0.9f, Release = 0.15f, Gain = 0.13f,
        VibratoRate = 5f, VibratoDepth = 0.1f, Glide = 0.03f
    }, mono: true, reverb: 0.25f, delay: 0.35f);

    /// <summary>Concert flute or recorder.</summary>
    public static readonly InstrumentPreset Flute = Subtractive("Flute", new SubtractivePatch
    {
        Shape = OscillatorShape.Sine, SecondShape = OscillatorShape.Triangle, SecondMix = 0.12f, SecondSemitones = 12,
        NoiseMix = 0.05f, Cutoff = 3500, KeyTrack = 0.3f, Attack = 0.07f, Decay = 0.2f, Sustain = 0.85f,
        Release = 0.18f, Gain = 0.2f, VibratoRate = 4.8f, VibratoDepth = 0.14f, VibratoDelay = 0.3f, Glide = 0.04f
    }, mono: true, reverb: 0.4f, delay: 0.15f);

    /// <summary>Breathy bamboo flute (shakuhachi, ney): lots of air, wide vibrato, long slides.</summary>
    public static readonly InstrumentPreset BreathyFlute = Subtractive("Bamboo flute", new SubtractivePatch
    {
        Shape = OscillatorShape.Sine, SecondShape = OscillatorShape.Triangle, SecondMix = 0.08f, SecondSemitones = 12,
        NoiseMix = 0.12f, Cutoff = 2500, KeyTrack = 0.3f, Attack = 0.12f, Decay = 0.3f, Sustain = 0.8f,
        Release = 0.25f, Gain = 0.2f, VibratoRate = 5f, VibratoDepth = 0.2f, VibratoDelay = 0.2f, Glide = 0.08f
    }, mono: true, reverb: 0.55f, delay: 0.2f);

    /// <summary>Folk fiddle or tango violin.</summary>
    public static readonly InstrumentPreset Fiddle = Subtractive("Fiddle", new SubtractivePatch
    {
        Drift = 7, Cutoff = 3200, KeyTrack = 0.2f, NoiseMix = 0.03f, FilterEnvelopeOctaves = 0.5f, FilterAttack = 0.06f,
        FilterDecay = 0.3f, FilterSustain = 0.6f, Attack = 0.05f, Decay = 0.2f, Sustain = 0.9f, Release = 0.1f,
        Gain = 0.077f, VibratoRate = 5.8f, VibratoDepth = 0.24f, VibratoDelay = 0.14f, Glide = 0.03f, Scoop = 0.15f,
        Formants =
        [
            new Formant(290, 0.7f, 0.7f), new Formant(480, 0.8f, 0.7f), new Formant(1000, 0.5f, 0.6f),
            new Formant(2600, 1.1f, 0.4f)
        ]
    }, mono: true, reverb: 0.35f);

    /// <summary>Harmon-muted jazz trumpet.</summary>
    public static readonly InstrumentPreset MutedTrumpet = Subtractive("Muted trumpet", new SubtractivePatch
    {
        Cutoff = 1500, Resonance = 0.1f, KeyTrack = 0.6f, FilterEnvelopeOctaves = 1f, FilterAttack = 0.03f,
        FilterDecay = 0.25f, FilterSustain = 0.4f, NoiseMix = 0.02f, Attack = 0.025f, Decay = 0.3f, Sustain = 0.8f,
        Release = 0.08f, Gain = 0.085f, VibratoRate = 5f, VibratoDepth = 0.1f, Glide = 0.03f, Scoop = 0.4f,
        Formants = [new Formant(1700, 1.8f, 0.75f), new Formant(3200, 0.8f, 0.6f)]
    }, mono: true, reverb: 0.3f);

    /// <summary>Open, bright trumpet (salsa, ska, marches).</summary>
    public static readonly InstrumentPreset Trumpet = Subtractive("Trumpet", new SubtractivePatch
    {
        Drift = 4, Cutoff = 750, KeyTrack = 0.8f, FilterEnvelopeOctaves = 2f, FilterAttack = 0.045f,
        FilterDecay = 0.2f, FilterSustain = 0.8f, VelocityToCutoff = 0.9f, NoiseMix = 0.015f, Attack = 0.03f,
        Decay = 0.15f, Sustain = 0.92f, Release = 0.07f, Gain = 0.115f, VibratoRate = 5.4f, VibratoDepth = 0.13f,
        VibratoDelay = 0.28f, Glide = 0.02f, Scoop = 0.35f,
        Formants = [new Formant(1250, 1f, 0.4f), new Formant(2500, 0.5f, 0.4f)]
    }, mono: true, reverb: 0.3f, delay: 0.08f);

    /// <summary>Growly tenor saxophone.</summary>
    public static readonly InstrumentPreset Saxophone = Subtractive("Saxophone", new SubtractivePatch
    {
        Drift = 6, SecondShape = OscillatorShape.Square, SecondMix = 0.3f, Cutoff = 1100, KeyTrack = 0.35f,
        FilterEnvelopeOctaves = 1.1f, FilterAttack = 0.04f, FilterDecay = 0.25f, FilterSustain = 0.7f,
        VelocityToCutoff = 0.9f, NoiseMix = 0.07f, Attack = 0.03f, Decay = 0.2f, Sustain = 0.9f, Release = 0.08f,
        Drive = 0.12f, Gain = 0.09f, VibratoRate = 5.1f, VibratoDepth = 0.2f, VibratoDelay = 0.22f, Glide = 0.035f,
        Scoop = 0.7f,
        Formants = [new Formant(450, 1f, 0.6f), new Formant(900, 0.8f, 0.5f), new Formant(2300, 0.8f, 0.5f)]
    }, mono: true, reverb: 0.3f, delay: 0.08f);

    /// <summary>Bendy blues and country harmonica.</summary>
    public static readonly InstrumentPreset Harmonica = Subtractive("Harmonica", new SubtractivePatch
    {
        Drift = 6, Shape = OscillatorShape.Square, PulseWidth = 0.22f, Cutoff = 2300, KeyTrack = 0.2f,
        NoiseMix = 0.06f, Attack = 0.03f, Decay = 0.2f, Sustain = 0.9f, Release = 0.07f, Gain = 0.065f,
        VibratoRate = 5.4f, VibratoDepth = 0.2f, VibratoDelay = 0.18f, Glide = 0.05f, Scoop = 0.7f,
        Formants = [new Formant(800, 1f, 0.6f), new Formant(2900, 0.8f, 0.5f)]
    }, mono: true, reverb: 0.3f);

    /// <summary>8-bit pulse lead.</summary>
    public static readonly InstrumentPreset ChipLead = Subtractive("Chip lead", new SubtractivePatch
    {
        Shape = OscillatorShape.Square, PulseWidth = 0.25f, Cutoff = 12000, KeyTrack = 0f, Resonance = 0f,
        Attack = 0.001f, Decay = 0.1f, Sustain = 0.8f, Release = 0.05f, Gain = 0.1f,
        VibratoRate = 6f, VibratoDepth = 0.15f, VibratoDelay = 0.2f, VelocitySensitivity = 0.3f
    }, mono: true, reverb: 0.1f, delay: 0.25f);

    /// <summary>8-bit square for chords and arpeggios.</summary>
    public static readonly InstrumentPreset ChipSquare = Subtractive("Chip square", new SubtractivePatch
    {
        Shape = OscillatorShape.Square, Cutoff = 12000, KeyTrack = 0f, Resonance = 0f,
        Attack = 0.001f, Decay = 0.15f, Sustain = 0.6f, Release = 0.03f, Gain = 0.07f, VelocitySensitivity = 0.3f
    }, 8, reverb: 0.1f, delay: 0.15f);

    /// <summary>Filter-plucked synth (trance, house, synthwave arpeggios).</summary>
    public static readonly InstrumentPreset PluckSynth = Subtractive("Pluck synth", new SubtractivePatch
    {
        Unison = 2, DetuneCents = 10, Spread = 0.6f, Cutoff = 500, Resonance = 0.3f, KeyTrack = 0.4f,
        FilterEnvelopeOctaves = 3f, FilterAttack = 0.001f, FilterDecay = 0.18f,
        Attack = 0.002f, Decay = 0.35f, Sustain = 0f, Release = 0.2f, Gain = 0.21f
    }, 12, reverb: 0.3f, delay: 0.35f);

    /// <summary>Dub chord stab drenched in delay.</summary>
    public static readonly InstrumentPreset DubStab = Subtractive("Dub stab", new SubtractivePatch
    {
        Unison = 3, DetuneCents = 12, Spread = 0.5f, Cutoff = 700, Resonance = 0.35f, FilterEnvelopeOctaves = 2f,
        FilterDecay = 0.2f, Attack = 0.003f, Decay = 0.3f, Sustain = 0f, Release = 0.2f, Gain = 0.24f
    }, 12, reverb: 0.35f, delay: 0.5f);

    /// <summary>Quacky funk clavinet.</summary>
    public static readonly InstrumentPreset Clavinet = Subtractive("Clavinet", new SubtractivePatch
    {
        Shape = OscillatorShape.Square, PulseWidth = 0.25f, Cutoff = 1200, Resonance = 0.45f, KeyTrack = 0.5f,
        FilterEnvelopeOctaves = 2.5f, FilterAttack = 0.001f, FilterDecay = 0.12f,
        Attack = 0.001f, Decay = 0.4f, Sustain = 0.2f, Release = 0.06f, Drive = 0.2f, Gain = 0.16f
    }, 8, pan: 0.2f, reverb: 0.15f);
}
