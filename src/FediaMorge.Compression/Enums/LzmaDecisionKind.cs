// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Compression.Enums;

/// <summary>What the LZMA encoder writes at a position.</summary>
internal enum LzmaDecisionKind
{
    /// <summary>One byte as it is.</summary>
    Literal,

    /// <summary>One byte copied from the latest distance.</summary>
    ShortRepeat,

    /// <summary>A match at one of the four latest distances.</summary>
    Repeat,

    /// <summary>A match at a new distance.</summary>
    Match
}
