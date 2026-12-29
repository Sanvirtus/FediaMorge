// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Compression.Models;

/// <summary>One walk of the LZMA match finder's binary tree: what is searched and what was found so far.</summary>
internal struct LzmaTreeSearch(long position, long lowest, int limit, int bestLength, int count)
{
    /// <summary>The position whose bytes are looked up.</summary>
    public readonly long Position => position;

    /// <summary>Candidates before this are outside the dictionary.</summary>
    public readonly long Lowest => lowest;

    /// <summary>Bytes compared at most; a match this long ends the walk.</summary>
    public readonly int Limit => limit;

    /// <summary>Only matches longer than this are recorded.</summary>
    public int BestLength { get; set; } = bestLength;

    /// <summary>How many matches are recorded.</summary>
    public int Count { get; set; } = count;
}
