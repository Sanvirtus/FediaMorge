// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Music.Models.Generation;

/// <summary>A section placed in a song: where it starts and how many earlier sections shared its slot.</summary>
/// <param name="Plan">What the section is.</param>
/// <param name="StartBar">First bar of the section.</param>
/// <param name="Occurrence">How many earlier sections used the same slot.</param>
/// <param name="Index">Position in the song's form.</param>
public sealed record PlacedSection(SectionPlan Plan, int StartBar, int Occurrence, int Index);
