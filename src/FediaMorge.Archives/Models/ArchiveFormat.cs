// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Archives.Models;

/// <summary>An archive format Fedia Morge can open, and maybe create.</summary>
/// <param name="Id">Stable identifier, e.g. "zip" or "tar.gz".</param>
/// <param name="DisplayName">Name shown to the user.</param>
/// <param name="Extensions">File extensions, the one used for new archives first (e.g. ".tar.gz", ".tgz").</param>
/// <param name="CanCreate">Whether new archives can be made in this format.</param>
/// <param name="IsSolid">
///     True when the whole archive is one compressed stream (TAR.GZ, TAR.BR): it compresses better, but every file has
///     to be read from the start and per-file packed sizes are unknown.
/// </param>
public sealed record ArchiveFormat(
    string Id,
    string DisplayName,
    IReadOnlyList<string> Extensions,
    bool CanCreate,
    bool IsSolid)
{
    /// <summary>The extension given to new archives.</summary>
    public string Extension => Extensions[0];

    /// <inheritdoc />
    public override string ToString()
    {
        return DisplayName;
    }
}
