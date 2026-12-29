// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Archives.Models;

/// <summary>A file or folder listed in a 7z archive.</summary>
internal sealed class SevenZipItem
{
    public string Name { get; set; } = string.Empty;

    /// <summary>False for folders and empty files.</summary>
    public bool HasStream { get; set; } = true;

    public bool IsDirectory { get; set; }

    /// <summary>Marks a deletion in an update archive; never extracted.</summary>
    public bool IsAnti { get; set; }

    public long Size { get; set; }

    public uint? Crc { get; set; }

    public DateTimeOffset? Modified { get; set; }

    /// <summary>The folder holding the data, or −1.</summary>
    public int FolderIndex { get; set; } = -1;
}
