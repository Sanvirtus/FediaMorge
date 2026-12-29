// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Archives.Models;

/// <summary>
///     A 7z "folder": a chain of coders that turns one or more packed streams into one unpacked stream, which holds
///     the data of one or more files back to back (a solid block).
/// </summary>
internal sealed class SevenZipFolder
{
    public required IReadOnlyList<SevenZipCoder> Coders { get; init; }

    public required IReadOnlyList<SevenZipBindPair> BindPairs { get; init; }

    /// <summary>Folder-wide input stream indexes fed from packed streams, in packed stream order.</summary>
    public required IReadOnlyList<int> PackedStreams { get; init; }

    /// <summary>The size of every coder output, in folder-wide output order.</summary>
    public long[] UnpackSizes { get; set; } = [];

    public uint? UnpackCrc { get; set; }

    /// <summary>Index of the first packed stream of this folder in the archive's packed stream list.</summary>
    public int FirstPackedStream { get; set; }

    /// <summary>The output no bind pair consumes: the folder's result.</summary>
    public int MainOutStream =>
        Enumerable.Range(0, UnpackSizes.Length).First(index => BindPairs.All(pair => pair.OutIndex != index));

    public long UnpackSize => UnpackSizes[MainOutStream];
}
