// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Subtitles.Helpers.Containers;

/// <summary>An EBML element header.</summary>
/// <param name="Id">Element id including its length marker bits (as written in the Matroska spec).</param>
/// <param name="DataStart">Stream position of the first payload byte.</param>
/// <param name="Size">Payload size in bytes (0 when <paramref name="HasUnknownSize" />).</param>
/// <param name="HasUnknownSize">True for "live" elements whose size field is all ones.</param>
internal readonly record struct EbmlElement(uint Id, long DataStart, long Size, bool HasUnknownSize)
{
    /// <summary>Stream position just after the payload (long.MaxValue for unknown sizes).</summary>
    public long DataEnd => HasUnknownSize ? long.MaxValue : DataStart + Size;
}
