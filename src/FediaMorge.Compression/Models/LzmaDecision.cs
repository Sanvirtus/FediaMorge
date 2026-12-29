// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Compression.Models;

/// <summary>One step chosen by an LZMA parser.</summary>
/// <param name="Kind">Literal, short repeat, repeat or match.</param>
/// <param name="Length">Bytes covered.</param>
/// <param name="Distance">The zero-based distance of a match, or the index (0–3) of a repeated distance.</param>
internal readonly record struct LzmaDecision(LzmaDecisionKind Kind, int Length, uint Distance);
