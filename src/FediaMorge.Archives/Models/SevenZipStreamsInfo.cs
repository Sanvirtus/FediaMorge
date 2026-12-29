// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Archives.Models;

/// <summary>Where the packed streams of a 7z archive are, how they decode, and how folders split into files.</summary>
internal sealed class SevenZipStreamsInfo
{
    /// <summary>Offset of the first packed stream after the 32-byte signature header.</summary>
    public long PackPosition { get; set; }

    public long[] PackSizes { get; set; } = [];

    public IReadOnlyList<SevenZipFolder> Folders { get; set; } = [];

    /// <summary>How many files each folder holds.</summary>
    public int[] StreamsPerFolder { get; set; } = [];

    /// <summary>Sizes of every file stream, folder after folder.</summary>
    public List<long> StreamSizes { get; } = [];

    /// <summary>CRCs of every file stream (null when the archive has none).</summary>
    public List<uint?> StreamCrcs { get; } = [];
}
