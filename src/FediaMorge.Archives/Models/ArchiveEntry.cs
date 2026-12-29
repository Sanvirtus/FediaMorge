// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Archives.Models;

/// <summary>One file or folder inside an archive.</summary>
/// <param name="Path">Path inside the archive with forward slashes and no trailing slash, e.g. "photos/cat.jpg".</param>
/// <param name="Size">Uncompressed size in bytes (0 for folders).</param>
/// <param name="PackedSize">Compressed size in bytes, or null when the format does not keep it per file.</param>
/// <param name="Modified">Last change time, when the archive records it.</param>
/// <param name="IsDirectory">True for folders.</param>
public sealed record ArchiveEntry(string Path, long Size, long? PackedSize, DateTimeOffset? Modified, bool IsDirectory)
{
    /// <summary>The last part of <see cref="Path" />.</summary>
    public string Name => Path[(Path.LastIndexOf('/') + 1)..];
}
