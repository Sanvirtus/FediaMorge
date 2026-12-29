// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Music.Models.Generation;

namespace FediaMorge.Music.Helpers.Generation.Instruments;

/// <summary>Sustained ensembles: pads, string sections, brass, choir, supersaw.</summary>
public static partial class InstrumentLibrary
{
    /// <summary>Slow, warm detuned-saw pad.</summary>
    public static readonly InstrumentPreset WarmPad = Subtractive("Warm pad", new SubtractivePatch
    {
        Unison = 5, DetuneCents = 16, Spread = 0.85f, SecondMix = 0.15f, SecondSemitones = 12,
        Cutoff = 900, Resonance = 0.12f, KeyTrack = 0.3f, FilterEnvelopeOctaves = 1f,
        FilterAttack = 1.5f, FilterDecay = 3f, FilterSustain = 0.4f, FilterRelease = 3f,
        Attack = 1.2f, Decay = 2f, Sustain = 0.85f, Release = 3f, Gain = 0.13f, VelocitySensitivity = 0.3f
    }, reverb: 0.5f, delay: 0.1f);

    /// <summary>Bright, hollow pulse pad with a high sine shimmer.</summary>
    public static readonly InstrumentPreset GlassPad = Subtractive("Glass pad", new SubtractivePatch
    {
        Shape = OscillatorShape.Square, PulseWidth = 0.3f, Unison = 3, DetuneCents = 9, Spread = 0.9f,
        SecondShape = OscillatorShape.Sine, SecondMix = 0.25f, SecondSemitones = 19,
        Cutoff = 2200, Resonance = 0.2f, KeyTrack = 0.4f,
        Attack = 0.8f, Decay = 2f, Sustain = 0.8f, Release = 4f, Gain = 0.1f, VelocitySensitivity = 0.3f
    }, reverb: 0.55f, delay: 0.15f);

    /// <summary>Murky, slow pad for dark and ambient moods.</summary>
    public static readonly InstrumentPreset DarkPad = Subtractive("Dark pad", new SubtractivePatch
    {
        Unison = 4, DetuneCents = 24, Spread = 0.8f, Cutoff = 480, Resonance = 0.15f, KeyTrack = 0.2f,
        Attack = 2f, Decay = 2f, Sustain = 0.9f, Release = 4f, Gain = 0.16f, VelocitySensitivity = 0.2f
    }, reverb: 0.5f, delay: 0.1f);

    /// <summary>Legato string section.</summary>
    public static readonly InstrumentPreset Strings = Subtractive("Strings", new SubtractivePatch
    {
        Unison = 6, DetuneCents = 9, Drift = 7, Spread = 0.85f, Cutoff = 2100, KeyTrack = 0.35f, NoiseMix = 0.02f,
        Attack = 0.28f, Decay = 1f, Sustain = 0.9f, Release = 0.6f, Gain = 0.1f,
        VibratoRate = 5.4f, VibratoDepth = 0.17f, VibratoDelay = 0.1f,
        Formants = [new Formant(500, 0.5f, 0.4f), new Formant(2700, 0.5f, 0.3f)]
    }, reverb: 0.45f);

    /// <summary>Short, bowed string stabs (disco, cinematic ostinatos).</summary>
    public static readonly InstrumentPreset StringsStaccato = Subtractive("Staccato strings", new SubtractivePatch
    {
        Unison = 5, DetuneCents = 9, Drift = 8, Spread = 0.8f, Cutoff = 2000, KeyTrack = 0.35f, NoiseMix = 0.05f,
        FilterEnvelopeOctaves = 0.7f, FilterAttack = 0.02f, FilterDecay = 0.12f, FilterSustain = 0.3f,
        Attack = 0.022f, Decay = 0.16f, Sustain = 0.55f, Release = 0.13f, Gain = 0.12f, VibratoRate = 5.6f,
        VibratoDepth = 0.08f, Formants = [new Formant(520, 0.6f, 0.4f), new Formant(2800, 0.5f, 0.3f)]
    }, reverb: 0.4f);

