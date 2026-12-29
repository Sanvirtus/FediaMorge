// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Music.Models.Generation;

namespace FediaMorge.Music.Helpers.Generation.Styles;

/// <summary>Shorthand for writing song forms in the style tables.</summary>
public static class StyleSections
{
    /// <summary>One section of a form.</summary>
    public static SectionPlan Section(SongSectionKind kind, int bars, float energy, ArrangementLayers layers,
        SectionSlot slot = SectionSlot.A)
    {
        return new SectionPlan(kind, bars, energy, layers, slot);
    }
}
