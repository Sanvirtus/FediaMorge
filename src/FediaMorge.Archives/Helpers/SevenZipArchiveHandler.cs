// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Archives.Helpers.SevenZip;
using FediaMorge.Compression.Helpers;

namespace FediaMorge.Archives.Helpers;

/// <summary>
///     7z archives with Fedia Morge's own LZMA/LZMA2 coders: reads archives made with LZMA, LZMA2, Deflate, BCJ or no
///     compression, and writes solid LZMA2 archives, the format's strongest compression.
/// </summary>
public sealed class SevenZipArchiveHandler : IArchiveHandler
{
    /// <inheritdoc />
    public ArchiveFormat Format { get; } = new("7z", "7Z (LZMA2)", [".7z"], true, true);

    /// <inheritdoc />
    public IReadOnlyList<ArchiveEntry> List(string archivePath, CancellationToken cancellationToken)
    {
        using var stream = File.OpenRead(archivePath);
        return ReadEntries(stream).Select(pair => pair.Entry).ToList();
    }

    /// <inheritdoc />
    public void Extract(string archivePath, Func<ArchiveEntry, bool> include, ExtractionTarget target,
        ArchiveProgress progress,
        CancellationToken cancellationToken)
    {
        using var stream = File.OpenRead(archivePath);
        var info = SevenZipArchiveReader.Read(stream);
        var items = ReadEntries(info).Where(pair => include(pair.Entry)).ToList();
        foreach (var (item, entry) in items.Where(pair => !pair.Item.HasStream))
        {
            if (item.IsDirectory) target.CreateFolder(entry.Path);
            else target.WriteFile(entry.Path, entry.Modified, _ => { });
        }

        foreach (var folder in items.Where(pair => pair.Item.HasStream).Select(pair => pair.Item.FolderIndex).Distinct()
                     .Order())
        {
            ExtractFolder(stream, info, folder, items.Select(pair => pair.Item).ToHashSet(), target, progress,
                cancellationToken);
        }
    }

    /// <inheritdoc />
    public void Create(string outputPath, IReadOnlyList<ArchiveSourceFile> files, ArchiveCompressionLevel level,
        ArchiveProgress progress,
        CancellationToken cancellationToken)
    {
        SevenZipArchiveWriter.Write(outputPath, files, level, progress, cancellationToken);
    }

    /// <summary>
    ///     Decodes one folder from the start, writing the wanted files and skipping the others; stops after the last
    ///     wanted file, since a solid block cannot be entered in the middle.
    /// </summary>
    private static void ExtractFolder(Stream archive, SevenZipArchiveInfo info, int folderIndex,
        HashSet<SevenZipItem> wanted,
        ExtractionTarget target, ArchiveProgress progress, CancellationToken cancellationToken)
    {
        var inFolder = info.Items.Where(item => item.HasStream && item.FolderIndex == folderIndex).ToList();
        var last = inFolder.FindLastIndex(wanted.Contains);
        using var decoded = SevenZipFolderDecoder.Open(archive, info.Streams, folderIndex);
        var buffer = new byte[ArchiveConstants.CopyBufferSize];
        for (var index = 0; index <= last; index++)
        {
            var item = inFolder[index];
            var path = ArchivePaths.Normalize(item.Name);
            var isWritten = wanted.Contains(item) && target.WriteFile(path, item.Modified, output =>
            {
                var crc = Transfer(decoded, output, item.Size, buffer, progress, cancellationToken);
                if (item.Crc is { } expected && crc != expected)
                    throw new InvalidDataException($"\"{path}\" is damaged in the archive (CRC mismatch).");
            });

            // The block is one continuous stream: a file that is not written still has to be read past.
            if (!isWritten) Transfer(decoded, null, item.Size, buffer, progress, cancellationToken);
        }
    }

    /// <summary>Moves exactly <paramref name="size" /> bytes from <paramref name="source" />; returns their CRC.</summary>
    private static uint Transfer(Stream source, Stream? target, long size, byte[] buffer, ArchiveProgress progress,
        CancellationToken cancellationToken)
    {
        var crc = Crc32.Start();
        for (var left = size; left > 0;)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var read = source.Read(buffer, 0, (int)Math.Min(buffer.Length, left));
            if (read == 0) throw new InvalidDataException("The 7z archive is damaged or incomplete.");
            crc = Crc32.Append(crc, buffer.AsSpan(0, read));
            target?.Write(buffer, 0, read);
            progress.Add(read);
            left -= read;
        }

        return Crc32.Finish(crc);
    }

    private static IEnumerable<(SevenZipItem Item, ArchiveEntry Entry)> ReadEntries(Stream stream)
    {
        return ReadEntries(SevenZipArchiveReader.Read(stream));
    }

    /// <summary>Real files and folders with a usable name; deletion markers of update archives are left out.</summary>
    private static IEnumerable<(SevenZipItem Item, ArchiveEntry Entry)> ReadEntries(SevenZipArchiveInfo info)
    {
        return info.Items
            .Where(item => !item.IsAnti)
            .Select(item => (Item: item, Path: ArchivePaths.Normalize(item.Name)))
            .Where(pair => pair.Path.Length > 0)
            .Select(pair => (pair.Item,
                new ArchiveEntry(pair.Path, pair.Item.Size, null, pair.Item.Modified, pair.Item.IsDirectory)));
    }
}