    /// <summary>Swelling brass section.</summary>
    public static readonly InstrumentPreset Brass = Subtractive("Brass", new SubtractivePatch
    {
        Unison = 3, DetuneCents = 5, Drift = 5, Spread = 0.5f, Cutoff = 520, KeyTrack = 0.7f,
        FilterEnvelopeOctaves = 1.7f, FilterAttack = 0.09f, FilterDecay = 0.5f, FilterSustain = 0.7f,
        VelocityToCutoff = 0.8f, Attack = 0.06f, Decay = 0.3f, Sustain = 0.9f, Release = 0.2f, Gain = 0.15f,
        VibratoRate = 5f, VibratoDepth = 0.05f, VibratoDelay = 0.4f, Scoop = 0.3f,
        Formants = [new Formant(420, 0.7f, 0.4f), new Formant(1100, 0.4f, 0.4f)]
    }, 8, reverb: 0.45f);

    /// <summary>Punchy horn-section hits (ska, salsa, funk, soul).</summary>
    public static readonly InstrumentPreset BrassStab = Subtractive("Horn section", new SubtractivePatch
    {
        Unison = 3, DetuneCents = 6, Drift = 6, Spread = 0.6f, Cutoff = 800, KeyTrack = 0.7f, NoiseMix = 0.02f,
        FilterEnvelopeOctaves = 1.9f, FilterAttack = 0.03f, FilterDecay = 0.2f, FilterSustain = 0.65f,
        VelocityToCutoff = 0.9f, Attack = 0.025f, Decay = 0.2f, Sustain = 0.85f, Release = 0.07f, Gain = 0.1f,
        Scoop = 0.5f, VibratoRate = 5.2f, VibratoDepth = 0.08f, VibratoDelay = 0.3f,
        Formants = [new Formant(1100, 0.8f, 0.4f), new Formant(2300, 0.4f, 0.4f)]
    }, 12, reverb: 0.25f);

    /// <summary>Wide seven-voice trance and future-bass chord stack.</summary>
    public static readonly InstrumentPreset Supersaw = Subtractive("Supersaw", new SubtractivePatch
    {
        Unison = 7, DetuneCents = 28, Spread = 1f, Cutoff = 3200, Resonance = 0.1f, KeyTrack = 0.3f,
        FilterEnvelopeOctaves = 0.6f, FilterDecay = 0.4f, FilterSustain = 0.5f,
        Attack = 0.01f, Decay = 0.5f, Sustain = 0.8f, Release = 0.4f, Gain = 0.08f
    }, 12, reverb: 0.4f, delay: 0.2f);

    /// <summary>Breathy "aah" choir.</summary>
    public static readonly InstrumentPreset Choir = Subtractive("Choir", new SubtractivePatch
    {
        Unison = 6, DetuneCents = 14, Drift = 12, Spread = 0.9f, NoiseMix = 0.03f, Cutoff = 900, KeyTrack = 0.1f,
        Attack = 0.3f, Decay = 1f, Sustain = 0.9f, Release = 0.7f, Gain = 0.075f, VelocitySensitivity = 0.4f,
        VibratoRate = 5.2f, VibratoDepth = 0.25f, VibratoDelay = 0.2f,
        Formants = [new Formant(700, 2.4f, 0.82f), new Formant(1100, 1.8f, 0.85f), new Formant(2700, 1.4f, 0.8f)]
    }, 10, reverb: 0.6f);

    /// <summary>Slow sub-heavy drone.</summary>
    public static readonly InstrumentPreset SubDrone = Subtractive("Drone", new SubtractivePatch
    {
        Shape = OscillatorShape.Sine, SecondShape = OscillatorShape.Triangle, SecondMix = 0.2f, SecondSemitones = 12,
        Cutoff = 420, Attack = 3f, Decay = 2f, Sustain = 1f, Release = 4f, Gain = 0.17f, VelocitySensitivity = 0.2f
    }, 4, reverb: 0.15f);
}
