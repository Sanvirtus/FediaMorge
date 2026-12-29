// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Music.Models.Generation;

namespace FediaMorge.Music.Helpers.Generation.Instruments;

/// <summary>Per-style drum kit tunings: what makes a backbeat sound like that genre.</summary>
public static class DrumKits
{
    /// <summary>Punchy 909-style four-on-the-floor kit.</summary>
    public static readonly DrumKit Techno = new()
    {
        KickStartFrequency = 170, KickEndFrequency = 46, KickDecay = 0.42f, KickClick = 0.35f, KickDrive = 0.45f,
        SnareNoiseDecay = 0.18f, ClapDecay = 0.25f, ClosedHatDecay = 0.04f, OpenHatDecay = 0.28f
    };

    /// <summary>Rounder house kit with a roomy clap and a sizzling open hat.</summary>
    public static readonly DrumKit House = new()
    {
        KickStartFrequency = 150, KickEndFrequency = 50, KickDecay = 0.38f, KickClick = 0.3f, KickDrive = 0.35f,
        ClapDecay = 0.3f, ClapGain = 0.65f, ClosedHatDecay = 0.045f, OpenHatDecay = 0.22f, HatGain = 0.3f,
        PercussionGain = 0.38f
    };

    /// <summary>Dusty boom-bap: round soft kick, crunchy snare, quiet hats.</summary>
    public static readonly DrumKit LoFi = new()
    {
        Acoustic = true, CymbalNoise = 0.45f, KickEndFrequency = 50, KickDecay = 0.4f, KickClick = 0.1f,
        KickDrive = 0.2f, SnareToneFrequency = 200, SnareNoiseDecay = 0.17f, SnareNoiseHighpass = 1800,
        SnareNoiseMix = 0.65f, SnareGain = 0.6f, HatGain = 0.22f, ClosedHatDecay = 0.04f, HatTune = 0.9f
    };

    /// <summary>Trap: long distorted 808 boom, snappy clap, crisp fast hats.</summary>
    public static readonly DrumKit Trap = new()
    {
        KickStartFrequency = 140, KickEndFrequency = 42, KickPitchDecay = 0.06f, KickDecay = 1.4f, KickClick = 0.15f,
        KickDrive = 0.5f, KickGain = 1.05f, SnareToneFrequency = 210, SnareNoiseDecay = 0.14f, ClapDecay = 0.22f,
        ClapGain = 0.7f, ClosedHatDecay = 0.03f, HatGain = 0.26f, HatTune = 1.1f, OpenHatDecay = 0.25f
    };

    /// <summary>Dembow: a round kick on every beat under a high, dry, timbale-like snare.</summary>
    public static readonly DrumKit Dembow = new()
    {
        KickStartFrequency = 140, KickEndFrequency = 46, KickPitchDecay = 0.05f, KickDecay = 0.4f, KickClick = 0.15f,
        KickDrive = 0.5f, KickGain = 1.05f, SnareToneFrequency = 260, SnareNoiseMix = 0.45f, SnareNoiseDecay = 0.09f,
        SnareGain = 0.6f, ClosedHatDecay = 0.03f, HatGain = 0.12f, HatTune = 1.1f, OpenHatDecay = 0.2f
    };

    /// <summary>Two-step garage: a short, knocking kick, a tight clap and clipped, shuffling hats.</summary>
    public static readonly DrumKit Garage = new()
    {
        KickStartFrequency = 150, KickEndFrequency = 50, KickDecay = 0.24f, KickClick = 0.2f, KickDrive = 0.35f,
        SnareToneFrequency = 240, SnareNoiseDecay = 0.1f, ClapDecay = 0.2f, ClapGain = 0.5f, ClosedHatDecay = 0.03f,
        OpenHatDecay = 0.12f, HatGain = 0.2f, PercussionGain = 0.38f
    };

