// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Presentation.Models;

/// <summary>A file or folder in the "Compress" list: its name up front, where it lives underneath.</summary>
/// <param name="FullPath">The full path of the file or folder.</param>
/// <param name="IsFolder">True for a folder.</param>
public sealed record ArchiveSourceItem(string FullPath, bool IsFolder)
{
    public string Name => Path.GetFileName(FullPath.TrimEnd(Path.DirectorySeparatorChar)) is { Length: > 0 } name
        ? name
        : FullPath;

    public string Location => Path.GetDirectoryName(FullPath.TrimEnd(Path.DirectorySeparatorChar)) ?? string.Empty;
}
