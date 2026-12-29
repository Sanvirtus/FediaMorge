// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Archives.Models;

/// <summary>What to pack into a new archive, and how.</summary>
public sealed record ArchiveCreateOptions
{
    /// <summary>Files and folders to pack; a folder is packed with its name and everything inside it.</summary>
    public required IReadOnlyList<string> Sources { get; init; }

    /// <summary>The archive to write (replaced if it exists).</summary>
    public required string OutputPath { get; init; }

    /// <summary>The archive format.</summary>
    public required ArchiveFormat Format { get; init; }

    /// <summary>How hard to compress.</summary>
    public ArchiveCompressionLevel Level { get; init; } = ArchiveCompressionLevel.Normal;
}
