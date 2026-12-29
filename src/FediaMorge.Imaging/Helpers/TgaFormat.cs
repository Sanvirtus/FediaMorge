// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Buffers.Binary;

namespace FediaMorge.Imaging.Helpers;

/// <summary>Header layout and constants of the Truevision TGA format.</summary>
internal static class TgaFormat
{
    /// <summary>Size of the fixed TGA header.</summary>
    public const int HeaderSize = 18;

    /// <summary>Offset of the image-id length byte.</summary>
    public const int IdLengthOffset = 0;

    /// <summary>Offset of the color-map-present byte.</summary>
    public const int ColorMapTypeOffset = 1;

    /// <summary>Offset of the image type byte.</summary>
    public const int ImageTypeOffset = 2;

    /// <summary>Offset of the 16-bit color map length.</summary>
    public const int ColorMapLengthOffset = 5;

    /// <summary>Offset of the color map entry size (bits).</summary>
    public const int ColorMapEntryBitsOffset = 7;

    /// <summary>Offset of the 16-bit image width.</summary>
    public const int WidthOffset = 12;

    /// <summary>Offset of the 16-bit image height.</summary>
    public const int HeightOffset = 14;

    /// <summary>Offset of the bits-per-pixel byte.</summary>
    public const int BitsPerPixelOffset = 16;

    /// <summary>Offset of the image descriptor byte (alpha bits and origin).</summary>
    public const int DescriptorOffset = 17;

    /// <summary>Image type: uncompressed true-color.</summary>
    public const byte UncompressedTrueColor = 2;

    /// <summary>Image type: uncompressed grayscale.</summary>
    public const byte UncompressedGrayscale = 3;

    /// <summary>Image type: run-length encoded true-color.</summary>
    public const byte RleTrueColor = 10;

    /// <summary>Image type: run-length encoded grayscale.</summary>
    public const byte RleGrayscale = 11;

    /// <summary>Descriptor bit: pixel rows are stored top-down.</summary>
    public const int TopToBottomFlag = 0x20;

    /// <summary>Descriptor bit: pixels in a row are stored right-to-left.</summary>
    public const int RightToLeftFlag = 0x10;

    /// <summary>Descriptor bits holding the number of alpha bits per pixel.</summary>
    public const int AlphaBitsMask = 0x0F;

    /// <summary>Descriptor for 32-bit output: 8 alpha bits, top-left origin.</summary>
    public const byte TopLeftWithEightAlphaBits = TopToBottomFlag | 8;

    /// <summary>RLE packet header bit marking a repeated pixel (otherwise raw pixels follow).</summary>
    public const int RunPacketFlag = 0x80;

    /// <summary>Lower seven bits of an RLE packet header: pixel count minus one.</summary>
    public const int PacketCountMask = 0x7F;

    /// <summary>Reads a little-endian 16-bit header field.</summary>
    public static int ReadUInt16(byte[] data, int offset)
    {
        return BinaryPrimitives.ReadUInt16LittleEndian(data.AsSpan(offset));
    }

    /// <summary>Writes a little-endian 16-bit header field.</summary>
    public static void WriteUInt16(byte[] data, int offset, int value)
    {
        BinaryPrimitives.WriteUInt16LittleEndian(data.AsSpan(offset), (ushort)value);
    }
}
