// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Music.Models.Generation;

namespace FediaMorge.Music.Helpers.Generation.Instruments;

/// <summary>Plucked strings: guitars clean and distorted, harp, harpsichord and the world lutes.</summary>
public static partial class InstrumentLibrary
{
    /// <summary>Steel-string acoustic guitar.</summary>
    public static readonly InstrumentPreset SteelGuitar = Pluck("Steel guitar", new PluckPatch
    {
        Decay = 3f, Brightness = 0.82f, PickPosition = 0.13f, Body = 0.3f, BodyFrequency = 190f, Gain = 0.55f
    }, reverb: 0.3f);

    /// <summary>Nylon-string classical guitar.</summary>
    public static readonly InstrumentPreset NylonGuitar = Pluck("Nylon guitar", new PluckPatch
    {
        Decay = 2.2f, Brightness = 0.55f, PickPosition = 0.2f, Body = 0.45f, BodyFrequency = 160f, Gain = 0.65f
    }, reverb: 0.3f);

    /// <summary>Concert harp.</summary>
    public static readonly InstrumentPreset Harp = Pluck("Harp", new PluckPatch
    {
        Decay = 4f, Brightness = 0.72f, PickPosition = 0.45f, Body = 0.15f, BodyFrequency = 240f, Gain = 0.25f,
        ReleaseDecay = 2f
    }, 16, reverb: 0.5f);

    /// <summary>Plucked orchestral strings.</summary>
    public static readonly InstrumentPreset Pizzicato = Pluck("Pizzicato", new PluckPatch
    {
        Decay = 0.6f, Brightness = 0.6f, PickPosition = 0.3f, Body = 0.4f, BodyFrequency = 220f, Gain = 0.6f
    }, 16, reverb: 0.45f);

    /// <summary>Choppy offbeat reggae and ska guitar.</summary>
    public static readonly InstrumentPreset SkankGuitar = Pluck("Skank guitar", new PluckPatch
    {
        Decay = 1.2f, Brightness = 0.82f, PickPosition = 0.13f, Body = 0.2f, BodyFrequency = 250f, Gain = 0.6f,
        ReleaseDecay = 0.05f
    }, 16, pan: -0.3f, reverb: 0.25f, delay: 0.3f, amplifier: new AmplifierPatch
    {
        Drive = 1.3f, Tightness = 150f, CabinetCutoff = 4800f, Presence = 0.6f, Level = 0.45f
    });

    /// <summary>Clean, bright funk and disco rhythm guitar.</summary>
    public static readonly InstrumentPreset FunkGuitar = Pluck("Funk guitar", new PluckPatch
    {
        Decay = 1.4f, Brightness = 0.92f, PickPosition = 0.08f, Body = 0.15f, BodyFrequency = 300f, Gain = 0.6f,
        ReleaseDecay = 0.035f
    }, 16, pan: 0.3f, reverb: 0.12f, amplifier: new AmplifierPatch
    {
        Drive = 1.3f, Tightness = 260f, CabinetCutoff = 3000f, Presence = 0f, Level = 0.42f
    });

    /// <summary>Distorted rhythm guitar through a cabinet.</summary>
    public static readonly InstrumentPreset DistortedGuitar = Pluck("Distorted guitar", new PluckPatch
    {
        Decay = 5f, Brightness = 0.82f, PickPosition = 0.12f, Body = 0.1f, Gain = 0.5f, ReleaseDecay = 0.06f
    }, reverb: 0.12f, amplifier: new AmplifierPatch
    {
        Drive = 9f, CabinetCutoff = 4800f, Presence = 0.7f, DoubleTracked = true, Level = 0.26f
    });

    /// <summary>Singing overdriven lead guitar.</summary>
    public static readonly InstrumentPreset LeadGuitar = Pluck("Lead guitar", new PluckPatch
    {
        Decay = 9f, Brightness = 0.85f, PickPosition = 0.16f, Body = 0.1f, Gain = 0.5f, ReleaseDecay = 0.12f,
        VibratoDepth = 0.28f, Glide = 0.07f
    }, mono: true, pan: 0.08f, reverb: 0.3f, delay: 0.3f, amplifier: new AmplifierPatch
    {
        Drive = 22f, CabinetCutoff = 5200f, Presence = 0.9f, Tightness = 160f, Level = 0.15f
    });

    /// <summary>Bright, twangy banjo.</summary>
    public static readonly InstrumentPreset Banjo = Pluck("Banjo", new PluckPatch
    {
        Decay = 0.9f, Brightness = 0.92f, PickPosition = 0.1f, Body = 0.5f, BodyFrequency = 400f, Gain = 0.5f
    }, 16, pan: 0.25f, reverb: 0.2f);

    /// <summary>Harpsichord: plucked by quills, bright and short.</summary>
    public static readonly InstrumentPreset Harpsichord = Pluck("Harpsichord", new PluckPatch
    {
        Decay = 1.8f, Brightness = 0.97f, PickPosition = 0.07f, Body = 0.2f, BodyFrequency = 300f, Gain = 0.35f,
        ReleaseDecay = 0.25f
    }, 16, reverb: 0.35f);

    /// <summary>Buzzing sitar.</summary>
    public static readonly InstrumentPreset Sitar = Pluck("Sitar", new PluckPatch
    {
        Decay = 4f, Brightness = 0.96f, PickPosition = 0.05f, Body = 0.5f, BodyFrequency = 620f, Drive = 0.25f,
        CabinetCutoff = 8000f, Gain = 0.45f, VibratoDepth = 0.18f, Glide = 0.12f
    }, mono: true, reverb: 0.4f, delay: 0.15f);

    /// <summary>Fretless lute (oud, medieval lute).</summary>
    public static readonly InstrumentPreset Oud = Pluck("Oud", new PluckPatch
    {
        Decay = 1.8f, Brightness = 0.66f, PickPosition = 0.1f, Body = 0.6f, BodyFrequency = 170f, Gain = 0.65f,
        VibratoDepth = 0.12f, Glide = 0.05f
    }, 8, reverb: 0.3f);

    /// <summary>Japanese koto.</summary>
    public static readonly InstrumentPreset Koto = Pluck("Koto", new PluckPatch
    {
        Decay = 3f, Brightness = 0.9f, PickPosition = 0.12f, Body = 0.35f, BodyFrequency = 420f, Gain = 0.5f,
        VibratoDepth = 0.2f, Glide = 0.09f
    }, reverb: 0.4f, delay: 0.1f);
}
