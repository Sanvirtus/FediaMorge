// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Buffers.Binary;
using FediaMorge.Compression.Helpers;
using static FediaMorge.Archives.Helpers.SevenZip.SevenZipConstants;

namespace FediaMorge.Archives.Helpers.SevenZip;

/// <summary>
///     Reads the table of contents of a 7z archive: the signature header points to the header at the end of the file,
///     which may itself be compressed ("encoded header") and is then unpacked first.
/// </summary>
internal static class SevenZipArchiveReader
{
    private const int StartHeaderCrcOffset = 8;
    private const int StartHeaderOffset = 12;
    private const int StartHeaderLength = 20;
    private const int VersionOffset = 6;
    private const long HeaderSizeLimit = 1L << 30;

    public static SevenZipArchiveInfo Read(Stream archive)
    {
        Span<byte> start = stackalloc byte[SignatureHeaderSize];
        archive.Position = 0;
        archive.ReadExactly(start);
        if (!start[..Signature.Length].SequenceEqual(Signature))
            throw new InvalidDataException("This is not a 7z archive.");
        if (start[VersionOffset] != FormatMajorVersion)
            throw new NotSupportedException("This 7z archive was made by a newer, unknown version of the format.");
        if (Crc32.Compute(start.Slice(StartHeaderOffset, StartHeaderLength)) !=
            BinaryPrimitives.ReadUInt32LittleEndian(start[StartHeaderCrcOffset..]))
            throw new InvalidDataException("The 7z archive is damaged (start header).");

        var nextHeaderOffset = BinaryPrimitives.ReadInt64LittleEndian(start[StartHeaderOffset..]);
        var nextHeaderSize = BinaryPrimitives.ReadInt64LittleEndian(start[(StartHeaderOffset + sizeof(long))..]);
        var nextHeaderCrc = BinaryPrimitives.ReadUInt32LittleEndian(start[(StartHeaderOffset + 2 * sizeof(long))..]);
        if (nextHeaderSize == 0) return new SevenZipArchiveInfo();
        if (nextHeaderOffset < 0 || nextHeaderSize < 0 || nextHeaderSize > HeaderSizeLimit
            || SignatureHeaderSize + nextHeaderOffset + nextHeaderSize > archive.Length)
            throw new InvalidDataException("The 7z archive is damaged or incomplete.");

        var header = new byte[nextHeaderSize];
        archive.Position = SignatureHeaderSize + nextHeaderOffset;
        archive.ReadExactly(header);
        if (Crc32.Compute(header) != nextHeaderCrc)
            throw new InvalidDataException("The 7z archive is damaged (header CRC).");
        return ReadHeader(archive, header);
    }

    private static SevenZipArchiveInfo ReadHeader(Stream archive, byte[] header)
    {
        var reader = new SevenZipHeaderReader(header);
        var id = reader.ReadNumber();
        while (id == EncodedHeader)
        {
            reader = new SevenZipHeaderReader(DecodeHeader(archive, SevenZipStreamsReader.Read(reader)));
            id = reader.ReadNumber();
        }

        if (id != Header) throw new InvalidDataException("The 7z header is damaged.");
        id = reader.ReadNumber();
        if (id == ArchiveProperties)
        {
            SkipProperties(reader);
            id = reader.ReadNumber();
        }

        if (id == AdditionalStreamsInfo)
        {
            SevenZipStreamsReader.Read(reader);
            id = reader.ReadNumber();
        }

        var streams = new SevenZipStreamsInfo();
        if (id == MainStreamsInfo)
        {
            streams = SevenZipStreamsReader.Read(reader);
            id = reader.ReadNumber();
        }

        IReadOnlyList<SevenZipItem> items = [];
        if (id == FilesInfo)
        {
            items = SevenZipFilesReader.Read(reader, streams);
            id = reader.ReadNumber();
        }

        return id == End
            ? new SevenZipArchiveInfo { Streams = streams, Items = items }
            : throw new InvalidDataException("The 7z header is damaged.");
    }

    /// <summary>Unpacks a compressed header (all of its folders, back to back) and checks its CRC.</summary>
    private static byte[] DecodeHeader(Stream archive, SevenZipStreamsInfo streams)
    {
        using var output = new MemoryStream();
        for (var folderIndex = 0; folderIndex < streams.Folders.Count; folderIndex++)
        {
            var folder = streams.Folders[folderIndex];
            if (folder.UnpackSize > HeaderSizeLimit) throw new InvalidDataException("The 7z header is damaged.");
            var start = output.Length;
            using (var decoded = SevenZipFolderDecoder.Open(archive, streams, folderIndex)) decoded.CopyTo(output);
            var data = output.GetBuffer().AsSpan((int)start, (int)(output.Length - start));
            if (data.Length != folder.UnpackSize || (folder.UnpackCrc is { } crc && Crc32.Compute(data) != crc))
                throw new InvalidDataException("The 7z archive is damaged (header CRC).");
        }

        return output.ToArray();
    }

    private static void SkipProperties(SevenZipHeaderReader reader)
    {
        for (var type = reader.ReadNumber(); type != End; type = reader.ReadNumber())
            reader.ReadBytes(reader.ReadCount());
    }
}
