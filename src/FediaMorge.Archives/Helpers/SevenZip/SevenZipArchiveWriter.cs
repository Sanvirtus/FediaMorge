// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Buffers.Binary;
using FediaMorge.Compression.Helpers;
using static FediaMorge.Archives.Helpers.SevenZip.SevenZipConstants;

namespace FediaMorge.Archives.Helpers.SevenZip;

/// <summary>
///     Writes a solid 7z archive: the files' data goes through LZMA2 in one block (files of the same type next to each
///     other, which compresses better), x86 programs in a second block behind the BCJ filter. The header follows,
///     itself LZMA2-compressed when it is not tiny.
/// </summary>
internal static class SevenZipArchiveWriter
{
    private const int HeaderCompressionThreshold = 128;
    private const int StartHeaderCrcOffset = 8;
    private const int StartHeaderOffset = 12;
    private const int StartHeaderLength = 20;

    /// <summary>Extensions of Windows programs and libraries, whose x86 code the BCJ filter makes more compressible.</summary>
    private static readonly HashSet<string> ProgramExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".exe", ".dll", ".sys", ".ocx", ".cpl", ".scr", ".drv", ".efi", ".ax", ".com"
    };

    public static void Write(string outputPath, IReadOnlyList<ArchiveSourceFile> files, ArchiveCompressionLevel level,
        ArchiveProgress progress,
        CancellationToken cancellationToken)
    {
        var filter = level != ArchiveCompressionLevel.Store;
        var entries = files
            .OrderBy(entry => entry.IsDirectory ? 0 : filter && IsProgram(entry) ? 2 : 1)
            .ThenBy(entry => entry.IsDirectory ? string.Empty : Path.GetExtension(entry.EntryPath),
                StringComparer.OrdinalIgnoreCase)
            .ThenBy(entry => entry.EntryPath, StringComparer.OrdinalIgnoreCase)
            .ToList();

        static bool HasStream(ArchiveSourceFile entry)
        {
            return !entry.IsDirectory && entry.Size > 0;
        }

        var groups = entries.Where(HasStream)
            .GroupBy(entry => filter && IsProgram(entry))
            .Select(group => (Files: group.ToList(), Filter: group.Key))
            .ToList();

        using var output = File.Create(outputPath);
        output.Write(new byte[SignatureHeaderSize]);
        var streams = new SevenZipStreamsInfo();
        var folders = new List<SevenZipFolder>();
        var packSizes = new List<long>();
        foreach (var (groupFiles, x86Filter) in groups)
        {
            var encoder = new SevenZipFolderEncoder(output, level, groupFiles.Sum(file => file.Size), x86Filter);
            PackFiles(encoder, groupFiles, streams, progress, cancellationToken);
            var (folder, packSize) = encoder.Finish();
            folders.Add(folder);
            packSizes.Add(packSize);
        }

        streams.Folders = folders;
        streams.PackSizes = [.. packSizes];
        streams.StreamsPerFolder = groups.Select(group => group.Files.Count).ToArray();
        var header = SevenZipHeaderBuilder.Build(entries, HasStream, streams);
        if (header.Length > HeaderCompressionThreshold) header = CompressHeader(output, header);
        var headerOffset = output.Position - SignatureHeaderSize;
        output.Write(header);
        WriteStartHeader(output, headerOffset, header);
    }

    private static bool IsProgram(ArchiveSourceFile entry)
    {
        return ProgramExtensions.Contains(Path.GetExtension(entry.EntryPath));
    }

    /// <summary>Streams the files into <paramref name="encoder" />, recording each file's size and CRC.</summary>
    private static void PackFiles(SevenZipFolderEncoder encoder, List<ArchiveSourceFile> files,
        SevenZipStreamsInfo streams,
        ArchiveProgress progress, CancellationToken cancellationToken)
    {
        var buffer = new byte[ArchiveConstants.CopyBufferSize];
        foreach (var file in files)
        {
            using var input = File.OpenRead(file.FullPath);
            var crc = Crc32.Start();
            long size = 0;
            int read;
            while ((read = input.Read(buffer, 0, buffer.Length)) > 0)
            {
                cancellationToken.ThrowIfCancellationRequested();
                var data = buffer.AsSpan(0, read);
                crc = Crc32.Append(crc, data);
                encoder.Write(data);
                size += read;
                progress.Add(read);
            }

            streams.StreamSizes.Add(size);
            streams.StreamCrcs.Add(Crc32.Finish(crc));
        }
    }

    /// <summary>Stores the header LZMA2-compressed after the data; returns the small header that points to it.</summary>
    private static byte[] CompressHeader(Stream output, byte[] header)
    {
        var packPosition = output.Position - SignatureHeaderSize;
        var encoder = new SevenZipFolderEncoder(output, ArchiveCompressionLevel.Normal, header.Length, false);
        encoder.Write(header);
        var (folder, packSize) = encoder.Finish();
        folder.UnpackCrc = Crc32.Compute(header);
        return SevenZipHeaderBuilder.BuildEncoded(new SevenZipStreamsInfo
            { PackPosition = packPosition, PackSizes = [packSize], Folders = [folder] });
    }

    private static void WriteStartHeader(Stream output, long headerOffset, byte[] header)
    {
        Span<byte> start = stackalloc byte[SignatureHeaderSize];
        Signature.CopyTo(start);
        start[Signature.Length] = FormatMajorVersion;
        start[Signature.Length + 1] = FormatMinorVersion;
        BinaryPrimitives.WriteInt64LittleEndian(start[StartHeaderOffset..], headerOffset);
        BinaryPrimitives.WriteInt64LittleEndian(start[(StartHeaderOffset + sizeof(long))..], header.Length);
        BinaryPrimitives.WriteUInt32LittleEndian(start[(StartHeaderOffset + 2 * sizeof(long))..],
            Crc32.Compute(header));
        BinaryPrimitives.WriteUInt32LittleEndian(start[StartHeaderCrcOffset..],
            Crc32.Compute(start.Slice(StartHeaderOffset, StartHeaderLength)));
        output.Position = 0;
        output.Write(start);
    }
}
