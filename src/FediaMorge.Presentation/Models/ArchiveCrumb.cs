// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Presentation.Models;

/// <summary>One step of the archive browser's path bar: the archive itself, then each folder.</summary>
/// <param name="Name">Text shown.</param>
/// <param name="FolderPath">Folder inside the archive ("" for the archive's top level).</param>
public sealed record ArchiveCrumb(string Name, string FolderPath)
{
    /// <inheritdoc />
    public override string ToString()
    {
        return Name;
    }
}
