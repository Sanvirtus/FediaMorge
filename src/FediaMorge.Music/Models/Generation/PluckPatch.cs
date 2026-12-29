// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Music.Models.Generation;

/// <summary>Sound design for the plucked-string voice.</summary>
public sealed class PluckPatch
{
    /// <summary>Seconds for a middle-register note to ring down 60 dB while held.</summary>
    public float Decay { get; init; } = 2.5f;

    /// <summary>
    ///     0–1: excitation brightness and how slowly the loop filter dulls the tone (nylon low, steel high).
    /// </summary>
    public float Brightness { get; init; } = 0.7f;

    /// <summary>
    ///     Pluck point along the string (0–0.5): near the bridge is thin and twangy, near the middle round and
    ///     hollow.
    /// </summary>
    public float PickPosition { get; init; } = 0.15f;

    /// <summary>Wooden body resonance mix.</summary>
    public float Body { get; init; } = 0.3f;

    /// <summary>Centre of the body resonance, hertz.</summary>
    public float BodyFrequency { get; init; } = 180f;

    /// <summary>Ring-down after the gate closes (fingers muting the string), seconds.</summary>
    public float ReleaseDecay { get; init; } = 0.12f;

    /// <summary>Seconds a slid note takes to glide from the previous pitch (bends, slides).</summary>
    public float Glide { get; init; } = 0.06f;

    /// <summary>Vibrato depth in semitones; the finger starts it once the note has settled.</summary>
    public float VibratoDepth { get; init; }

    /// <summary>Overdrive of the single string (0 = clean); whole guitars use an amplifier instead.</summary>
    public float Drive { get; init; }

    /// <summary>Low-pass after the overdrive, hertz; used only when <see cref="Drive" /> is above zero.</summary>
    public float CabinetCutoff { get; init; } = 4200f;

    /// <summary>Output level.</summary>
    public float Gain { get; init; } = 0.5f;
}
