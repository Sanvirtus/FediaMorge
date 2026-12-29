// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Archives.Models;

/// <summary>A file or folder on disk and the path it gets inside a new archive.</summary>
/// <param name="FullPath">Where it is on disk.</param>
/// <param name="EntryPath">Its path inside the archive, with forward slashes.</param>
/// <param name="IsDirectory">True for folders (packed as empty entries so empty folders survive).</param>
/// <param name="Size">File size in bytes (0 for folders).</param>
/// <param name="Modified">Last change time.</param>
public sealed record ArchiveSourceFile(
    string FullPath,
    string EntryPath,
    bool IsDirectory,
    long Size,
    DateTimeOffset Modified);
