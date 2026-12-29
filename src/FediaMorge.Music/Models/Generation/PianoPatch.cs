// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Music.Models.Generation;

/// <summary>Sound design for the additive piano voice.</summary>
public sealed class PianoPatch
{
    /// <summary>Cents between the strings of a note: 1 is freshly tuned, 14 a saloon upright.</summary>
    public float DetuneCents { get; init; } = 1f;

    /// <summary>
    ///     0–1: how much the upper partials survive at full velocity (felt piano low, bright grand high).
    /// </summary>
    public float Brightness { get; init; } = 0.6f;

    /// <summary>Overall sustain multiplier on the register-dependent decay.</summary>
    public float DecayScale { get; init; } = 1f;

    /// <summary>Level of the felt-hammer thump.</summary>
    public float Hammer { get; init; } = 0.25f;

    /// <summary>Output level.</summary>
    public float Gain { get; init; } = 0.22f;
}
