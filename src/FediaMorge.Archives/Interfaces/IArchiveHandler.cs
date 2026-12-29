// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Archives.Helpers;

namespace FediaMorge.Archives.Interfaces;

/// <summary>Reads (and maybe writes) one archive format. The methods block; callers run them off the UI thread.</summary>
public interface IArchiveHandler
{
    /// <summary>The format handled.</summary>
    ArchiveFormat Format { get; }

    /// <summary>Every entry stored in the archive, in archive order.</summary>
    IReadOnlyList<ArchiveEntry> List(string archivePath, CancellationToken cancellationToken);

    /// <summary>
    ///     Unpacks the entries <paramref name="include" /> accepts into <paramref name="target" />, keeping their
    ///     folder structure.
    /// </summary>
    void Extract(string archivePath, Func<ArchiveEntry, bool> include, ExtractionTarget target,
        ArchiveProgress progress, CancellationToken cancellationToken);

    /// <summary>Writes a new archive with <paramref name="files" /> (only when <see cref="ArchiveFormat.CanCreate" />).</summary>
    void Create(string outputPath, IReadOnlyList<ArchiveSourceFile> files, ArchiveCompressionLevel level,
        ArchiveProgress progress,
        CancellationToken cancellationToken);
}
