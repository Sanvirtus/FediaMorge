// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Music.Models.Generation;

namespace FediaMorge.Music.Helpers.Generation.Instruments;

/// <summary>Electric guitars other than the plain distorted pair, and lap instruments.</summary>
public static partial class InstrumentLibrary
{
    /// <summary>Tight, very high-gain rhythm guitars, one on each side.</summary>
    public static readonly InstrumentPreset MetalGuitar = Pluck("Metal guitar", new PluckPatch
    {
        Decay = 5f, Brightness = 0.9f, PickPosition = 0.09f, Body = 0.05f, Gain = 0.5f, ReleaseDecay = 0.045f
    }, reverb: 0.06f, amplifier: new AmplifierPatch
    {
        Drive = 34f, Tightness = 170f, CabinetCutoff = 5200f, Presence = 0.9f, DoubleTracked = true, Level = 0.23f
    });

    /// <summary>A crunchy open amp for punk, ska upstrokes and garage rock.</summary>
    public static readonly InstrumentPreset CrunchGuitar = Pluck("Crunch guitar", new PluckPatch
    {
        Decay = 3.5f, Brightness = 0.88f, PickPosition = 0.1f, Body = 0.1f, Gain = 0.5f, ReleaseDecay = 0.05f
    }, reverb: 0.1f, amplifier: new AmplifierPatch
    {
        Drive = 5f, CabinetCutoff = 5400f, Presence = 0.8f, DoubleTracked = true, Level = 0.32f
    });

    /// <summary>A singing, slightly overdriven blues lead with finger vibrato.</summary>
    public static readonly InstrumentPreset BluesGuitar = Pluck("Blues guitar", new PluckPatch
    {
        Decay = 5f, Brightness = 0.8f, PickPosition = 0.2f, Body = 0.2f, Gain = 0.55f, ReleaseDecay = 0.1f,
        VibratoDepth = 0.35f, Glide = 0.09f
    }, mono: true, pan: 0.12f, reverb: 0.3f, delay: 0.12f, amplifier: new AmplifierPatch
    {
        Drive = 4f, CabinetCutoff = 4300f, Presence = 0.5f, Level = 0.3f
    });

    /// <summary>A clean hollow-body guitar for jazz and soul chords.</summary>
    public static readonly InstrumentPreset CleanGuitar = Pluck("Clean guitar", new PluckPatch
    {
        Decay = 2.4f, Brightness = 0.7f, PickPosition = 0.22f, Body = 0.25f, BodyFrequency = 220f, Gain = 0.6f,
        ReleaseDecay = 0.08f
    }, pan: -0.2f, reverb: 0.25f, amplifier: new AmplifierPatch
    {
        Drive = 1.2f, Tightness = 60f, CabinetCutoff = 4200f, Presence = 0.3f, Level = 0.55f
    });

    /// <summary>A bridge-pickup twang through a dripping spring reverb.</summary>
    public static readonly InstrumentPreset TwangGuitar = Pluck("Twang guitar", new PluckPatch
    {
        Decay = 3f, Brightness = 0.95f, PickPosition = 0.07f, Body = 0.1f, Gain = 0.55f, ReleaseDecay = 0.1f,
        VibratoDepth = 0.1f, Glide = 0.05f
    }, 8, reverb: 0.75f, delay: 0.15f, amplifier: new AmplifierPatch
    {
        Drive = 1.8f, Tightness = 120f, CabinetCutoff = 6500f, Presence = 0.9f, Level = 0.5f
    });

    /// <summary>Pedal steel: long notes that slide into each other.</summary>
    public static readonly InstrumentPreset PedalSteel = Pluck("Pedal steel", new PluckPatch
    {
        Decay = 7f, Brightness = 0.8f, PickPosition = 0.16f, Body = 0.1f, Gain = 0.5f, ReleaseDecay = 0.4f,
        VibratoDepth = 0.22f, Glide = 0.2f
    }, mono: true, pan: 0.2f, reverb: 0.45f, delay: 0.15f, amplifier: new AmplifierPatch
    {
        Drive = 1.3f, Tightness = 90f, CabinetCutoff = 5000f, Presence = 0.4f, Level = 0.5f
    });

    /// <summary>A bright mandolin or bouzouki, for tremolo and folk tunes.</summary>
    public static readonly InstrumentPreset Mandolin = Pluck("Mandolin", new PluckPatch
    {
        Decay = 0.9f, Brightness = 0.93f, PickPosition = 0.12f, Body = 0.45f, BodyFrequency = 480f, Gain = 0.55f
    }, pan: 0.2f, reverb: 0.25f);
}
