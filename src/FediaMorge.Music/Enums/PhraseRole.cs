// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Music.Enums;

/// <summary>What one phrase does inside a theme.</summary>
public enum PhraseRole
{
    /// <summary>The hook itself.</summary>
    Statement,

    /// <summary>The hook with a different ending.</summary>
    Restatement,

    /// <summary>The hook moved up or down the scale.</summary>
    Sequence,

    /// <summary>A second idea.</summary>
    Contrast,

    /// <summary>The start of the hook, closed by a long tonic.</summary>
    Cadence,

    /// <summary>Silence: the band answers.</summary>
    Rest
}
