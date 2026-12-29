// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Music.Enums;

/// <summary>How a song stops after its last section.</summary>
public enum EndingKind
{
    /// <summary>The band lands on the tonic chord and lets it ring.</summary>
    Ring,

    /// <summary>Two short hits, dominant and tonic, cut dead together.</summary>
    Stinger,

    /// <summary>One last kick and stab, left to its echoes.</summary>
    Echo
}
