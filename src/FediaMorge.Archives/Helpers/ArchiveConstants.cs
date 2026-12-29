// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Archives.Helpers;

/// <summary>Numbers shared by the archive formats.</summary>
public static class ArchiveConstants
{
    /// <summary>Buffer for copying file data (1 MiB).</summary>
    public const int CopyBufferSize = 1 << 20;

    /// <summary>Folder under %TEMP%\FediaMorge where files opened from archives are unpacked.</summary>
    public const string ViewingFolderName = "Archives";
}
