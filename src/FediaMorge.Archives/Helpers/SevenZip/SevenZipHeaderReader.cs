// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Buffers.Binary;
using System.Text;

namespace FediaMorge.Archives.Helpers.SevenZip;

/// <summary>Reads the building blocks of a 7z header: variable-length numbers, bit vectors, CRC lists and names.</summary>
internal sealed class SevenZipHeaderReader(byte[] data)
{
    private const int MaximumNumberBytes = 8;
    private const int TopBitMask = 0x80;
    private const int BitsPerByte = 8;

    public int Position { get; set; }

    public byte ReadByte()
    {
        if (Position >= data.Length) throw Truncated();
        return data[Position++];
    }

    /// <summary>A 7z NUMBER: the leading one bits of the first byte say how many more bytes follow.</summary>
    public ulong ReadNumber()
    {
        var first = ReadByte();
        var mask = TopBitMask;
        ulong value = 0;
        for (var index = 0; index < MaximumNumberBytes; index++)
        {
            if ((first & mask) == 0)
            {
                var high = (ulong)(first & (mask - 1));
                return value | (high << (BitsPerByte * index));
            }

            value |= (ulong)ReadByte() << (BitsPerByte * index);
            mask >>= 1;
        }

        return value;
    }

    /// <summary>A NUMBER used as a count or index: must fit the data that is left.</summary>
    public int ReadCount(int limit = int.MaxValue)
    {
        var value = ReadNumber();
        return value > (ulong)limit ? throw new InvalidDataException("The 7z header is damaged.") : (int)value;
    }

    public uint ReadUInt32()
    {
        var value = BinaryPrimitives.ReadUInt32LittleEndian(Take(sizeof(uint)));
        return value;
    }

    public ulong ReadUInt64()
    {
        return BinaryPrimitives.ReadUInt64LittleEndian(Take(sizeof(ulong)));
    }

    public ReadOnlySpan<byte> ReadBytes(int count)
    {
        return Take(count);
    }

    /// <summary>A bit vector, most significant bit first.</summary>
    public bool[] ReadBitVector(int count)
    {
        var bits = new bool[count];
        var current = 0;
        for (var index = 0; index < count; index++)
        {
            if (index % BitsPerByte == 0) current = ReadByte();
            bits[index] = (current & (TopBitMask >> (index % BitsPerByte))) != 0;
        }

        return bits;
    }

    /// <summary>"All defined" byte, else a bit vector: which of <paramref name="count" /> items have a value.</summary>
    public bool[] ReadDefinedVector(int count)
    {
        var allDefined = ReadByte() != 0;
        return allDefined ? Enumerable.Repeat(true, count).ToArray() : ReadBitVector(count);
    }

    /// <summary>A list of CRCs, some possibly missing.</summary>
    public uint?[] ReadDigests(int count)
    {
        var defined = ReadDefinedVector(count);
        return defined.Select(isDefined => isDefined ? ReadUInt32() : (uint?)null).ToArray();
    }

    /// <summary>A zero-terminated UTF-16 name.</summary>
    public string ReadName()
    {
        var start = Position;
        while (true)
        {
            var character = BinaryPrimitives.ReadUInt16LittleEndian(Take(sizeof(ushort)));
            if (character == 0) break;
        }

        return Encoding.Unicode.GetString(data, start, Position - start - sizeof(ushort));
    }

    /// <summary>Checks the next property id.</summary>
    public void Expect(int propertyId)
    {
        if (ReadNumber() != (ulong)propertyId) throw new InvalidDataException("The 7z header is damaged.");
    }

    private ReadOnlySpan<byte> Take(int count)
    {
        if (count < 0 || Position + count > data.Length) throw Truncated();
        var span = data.AsSpan(Position, count);
        Position += count;
        return span;
    }

    private static InvalidDataException Truncated()
    {
        return new InvalidDataException("The 7z header is damaged (it ends too early).");
    }
}
