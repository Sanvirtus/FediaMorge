// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Compression.Interfaces;

/// <summary>Chooses how the LZMA encoder covers the bytes from a position: literals, repeats or matches.</summary>
internal interface ILzmaParser
{
    /// <summary>
    ///     Adds the decisions for the bytes from <paramref name="position" /> to <paramref name="output" /> (at least one),
    ///     given the encoder's <paramref name="state" /> and latest four distances <paramref name="repeats" />.
    /// </summary>
    void Parse(long position, int state, ReadOnlySpan<uint> repeats, List<LzmaDecision> output);
}
