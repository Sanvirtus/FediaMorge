// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Music.Enums;

/// <summary>How the arpeggio track moves through the chord.</summary>
public enum ArpeggioMode
{
    None,

    Up,

    UpDown,

    /// <summary>A fixed note order, e.g. 0 2 1 3.</summary>
    Pattern,

    /// <summary>Overlapping loops of co-prime lengths (ambient).</summary>
    BellLoops
}
