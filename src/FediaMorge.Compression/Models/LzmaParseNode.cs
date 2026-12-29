// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Compression.Models;

/// <summary>
///     One position in the optimal parser's search: the cheapest known way to reach it (price, previous position and
///     the step taken) and the encoder state that path leaves behind.
/// </summary>
internal struct LzmaParseNode
{
    public int Price { get; set; }

    public int Previous { get; set; }

    public LzmaDecisionKind Kind { get; set; }

    public int Length { get; set; }

    /// <summary>Match distance, or repeat index.</summary>
    public uint Distance { get; set; }

    public int State { get; set; }

    public uint Repeat0 { get; set; }

    public uint Repeat1 { get; set; }

    public uint Repeat2 { get; set; }

    public uint Repeat3 { get; set; }
}
