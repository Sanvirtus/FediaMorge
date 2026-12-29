// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Buffers.Binary;
using System.Text;

namespace FediaMorge.Archives.Helpers.SevenZip;

/// <summary>Writes the building blocks of a 7z header (the counterpart of <see cref="SevenZipHeaderReader" />).</summary>
internal sealed class SevenZipHeaderWriter
{
    private const int MaximumNumberBytes = 8;
    private const int TopBitMask = 0x80;
    private const int BitsPerByte = 8;

    private readonly MemoryStream _stream = new();

    public byte[] ToArray()
    {
        return _stream.ToArray();
    }

    public void WriteByte(byte value)
    {
        _stream.WriteByte(value);
    }

    public void WriteBytes(ReadOnlySpan<byte> bytes)
    {
        _stream.Write(bytes);
    }

    /// <summary>A 7z NUMBER: as many extra bytes as needed, flagged by leading one bits in the first byte.</summary>
    public void WriteNumber(ulong value)
    {
        var extraBytes = 0;
        while (extraBytes < MaximumNumberBytes &&
               value >= 1UL << (BitsPerByte - extraBytes - 1 + BitsPerByte * extraBytes)) extraBytes++;
        var flags = (byte)(byte.MaxValue << (BitsPerByte - extraBytes));
        var high = extraBytes < MaximumNumberBytes ? (byte)(value >> (BitsPerByte * extraBytes)) : (byte)0;
        _stream.WriteByte((byte)(flags | high));
        for (var index = 0; index < extraBytes; index++) _stream.WriteByte((byte)(value >> (BitsPerByte * index)));
    }

    public void WriteUInt32(uint value)
    {
        Span<byte> bytes = stackalloc byte[sizeof(uint)];
        BinaryPrimitives.WriteUInt32LittleEndian(bytes, value);
        _stream.Write(bytes);
    }

    public void WriteUInt64(ulong value)
    {
        Span<byte> bytes = stackalloc byte[sizeof(ulong)];
        BinaryPrimitives.WriteUInt64LittleEndian(bytes, value);
        _stream.Write(bytes);
    }

    /// <summary>A bit vector, most significant bit first.</summary>
    public void WriteBitVector(IReadOnlyList<bool> bits)
    {
        var current = 0;
        for (var index = 0; index < bits.Count; index++)
        {
            if (bits[index]) current |= TopBitMask >> (index % BitsPerByte);
            if (index % BitsPerByte != BitsPerByte - 1 && index != bits.Count - 1) continue;
            _stream.WriteByte((byte)current);
            current = 0;
        }
    }

    /// <summary>Bytes a bit vector of <paramref name="count" /> bits takes.</summary>
    public static int BitVectorSize(int count)
    {
        return (count + BitsPerByte - 1) / BitsPerByte;
    }

    /// <summary>A list of CRCs, all present.</summary>
    public void WriteDigests(IReadOnlyList<uint> crcs)
    {
        _stream.WriteByte(1);
        foreach (var crc in crcs) WriteUInt32(crc);
    }

    /// <summary>A zero-terminated UTF-16 name.</summary>
    public void WriteName(string name)
    {
        _stream.Write(Encoding.Unicode.GetBytes(name));
        _stream.Write([0, 0]);
    }
}
