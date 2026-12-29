// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Text;
using static FediaMorge.Archives.Helpers.SevenZip.SevenZipConstants;

namespace FediaMorge.Archives.Helpers.SevenZip;

/// <summary>Builds the header of a new 7z archive from its folders and file list.</summary>
internal static class SevenZipHeaderBuilder
{
    private const int DefinedAndInlineSize = 2;
    private const int NameTerminatorSize = 2;

    /// <summary>
    ///     The plain header for <paramref name="entries" />; <paramref name="streams" /> describes the folders and, in
    ///     order, the entries <paramref name="hasStream" /> accepts.
    /// </summary>
    public static byte[] Build(IReadOnlyList<ArchiveSourceFile> entries, Func<ArchiveSourceFile, bool> hasStream,
        SevenZipStreamsInfo streams)
    {
        var writer = new SevenZipHeaderWriter();
        writer.WriteNumber(Header);
        if (streams.Folders.Count > 0)
        {
            writer.WriteNumber(MainStreamsInfo);
            WriteStreamsInfo(writer, streams);
            WriteSubStreams(writer, streams);
            writer.WriteNumber(End);
        }

        if (entries.Count > 0) WriteFilesInfo(writer, entries, hasStream);
        writer.WriteNumber(End);
        return writer.ToArray();
    }

    /// <summary>The small header that points to a compressed header (one folder with its CRC).</summary>
    public static byte[] BuildEncoded(SevenZipStreamsInfo streams)
    {
        var writer = new SevenZipHeaderWriter();
        writer.WriteNumber(EncodedHeader);
        WriteStreamsInfo(writer, streams);
        writer.WriteNumber(End);
        return writer.ToArray();
    }

    /// <summary>Pack info and unpack info (folders, sizes, folder CRCs when every folder has one).</summary>
    private static void WriteStreamsInfo(SevenZipHeaderWriter writer, SevenZipStreamsInfo streams)
    {
        writer.WriteNumber(PackInfo);
        writer.WriteNumber((ulong)streams.PackPosition);
        writer.WriteNumber((ulong)streams.PackSizes.Length);
        writer.WriteNumber(Size);
        foreach (var size in streams.PackSizes) writer.WriteNumber((ulong)size);
        writer.WriteNumber(End);

        writer.WriteNumber(UnpackInfo);
        writer.WriteNumber(Folder);
        writer.WriteNumber((ulong)streams.Folders.Count);
        writer.WriteByte(0);
        foreach (var folder in streams.Folders) WriteFolder(writer, folder);
        writer.WriteNumber(CodersUnpackSize);
        foreach (var size in streams.Folders.SelectMany(folder => folder.UnpackSizes)) writer.WriteNumber((ulong)size);
        if (streams.Folders.All(folder => folder.UnpackCrc is not null))
        {
            writer.WriteNumber(Crc);
            writer.WriteDigests(streams.Folders.Select(folder => folder.UnpackCrc!.Value).ToList());
        }

        writer.WriteNumber(End);
    }

    private static void WriteFolder(SevenZipHeaderWriter writer, SevenZipFolder folder)
    {
        writer.WriteNumber((ulong)folder.Coders.Count);
        foreach (var coder in folder.Coders)
        {
            var isComplex = coder.InStreamCount != 1 || coder.OutStreamCount != 1;
            writer.WriteByte((byte)(coder.MethodId.Length | (isComplex ? CoderIsComplex : 0) |
                                    (coder.Properties.Length > 0 ? CoderHasProperties : 0)));
            writer.WriteBytes(coder.MethodId);
            if (isComplex)
            {
                writer.WriteNumber((ulong)coder.InStreamCount);
                writer.WriteNumber((ulong)coder.OutStreamCount);
            }

            if (coder.Properties.Length == 0) continue;
            writer.WriteNumber((ulong)coder.Properties.Length);
            writer.WriteBytes(coder.Properties);
        }

        foreach (var pair in folder.BindPairs)
        {
            writer.WriteNumber((ulong)pair.InIndex);
            writer.WriteNumber((ulong)pair.OutIndex);
        }

        if (folder.PackedStreams.Count <= 1) return;
        foreach (var stream in folder.PackedStreams) writer.WriteNumber((ulong)stream);
    }

    /// <summary>How many files each folder holds, their sizes (all but each folder's last) and CRCs.</summary>
    private static void WriteSubStreams(SevenZipHeaderWriter writer, SevenZipStreamsInfo streams)
    {
        writer.WriteNumber(SubStreamsInfo);
        if (streams.StreamsPerFolder.Any(count => count != 1))
        {
            writer.WriteNumber(NumUnpackStream);
            foreach (var count in streams.StreamsPerFolder) writer.WriteNumber((ulong)count);
            writer.WriteNumber(Size);
            var stream = 0;
            foreach (var count in streams.StreamsPerFolder)
            {
                for (var index = 0; index < count - 1; index++)
                    writer.WriteNumber((ulong)streams.StreamSizes[stream + index]);
                stream += count;
            }
        }

        writer.WriteNumber(Crc);
        writer.WriteDigests(streams.StreamCrcs.Select(crc => crc!.Value).ToList());
        writer.WriteNumber(End);
    }

    private static void WriteFilesInfo(SevenZipHeaderWriter writer, IReadOnlyList<ArchiveSourceFile> entries,
        Func<ArchiveSourceFile, bool> hasStream)
    {
        writer.WriteNumber(FilesInfo);
        writer.WriteNumber((ulong)entries.Count);
        var emptyStream = entries.Select(entry => !hasStream(entry)).ToList();
        if (emptyStream.Contains(true))
        {
            WriteBitProperty(writer, EmptyStream, emptyStream);
            var emptyFile = entries.Where(entry => !hasStream(entry)).Select(entry => !entry.IsDirectory).ToList();
            if (emptyFile.Contains(true)) WriteBitProperty(writer, EmptyFile, emptyFile);
        }

        writer.WriteNumber(Name);
        writer.WriteNumber((ulong)(1 + entries.Sum(entry =>
            Encoding.Unicode.GetByteCount(entry.EntryPath) + NameTerminatorSize)));
        writer.WriteByte(0);
        foreach (var entry in entries) writer.WriteName(entry.EntryPath);

        writer.WriteNumber(ModificationTime);
        writer.WriteNumber((ulong)(DefinedAndInlineSize + entries.Count * sizeof(ulong)));
        writer.WriteByte(1);
        writer.WriteByte(0);
        foreach (var entry in entries) writer.WriteUInt64((ulong)entry.Modified.ToFileTime());

        writer.WriteNumber(WindowsAttributes);
        writer.WriteNumber((ulong)(DefinedAndInlineSize + entries.Count * sizeof(uint)));
        writer.WriteByte(1);
        writer.WriteByte(0);
        foreach (var entry in entries) writer.WriteUInt32(entry.IsDirectory ? DirectoryAttribute : ArchiveAttribute);
        writer.WriteNumber(End);
    }

    private static void WriteBitProperty(SevenZipHeaderWriter writer, int propertyId, IReadOnlyList<bool> bits)
    {
        writer.WriteNumber((ulong)propertyId);
        writer.WriteNumber((ulong)SevenZipHeaderWriter.BitVectorSize(bits.Count));
        writer.WriteBitVector(bits);
    }
}
