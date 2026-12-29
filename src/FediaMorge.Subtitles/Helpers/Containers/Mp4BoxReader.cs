// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Buffers.Binary;
using System.Text;

namespace FediaMorge.Subtitles.Helpers.Containers;

/// <summary>Enumerates ISO-BMFF boxes in a stream or byte array.</summary>
internal static class Mp4BoxReader
{
    private const int CompactHeaderSize = 8; // 32-bit size + type
    private const int ExtendedHeaderSize = 16; // + 64-bit size
    private const int TypeOffset = 4;
    private const int TypeLength = 4;
    private const long ExtendedSizeMarker = 1;
    private const long ToEndOfFileMarker = 0;
    private const long LargestReadableBox = 256L << 20;

    /// <summary>Lists the boxes inside [<paramref name="start" />, start + <paramref name="length" />).</summary>
    public static List<Mp4Box> ReadBoxes(Stream stream, long start, long length)
    {
        var boxes = new List<Mp4Box>();
        var end = Math.Min(start + length, stream.Length);
        var position = start;
        Span<byte> header = stackalloc byte[ExtendedHeaderSize];
        while (position + CompactHeaderSize <= end)
        {
            stream.Position = position;
            stream.ReadExactly(header[..CompactHeaderSize]);
            long boxSize = BinaryPrimitives.ReadUInt32BigEndian(header);
            var type = Encoding.ASCII.GetString(header.Slice(TypeOffset, TypeLength));
            var headerSize = CompactHeaderSize;

            if (boxSize == ExtendedSizeMarker)
            {
                stream.ReadExactly(header.Slice(CompactHeaderSize, sizeof(ulong)));
                boxSize = (long)BinaryPrimitives.ReadUInt64BigEndian(header[CompactHeaderSize..]);
                headerSize = ExtendedHeaderSize;
            }
            else if (boxSize == ToEndOfFileMarker) boxSize = end - position;

            if (boxSize < headerSize || position + boxSize > end) break;
            boxes.Add(new Mp4Box(type, position + headerSize, boxSize - headerSize));
            position += boxSize;
        }

        return boxes;
    }

    /// <summary>Lists the boxes inside a byte array (used for sample payloads).</summary>
    public static IEnumerable<Mp4Box> ReadBoxes(byte[] data, int start, int length)
    {
        var end = start + length;
        var position = start;
        while (position + CompactHeaderSize <= end)
        {
            var boxSize = (int)BinaryPrimitives.ReadUInt32BigEndian(data.AsSpan(position));
            var type = Encoding.ASCII.GetString(data, position + TypeOffset, TypeLength);
            if (boxSize < CompactHeaderSize || position + boxSize > end) yield break;
            yield return new Mp4Box(type, position + CompactHeaderSize, boxSize - CompactHeaderSize);
            position += boxSize;
        }
    }

    /// <summary>Reads a box payload into memory.</summary>
    public static byte[] ReadPayload(Stream stream, Mp4Box box, long maximumBytes = LargestReadableBox)
    {
        var size = Math.Min(box.PayloadSize, maximumBytes);
        if (size > LargestReadableBox) throw new InvalidDataException("MP4 box is too large.");
        var buffer = new byte[size];
        stream.Position = box.PayloadStart;
        stream.ReadExactly(buffer);
        return buffer;
    }
}
