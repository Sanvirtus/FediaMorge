// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Music.Enums;

/// <summary>Which tracks play in a section of a generated song.</summary>
[Flags]
public enum ArrangementLayers
{
    None = 0,
    Drums = 1,
    Bass = 2,
    Chords = 4,
    Pad = 8,
    Lead = 16,
    Arpeggio = 32,
    Texture = 64,

    /// <summary>Every track.</summary>
    All = Drums | Bass | Chords | Pad | Lead | Arpeggio | Texture
}
