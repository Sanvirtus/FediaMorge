// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Music.Models.Generation;

/// <summary>
///     Where and how a held chord is written: the note list, the bar, the length in ticks and the velocity.
/// </summary>
/// <param name="Output">The notes the chord is appended to.</param>
/// <param name="Bar">The bar it starts on.</param>
/// <param name="HoldTicks">How long every voice is held.</param>
/// <param name="Velocity">Loudness, 0 to 1.</param>
public sealed record ChordVoicing(List<ScheduledNote> Output, int Bar, double HoldTicks, float Velocity);
