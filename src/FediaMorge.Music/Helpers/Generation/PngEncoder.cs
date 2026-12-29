// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Buffers.Binary;
using System.IO.Compression;
using System.Text;

namespace FediaMorge.Music.Helpers.Generation;

/// <summary>A minimal PNG writer for 8-bit RGB images.</summary>
public static class PngEncoder
{
    private const int BytesPerPixel = 3;
    private const byte BitDepth = 8;
    private const byte TrueColor = 2;
    private const byte NoFilter = 0;
    private const int HeaderChunkBytes = 13;
    private const uint CrcPolynomial = 0xEDB88320;
    private const int ByteValues = 256;
    private const int BitsPerByte = 8;

    private static readonly byte[] Signature = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];
    private static readonly uint[] CrcTable = BuildCrcTable();

    /// <summary>Encodes <paramref name="rgb" /> (row-major, three bytes per pixel) as a PNG file.</summary>
    public static byte[] Encode(byte[] rgb, int width, int height)
    {
        using var output = new MemoryStream();
        output.Write(Signature);
        var header = new byte[HeaderChunkBytes];
        BinaryPrimitives.WriteInt32BigEndian(header, width);
        BinaryPrimitives.WriteInt32BigEndian(header.AsSpan(4), height);
        header[8] = BitDepth;
        header[9] = TrueColor;
        WriteChunk(output, "IHDR", header);
        WriteChunk(output, "IDAT", Compress(rgb, width, height));
        WriteChunk(output, "IEND", []);
        return output.ToArray();
    }

    private static byte[] Compress(byte[] rgb, int width, int height)
    {
        var stride = width * BytesPerPixel;
        using var compressed = new MemoryStream();
        using (var zlib = new ZLibStream(compressed, CompressionLevel.Optimal, true))
        {
            for (var row = 0; row < height; row++)
            {
                zlib.WriteByte(NoFilter);
                zlib.Write(rgb, row * stride, stride);
            }
        }

        return compressed.ToArray();
    }

    private static void WriteChunk(Stream output, string type, byte[] data)
    {
        var typeBytes = Encoding.ASCII.GetBytes(type);
        Span<byte> number = stackalloc byte[sizeof(uint)];
        BinaryPrimitives.WriteInt32BigEndian(number, data.Length);
        output.Write(number);
        output.Write(typeBytes);
        output.Write(data);
        var crc = Crc(Crc(uint.MaxValue, typeBytes), data) ^ uint.MaxValue;
        BinaryPrimitives.WriteUInt32BigEndian(number, crc);
        output.Write(number);
    }

    private static uint Crc(uint crc, byte[] data)
    {
        foreach (var value in data) crc = CrcTable[(crc ^ value) & byte.MaxValue] ^ (crc >> BitsPerByte);
        return crc;
    }

    private static uint[] BuildCrcTable()
    {
        var table = new uint[ByteValues];
        for (uint index = 0; index < ByteValues; index++)
        {
            var value = index;
            for (var bit = 0; bit < BitsPerByte; bit++)
                value = (value & 1) != 0 ? CrcPolynomial ^ (value >> 1) : value >> 1;
            table[index] = value;
        }

        return table;
    }
}
