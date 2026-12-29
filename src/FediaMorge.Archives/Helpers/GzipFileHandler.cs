// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Buffers.Binary;
using System.IO.Compression;

namespace FediaMorge.Archives.Helpers;

/// <summary>
///     A single gzip-compressed file ("report.pdf.gz"): it holds one file, named after the archive without ".gz".
///     Read only; several files are packed as TAR.GZ instead.
/// </summary>
public sealed class GzipFileHandler : IArchiveHandler
{
    private const int SizeTrailerBytes = 4; // gzip ends with the original size modulo 2³² (RFC 1952, ISIZE)

    /// <inheritdoc />
    public ArchiveFormat Format { get; } = new("gz", "GZIP", [".gz"], false, true);

    /// <inheritdoc />
    public IReadOnlyList<ArchiveEntry> List(string archivePath, CancellationToken cancellationToken)
    {
        var info = new FileInfo(archivePath);
        return
            [new ArchiveEntry(InnerName(archivePath), ReadSize(archivePath), info.Length, info.LastWriteTime, false)];
    }

    /// <inheritdoc />
    public void Extract(string archivePath, Func<ArchiveEntry, bool> include, ExtractionTarget target,
        ArchiveProgress progress,
        CancellationToken cancellationToken)
    {
        var entry = List(archivePath, cancellationToken)[0];
        if (!include(entry)) return;
        using var input = new GZipStream(File.OpenRead(archivePath), CompressionMode.Decompress);
        target.WriteFile(entry.Path, null, output => progress.Copy(input, output, cancellationToken));
    }

    /// <inheritdoc />
    public void Create(string outputPath, IReadOnlyList<ArchiveSourceFile> files, ArchiveCompressionLevel level,
        ArchiveProgress progress,
        CancellationToken cancellationToken)
    {
        throw new NotSupportedException("GZIP holds a single file; use TAR.GZ to pack several.");
    }

    private static string InnerName(string archivePath)
    {
        var name = Path.GetFileNameWithoutExtension(archivePath);
        return string.IsNullOrEmpty(name) ? "data" : name;
    }

    private static long ReadSize(string archivePath)
    {
        using var file = File.OpenRead(archivePath);
        if (file.Length < SizeTrailerBytes) return 0;
        Span<byte> trailer = stackalloc byte[SizeTrailerBytes];
        file.Seek(-SizeTrailerBytes, SeekOrigin.End);
        file.ReadExactly(trailer);
        return BinaryPrimitives.ReadUInt32LittleEndian(trailer);
    }
}
