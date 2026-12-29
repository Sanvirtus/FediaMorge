// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Music.Models.Generation;

namespace FediaMorge.Music.Helpers.Generation.Composition;

/// <summary>Everything a generator needs to write one bar.</summary>
public sealed class BarContext
{
    /// <summary>Bar number in the song.</summary>
    public required int Bar { get; init; }

    /// <summary>Bar number within its section.</summary>
    public required int BarInSection { get; init; }

    /// <summary>The section the bar belongs to.</summary>
    public required PlacedSection Section { get; init; }

    /// <summary>The following section, or null in the last one.</summary>
    public required PlacedSection? Next { get; init; }

    /// <summary>The harmony of the section.</summary>
    public required Progression Progression { get; init; }

    /// <summary>Ticks per bar.</summary>
    public required int BarTicks { get; init; }

    /// <summary>True in the section's last bar.</summary>
    public bool IsLastBar => BarInSection == Section.Plan.Bars - 1;

    /// <summary>The section's energy (0–1).</summary>
    public float Energy => Section.Plan.Energy;

    /// <summary>Ticks from the section start to this bar.</summary>
    public int SectionTick => BarInSection * BarTicks;

    /// <summary>The chord at a tick within this bar.</summary>
    public ChordSpan ChordAt(int tickInBar)
    {
        return Progression.At(SectionTick + tickInBar);
    }
}
