// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Music.Models.Generation;

/// <summary>
///     Tuning and character of one drum kit. Defaults are a punchy 909-style electronic kit; each style overrides what
///     makes its kit recognizable (a dusty lo-fi kick, a long 808 boom, a long gated 80s snare, soft jazz brushes…).
/// </summary>
public sealed record DrumKit
{
    /// <summary>A real kit in a room: skins with uneven ringing modes instead of pitched synthesizer tones.</summary>
    public bool Acoustic { get; init; }

    /// <summary>
    ///     Noise in the hats and ride against their metallic tones: 0.15 is a drum machine, 1 real bronze.
    /// </summary>
    public float CymbalNoise { get; init; } = 0.15f;

    /// <summary>Kick pitch at the strike, hertz.</summary>
    public float KickStartFrequency { get; init; } = 160f;

    /// <summary>Kick pitch it settles to, hertz.</summary>
    public float KickEndFrequency { get; init; } = 48f;

    /// <summary>Time constant of the kick's pitch drop, seconds.</summary>
    public float KickPitchDecay { get; init; } = 0.045f;

    /// <summary>Kick body decay, seconds (an 808 boom is well over a second).</summary>
    public float KickDecay { get; init; } = 0.45f;

    /// <summary>Level of the beater click.</summary>
    public float KickClick { get; init; } = 0.25f;

    /// <summary>Kick saturation.</summary>
    public float KickDrive { get; init; } = 0.3f;

    /// <summary>Kick level.</summary>
    public float KickGain { get; init; } = 1f;

    /// <summary>Snare shell tone, hertz.</summary>
    public float SnareToneFrequency { get; init; } = 185f;

    /// <summary>Snare shell decay, seconds.</summary>
    public float SnareToneDecay { get; init; } = 0.12f;

    /// <summary>Snare wire decay, seconds.</summary>
    public float SnareNoiseDecay { get; init; } = 0.22f;

    /// <summary>High-pass on the snare wires, hertz.</summary>
    public float SnareNoiseHighpass { get; init; } = 1400f;

    /// <summary>Wires versus shell balance.</summary>
    public float SnareNoiseMix { get; init; } = 0.75f;

    /// <summary>Snare level.</summary>
    public float SnareGain { get; init; } = 0.7f;

    /// <summary>Soft swishy brush instead of a stick: no tone, slow-attack noise.</summary>
    public bool Brushes { get; init; }

    /// <summary>Clap tail decay, seconds.</summary>
    public float ClapDecay { get; init; } = 0.2f;

    /// <summary>Clap level.</summary>
    public float ClapGain { get; init; } = 0.6f;

    /// <summary>Pitch multiplier of the metallic cymbal cluster.</summary>
    public float HatTune { get; init; } = 1f;

    /// <summary>Closed hi-hat decay, seconds.</summary>
    public float ClosedHatDecay { get; init; } = 0.05f;

    /// <summary>Open hi-hat decay, seconds.</summary>
    public float OpenHatDecay { get; init; } = 0.35f;

    /// <summary>Hi-hat level.</summary>
    public float HatGain { get; init; } = 0.32f;

    /// <summary>Ride decay, seconds.</summary>
    public float RideDecay { get; init; } = 1.3f;

    /// <summary>Ride level.</summary>
    public float RideGain { get; init; } = 0.22f;

    /// <summary>Crash decay, seconds.</summary>
    public float CrashDecay { get; init; } = 2f;

    /// <summary>Crash level.</summary>
    public float CrashGain { get; init; } = 0.35f;

    /// <summary>Tom decay, seconds.</summary>
    public float TomDecay { get; init; } = 0.35f;

    /// <summary>Level of toms, rim and the hand percussion.</summary>
    public float PercussionGain { get; init; } = 0.4f;

    /// <summary>Pitch multiplier of the hand drums (congas, bongos, darbuka).</summary>
    public float HandDrumTune { get; init; } = 1f;
}
