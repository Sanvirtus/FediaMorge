// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Music.Models.Generation;

/// <summary>
///     One chord's stretch of time inside a looping progression, with everything the generators need about it
///     precomputed.
/// </summary>
public sealed class ChordSpan
{
    /// <summary>The chord.</summary>
    public required Chord Chord { get; init; }

    /// <summary>Start, in ticks from the progression's first bar.</summary>
    public required int Start { get; init; }

    /// <summary>Length in ticks.</summary>
    public required int Length { get; init; }

    /// <summary>Pitch classes (relative to the tonic) melodies may use over this chord.</summary>
    public required int[] Scale { get; init; }

    /// <summary>The chord's own pitch classes relative to the tonic.</summary>
    public required int[] ChordTones { get; init; }

    /// <summary>Voice-led comp voicing (absolute MIDI), filled in once the whole loop is known.</summary>
    public int[] Voicing { get; set; } = [];

    /// <summary>The tick just after the chord.</summary>
    public int End => Start + Length;
}
