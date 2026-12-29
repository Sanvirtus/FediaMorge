// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Formats.Tar;
using System.IO.Compression;

namespace FediaMorge.Archives.Helpers;

/// <summary>
///     TAR archives, plain or compressed as a whole with gzip or Brotli, using the TAR support built into .NET.
///     Written in the PAX format, so long names, big files and Unicode survive.
/// </summary>
public sealed class TarArchiveHandler(ArchiveFormat format, StreamCompression compression) : IArchiveHandler
{
    /// <inheritdoc />
    public ArchiveFormat Format => format;

    /// <inheritdoc />
    public IReadOnlyList<ArchiveEntry> List(string archivePath, CancellationToken cancellationToken)
    {
        var entries = new List<ArchiveEntry>();
        using var stream = OpenRead(archivePath);
        using var reader = new TarReader(stream);
        while (reader.GetNextEntry() is { } tarEntry)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (ToEntry(tarEntry) is { } entry) entries.Add(entry);
        }

        return entries;
    }

    /// <inheritdoc />
    public void Extract(string archivePath, Func<ArchiveEntry, bool> include, ExtractionTarget target,
        ArchiveProgress progress,
        CancellationToken cancellationToken)
    {
        using var stream = OpenRead(archivePath);
        using var reader = new TarReader(stream);
        while (reader.GetNextEntry() is { } tarEntry)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (ToEntry(tarEntry) is not { } entry || !include(entry)) continue;
            if (entry.IsDirectory)
            {
                target.CreateFolder(entry.Path);
                continue;
            }

            var isWritten = target.WriteFile(entry.Path, tarEntry.ModificationTime, output =>
            {
                if (tarEntry.DataStream is { } data) progress.Copy(data, output, cancellationToken);
            });
            if (!isWritten) progress.Add(entry.Size);
        }
    }

    /// <inheritdoc />
    public void Create(string outputPath, IReadOnlyList<ArchiveSourceFile> files, ArchiveCompressionLevel level,
        ArchiveProgress progress,
        CancellationToken cancellationToken)
    {
        using var file = File.Create(outputPath);
        using var stream = WrapForWriting(file, level);
        using var writer = new TarWriter(stream, TarEntryFormat.Pax);
        foreach (var source in files)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var kind = source.IsDirectory ? TarEntryType.Directory : TarEntryType.RegularFile;
            var entry = new PaxTarEntry(kind, source.IsDirectory ? source.EntryPath + "/" : source.EntryPath)
                { ModificationTime = source.Modified };
            if (source.IsDirectory)
            {
                writer.WriteEntry(entry);
                continue;
            }

            using var input = new CountingReadStream(File.OpenRead(source.FullPath), progress, cancellationToken);
            entry.DataStream = input;
            writer.WriteEntry(entry);
        }
    }

    /// <summary>Only files and folders are listed; links and devices are skipped (and never extracted).</summary>
    private static ArchiveEntry? ToEntry(TarEntry tarEntry)
    {
        var path = ArchivePaths.Normalize(tarEntry.Name);
        if (path.Length == 0) return null;
        return tarEntry.EntryType switch
        {
            TarEntryType.Directory => new ArchiveEntry(path, 0, null, tarEntry.ModificationTime, true),
            TarEntryType.RegularFile or TarEntryType.V7RegularFile or TarEntryType.ContiguousFile =>
                new ArchiveEntry(path, tarEntry.Length, null, tarEntry.ModificationTime, false),
            _ => null
        };
    }

    private Stream OpenRead(string archivePath)
    {
        var file = File.OpenRead(archivePath);
        return compression switch
        {
            StreamCompression.Gzip => new GZipStream(file, CompressionMode.Decompress),
            StreamCompression.Brotli => new BrotliStream(file, CompressionMode.Decompress),
            _ => file
        };
    }

    private Stream WrapForWriting(Stream file, ArchiveCompressionLevel level)
    {
        var compressionLevel = ZipArchiveHandler.ToCompressionLevel(level);
        return compression switch
        {
            StreamCompression.Gzip => new GZipStream(file, compressionLevel),
            StreamCompression.Brotli => new BrotliStream(file, compressionLevel),
            _ => file
        };
    }
}