    /// <summary>80s gated sound: a long bright snare that the big reverb turns into the classic gated whack.</summary>
    public static readonly DrumKit Retro = new()
    {
        CymbalNoise = 0.4f, KickStartFrequency = 140, KickEndFrequency = 52, KickDecay = 0.35f, KickClick = 0.2f,
        SnareToneFrequency = 175, SnareNoiseDecay = 0.3f, SnareToneDecay = 0.15f, SnareGain = 0.75f, HatGain = 0.25f,
        TomDecay = 0.5f, CrashDecay = 2.4f
    };

    /// <summary>Tight, crisp breakbeat kit for drum and bass and UK garage.</summary>
    public static readonly DrumKit Breakbeat = new()
    {
        CymbalNoise = 0.45f, KickStartFrequency = 150, KickEndFrequency = 50, KickDecay = 0.3f, KickClick = 0.3f,
        SnareToneFrequency = 210, SnareNoiseDecay = 0.16f, SnareNoiseHighpass = 1600, SnareGain = 0.72f,
        ClosedHatDecay = 0.035f, HatGain = 0.26f, RideDecay = 1f
    };

    /// <summary>Live rock kit: a punchy kick, a fat snare, washy crashes.</summary>
    public static readonly DrumKit Rock = new()
    {
        Acoustic = true, CymbalNoise = 0.75f, KickEndFrequency = 55, KickDecay = 0.35f, KickClick = 0.35f,
        KickDrive = 0.35f, SnareToneFrequency = 195, SnareNoiseDecay = 0.25f, SnareGain = 0.8f, HatGain = 0.3f,
        ClosedHatDecay = 0.06f, CrashDecay = 2.5f, CrashGain = 0.4f, TomDecay = 0.45f, PercussionGain = 0.45f
    };

    /// <summary>Metal: clicky tight kick for double bass, a cracking snare.</summary>
    public static readonly DrumKit Metal = new()
    {
        Acoustic = true, CymbalNoise = 0.7f, KickEndFrequency = 52, KickDecay = 0.25f, KickClick = 0.55f,
        KickDrive = 0.5f, KickGain = 1.05f, SnareToneFrequency = 220, SnareNoiseDecay = 0.18f, SnareGain = 0.78f,
        HatGain = 0.28f, CrashDecay = 2.2f, CrashGain = 0.38f, TomDecay = 0.4f, PercussionGain = 0.45f
    };

    /// <summary>Soft acoustic kit with brushes: jazz and slow blues.</summary>
    public static readonly DrumKit Brushes = new()
    {
        Acoustic = true, CymbalNoise = 0.9f, KickEndFrequency = 55, KickDecay = 0.3f, KickClick = 0.05f,
        KickDrive = 0.05f, KickGain = 0.9f, Brushes = true, SnareNoiseDecay = 0.25f, SnareGain = 0.75f,
        HatGain = 0.32f, ClosedHatDecay = 0.06f, RideDecay = 1.6f, RideGain = 0.34f, HatTune = 0.85f
    };

    /// <summary>Warm acoustic kit for reggae and ska: cross-stick rim, deep kick.</summary>
    public static readonly DrumKit Reggae = new()
    {
        Acoustic = true, CymbalNoise = 0.7f, KickEndFrequency = 50, KickDecay = 0.4f, KickClick = 0.12f,
        KickDrive = 0.15f, SnareToneFrequency = 230, SnareNoiseDecay = 0.15f, HatGain = 0.24f, ClosedHatDecay = 0.05f,
        PercussionGain = 0.5f
    };

    /// <summary>Latin and afro percussion: congas, bongos, cowbell, clave up front, a light kick.</summary>
    public static readonly DrumKit Latin = new()
    {
        Acoustic = true, CymbalNoise = 0.8f, KickEndFrequency = 55, KickDecay = 0.3f, KickClick = 0.08f,
        KickGain = 0.75f, SnareToneFrequency = 240, SnareNoiseDecay = 0.14f, SnareGain = 0.55f, HatGain = 0.2f,
        ClapDecay = 0.07f, ClapGain = 0.35f, PercussionGain = 0.5f
    };

