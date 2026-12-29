// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Archives.Models;

/// <summary>What an opened archive holds.</summary>
/// <param name="ArchivePath">The archive file.</param>
/// <param name="Format">Its format.</param>
/// <param name="Entries">Every file and folder, folders implied by file paths included.</param>
/// <param name="ArchiveSize">Size of the archive file in bytes.</param>
public sealed record ArchiveContents(
    string ArchivePath,
    ArchiveFormat Format,
    IReadOnlyList<ArchiveEntry> Entries,
    long ArchiveSize)
{
    /// <summary>Total uncompressed size of all files.</summary>
    public long TotalSize => Entries.Sum(entry => entry.Size);

    /// <summary>Number of files (folders not counted).</summary>
    public int FileCount => Entries.Count(entry => !entry.IsDirectory);
}
