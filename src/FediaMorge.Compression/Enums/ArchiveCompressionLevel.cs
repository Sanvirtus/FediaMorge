// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Compression.Enums;

/// <summary>How hard an archive is compressed: faster and bigger, or slower and smaller.</summary>
public enum ArchiveCompressionLevel
{
    /// <summary>No compression at all: files are only packed together.</summary>
    Store,

    /// <summary>The fastest compression.</summary>
    Fastest,

    /// <summary>A good balance of speed and size.</summary>
    Normal,

    /// <summary>Small archives, slower.</summary>
    Maximum,

    /// <summary>The smallest archive the format can make, however long it takes.</summary>
    Ultra
}
