// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.IO.Compression;

namespace FediaMorge.Archives.Helpers;

/// <summary>ZIP archives, read and written with the ZIP support built into .NET (Deflate compression).</summary>
public sealed class ZipArchiveHandler : IArchiveHandler
{
    private const char Separator = '/';
    private static readonly DateTimeOffset EarliestZipDate = new(1980, 1, 1, 0, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset LatestZipDate = new(2107, 12, 31, 0, 0, 0, TimeSpan.Zero);

    /// <inheritdoc />
    public ArchiveFormat Format { get; } = new("zip", "ZIP", [".zip"], true, false);

    /// <inheritdoc />
    public IReadOnlyList<ArchiveEntry> List(string archivePath, CancellationToken cancellationToken)
    {
        using var archive = ZipFile.OpenRead(archivePath);
        return archive.Entries.Select(entry => new ArchiveEntry(ArchivePaths.Normalize(entry.FullName), entry.Length,
                entry.CompressedLength, entry.LastWriteTime, entry.FullName.EndsWith(Separator)))
            .ToList();
    }

    /// <inheritdoc />
    public void Extract(string archivePath, Func<ArchiveEntry, bool> include, ExtractionTarget target,
        ArchiveProgress progress,
        CancellationToken cancellationToken)
    {
        using var archive = ZipFile.OpenRead(archivePath);
        foreach (var zipEntry in archive.Entries)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var isDirectory = zipEntry.FullName.EndsWith(Separator);
            var entry = new ArchiveEntry(ArchivePaths.Normalize(zipEntry.FullName), zipEntry.Length,
                zipEntry.CompressedLength,
                zipEntry.LastWriteTime, isDirectory);
            if (entry.Path.Length == 0 || !include(entry)) continue;

            if (isDirectory)
            {
                target.CreateFolder(entry.Path);
                continue;
            }

            var isWritten = target.WriteFile(entry.Path, zipEntry.LastWriteTime, output =>
            {
                using var input = zipEntry.Open();
                progress.Copy(input, output, cancellationToken);
            });
            if (!isWritten) progress.Add(entry.Size);
        }
    }

    /// <inheritdoc />
    public void Create(string outputPath, IReadOnlyList<ArchiveSourceFile> files, ArchiveCompressionLevel level,
        ArchiveProgress progress,
        CancellationToken cancellationToken)
    {
        var compression = ToCompressionLevel(level);
        using var stream = File.Create(outputPath);
        using var archive = new ZipArchive(stream, ZipArchiveMode.Create);
        foreach (var file in files)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var entry = archive.CreateEntry(file.IsDirectory ? file.EntryPath + Separator : file.EntryPath,
                compression);
            entry.LastWriteTime = ClampToZipDates(file.Modified);
            if (file.IsDirectory) continue;
            using var input = File.OpenRead(file.FullPath);
            using var output = entry.Open();
            progress.Copy(input, output, cancellationToken);
        }
    }

    /// <summary>ZIP stores DOS dates, which only cover 1980–2107.</summary>
    private static DateTimeOffset ClampToZipDates(DateTimeOffset modified)
    {
        return modified < EarliestZipDate ? EarliestZipDate : modified > LatestZipDate ? LatestZipDate : modified;
    }

    /// <summary>Deflate has three settings; "maximum" and "ultra" both use its smallest.</summary>
    internal static CompressionLevel ToCompressionLevel(ArchiveCompressionLevel level)
    {
        return level switch
        {
            ArchiveCompressionLevel.Store => CompressionLevel.NoCompression,
            ArchiveCompressionLevel.Fastest => CompressionLevel.Fastest,
            ArchiveCompressionLevel.Normal => CompressionLevel.Optimal,
            _ => CompressionLevel.SmallestSize
        };
    }
}