    /// <summary>Hand percussion for folk and middle-eastern music: frame drum, darbuka, tambourine.</summary>
    public static readonly DrumKit Folk = new()
    {
        Acoustic = true, CymbalNoise = 0.8f, KickEndFrequency = 60, KickDecay = 0.3f, KickClick = 0.05f,
        KickGain = 0.6f, TomDecay = 0.25f, PercussionGain = 0.26f, HatGain = 0.14f, HandDrumTune = 0.95f
    };

    /// <summary>Cinematic: taiko, deep toms, timpani, big crashes, marching snare.</summary>
    public static readonly DrumKit Epic = new()
    {
        Acoustic = true, CymbalNoise = 0.8f, KickEndFrequency = 40, KickDecay = 0.6f, KickClick = 0.1f,
        SnareToneFrequency = 220, SnareNoiseDecay = 0.2f, SnareGain = 0.55f, TomDecay = 0.6f, PercussionGain = 0.28f,
        CrashDecay = 3f, CrashGain = 0.4f
    };

    /// <summary>8-bit console noise channel: clicky kick, white-noise snare and hats.</summary>
    public static readonly DrumKit Chip = new()
    {
        KickStartFrequency = 220, KickEndFrequency = 45, KickPitchDecay = 0.02f, KickDecay = 0.18f, KickClick = 0.4f,
        KickDrive = 0.8f, SnareToneFrequency = 240, SnareNoiseDecay = 0.1f, SnareNoiseMix = 0.95f,
        SnareNoiseHighpass = 2500, HatTune = 1.6f, ClosedHatDecay = 0.02f, OpenHatDecay = 0.12f, HatGain = 0.22f,
        CrashDecay = 0.8f
    };

    /// <summary>70s studio funk and disco: dry, damped and up front.</summary>
    public static readonly DrumKit Studio = new()
    {
        Acoustic = true, CymbalNoise = 0.85f, KickEndFrequency = 58, KickDecay = 0.2f, KickClick = 0.3f,
        KickDrive = 0.25f, SnareToneFrequency = 205, SnareToneDecay = 0.09f, SnareNoiseDecay = 0.14f,
        SnareNoiseHighpass = 1500, SnareNoiseMix = 0.65f, SnareGain = 0.75f, ClosedHatDecay = 0.045f, HatGain = 0.3f,
        OpenHatDecay = 0.26f, TomDecay = 0.25f, PercussionGain = 0.42f, ClapDecay = 0.16f
    };

    /// <summary>A jazz drummer with sticks: open toms, feathered kick, singing ride.</summary>
    public static readonly DrumKit Swing = new()
    {
        Acoustic = true, CymbalNoise = 0.9f, KickEndFrequency = 60, KickDecay = 0.25f, KickClick = 0.08f,
        KickDrive = 0.05f, KickGain = 0.4f, SnareToneFrequency = 230, SnareNoiseDecay = 0.16f, SnareGain = 0.38f,
        HatGain = 0.16f, ClosedHatDecay = 0.05f, RideDecay = 1.1f, RideGain = 0.22f, HatTune = 0.9f, TomDecay = 0.4f,
        PercussionGain = 0.4f
    };

    /// <summary>The distorted, pitched kick of hard dance.</summary>
    public static readonly DrumKit Hard = new()
    {
        KickStartFrequency = 340, KickEndFrequency = 49, KickPitchDecay = 0.05f, KickDecay = 0.62f, KickClick = 0.5f,
        KickDrive = 3.2f, KickGain = 0.95f, ClapDecay = 0.24f, SnareNoiseDecay = 0.2f, OpenHatDecay = 0.2f,
        HatGain = 0.26f
    };

    /// <summary>Overdriven Memphis tape 808s.</summary>
    public static readonly DrumKit Memphis = new()
    {
        KickStartFrequency = 190, KickEndFrequency = 46, KickPitchDecay = 0.05f, KickDecay = 0.5f, KickClick = 0.35f,
        KickDrive = 1.8f, ClapDecay = 0.2f, ClapGain = 0.75f, SnareNoiseDecay = 0.16f, ClosedHatDecay = 0.03f,
        HatGain = 0.32f, OpenHatDecay = 0.18f, PercussionGain = 0.4f
    };
}
