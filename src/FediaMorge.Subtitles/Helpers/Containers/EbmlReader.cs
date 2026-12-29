// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Text;

namespace FediaMorge.Subtitles.Helpers.Containers;

/// <summary>Streaming reader for EBML, the binary format underneath Matroska/WebM.</summary>
internal sealed class EbmlReader(Stream stream)
{
    private const int MaxIdLength = 4;
    private const int MaxSizeLength = 8;
    private const int BitsPerByte = 8;
    private const int ValueBitsPerLengthByte = 7;
    private const int LargestReadableElement = 64 << 20;
    private const int InvalidLength = 9;
    private const byte HighestBit = 0x80;
    private const int AllBitsSet = 0xFF;

    /// <summary>Current stream position.</summary>
    public long Position => stream.Position;

    /// <summary>Moves to an absolute stream position.</summary>
    public void Seek(long position)
    {
        stream.Position = position;
    }

    /// <summary>Enumerates the top-level elements of the file.</summary>
    public IEnumerable<EbmlElement> TopLevel()
    {
        return Children(new EbmlElement(0, 0, stream.Length, false));
    }

    /// <summary>
    ///     Enumerates the direct children of <paramref name="parent" />. Callers must read or <see cref="Skip" /> each
    ///     child before moving on. For unknown-size parents, enumeration stops before an id in
    ///     <paramref name="siblingIds" /> (that element is the parent's next sibling).
    /// </summary>
    public IEnumerable<EbmlElement> Children(EbmlElement parent, IReadOnlySet<uint>? siblingIds = null)
    {
        var end = Math.Min(parent.DataEnd, stream.Length);
        stream.Position = parent.DataStart;
        while (stream.Position < end)
        {
            var headerStart = stream.Position;
            if (!TryReadHeader(out var element)) yield break;
            if (parent.HasUnknownSize && siblingIds is not null && siblingIds.Contains(element.Id))
            {
                stream.Position = headerStart;
                yield break;
            }

            yield return element;

            // Guarantee forward progress even when the caller did not consume the element.
            if (!element.HasUnknownSize && stream.Position < element.DataEnd) stream.Position = element.DataEnd;
        }
    }

    /// <summary>Skips over an element's payload.</summary>
    public void Skip(EbmlElement element)
    {
        if (!element.HasUnknownSize) stream.Position = Math.Min(element.DataEnd, stream.Length);
    }

    /// <summary>Reads a big-endian unsigned integer payload.</summary>
    public ulong ReadUnsigned(EbmlElement element)
    {
        ulong value = 0;
        for (var byteIndex = 0; byteIndex < element.Size && byteIndex < sizeof(ulong); byteIndex++)
            value = (value << BitsPerByte) | (byte)stream.ReadByte();
        Skip(element);
        return value;
    }

    /// <summary>Reads a UTF-8 string payload (trailing NULs removed).</summary>
    public string ReadString(EbmlElement element)
    {
        return Encoding.UTF8.GetString(ReadBytes(element)).TrimEnd('\0');
    }

    /// <summary>Reads a binary payload.</summary>
    public byte[] ReadBytes(EbmlElement element)
    {
        if (element.HasUnknownSize || element.Size > LargestReadableElement)
            throw new InvalidDataException("EBML element is too large.");
        var buffer = new byte[element.Size];
        stream.ReadExactly(buffer);
        return buffer;
    }

    /// <summary>
    ///     Reads a variable-length integer: the number of leading zero bits in the first byte gives the total length;
    ///     the marker bit is kept for element ids and removed for sizes and track numbers.
    /// </summary>
    public long ReadVariableInteger(out int length, bool keepMarker)
    {
        var firstByte = stream.ReadByte();
        if (firstByte <= 0)
        {
            length = 0;
            return -1;
        }

        length = EncodedLength((byte)firstByte);
        long value = keepMarker ? firstByte : firstByte & (AllBitsSet >> length);
        for (var byteIndex = 1; byteIndex < length; byteIndex++)
            value = (value << BitsPerByte) | (byte)stream.ReadByte();
        return value;
    }

    /// <summary>Same as <see cref="ReadVariableInteger(out int, bool)" /> but from a byte array.</summary>
    public static long ReadVariableInteger(byte[] data, ref int offset, bool keepMarker)
    {
        var firstByte = data[offset];
        var length = EncodedLength(firstByte);
        long value = keepMarker ? firstByte : firstByte & (AllBitsSet >> length);
        for (var byteIndex = 1; byteIndex < length; byteIndex++)
            value = (value << BitsPerByte) | data[offset + byteIndex];
        offset += length;
        return value;
    }

    private bool TryReadHeader(out EbmlElement element)
    {
        element = default;
        var id = ReadVariableInteger(out var idLength, true);
        if (id < 0 || idLength is 0 or > MaxIdLength) return false;

        var size = ReadVariableInteger(out var sizeLength, false);
        if (size < 0 || sizeLength is 0 or > MaxSizeLength) return false;

        // A size whose value bits are all ones means "unknown size".
        var allOnes = (1L << (ValueBitsPerLengthByte * sizeLength)) - 1;
        var hasUnknownSize = size == allOnes;
        element = new EbmlElement((uint)id, stream.Position, hasUnknownSize ? 0 : size, hasUnknownSize);
        return true;
    }

    /// <summary>Position of the first set bit (1-based) = encoded length in bytes.</summary>
    private static int EncodedLength(byte firstByte)
    {
        for (var leadingZeros = 0; leadingZeros < BitsPerByte; leadingZeros++)
        {
            if ((firstByte & (HighestBit >> leadingZeros)) != 0)
                return leadingZeros + 1;
        }

        return InvalidLength;
    }
}
