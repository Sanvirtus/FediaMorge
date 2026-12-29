// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Music.Models.Generation;

/// <summary>
///     One section of a song's form. <see cref="Energy" /> (0–1) drives drum groove density, velocities and filter
///     brightness; the flags add the arrangement tricks that make a track feel produced rather than looped.
/// </summary>
/// <param name="Kind">What the section is.</param>
/// <param name="Bars">Length in bars.</param>
/// <param name="Energy">Intensity from 0 to 1.</param>
/// <param name="Layers">Which tracks play.</param>
/// <param name="Slot">Which progression and theme the section uses.</param>
public sealed record SectionPlan(
    SongSectionKind Kind,
    int Bars,
    float Energy,
    ArrangementLayers Layers,
    SectionSlot Slot = SectionSlot.A)
{
    /// <summary>Drum fill across the last bar, leading into the next section.</summary>
    public bool Fill { get; init; }

    /// <summary>Crash cymbal on the first downbeat.</summary>
    public bool Crash { get; init; }

    /// <summary>
    ///     Noise riser across the whole section, a snare roll in its last bar and a beat of silence before the next
    ///     section: the build-up before a drop.
    /// </summary>
    public bool Riser { get; init; }

    /// <summary>Semitones the whole section is transposed by: the final-chorus key change.</summary>
    public int KeyShift { get; init; }

    /// <summary>
    ///     The lead improvises over the changes instead of playing the section's theme (jazz and blues choruses).
    /// </summary>
    public bool Solo { get; init; }
}
