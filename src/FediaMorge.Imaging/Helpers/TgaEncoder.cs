// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Imaging.Helpers;

/// <summary>Writes uncompressed 32-bit Truevision TGA images.</summary>
internal static class TgaEncoder
{
    private const byte ThirtyTwoBitsPerPixel = 32;

    /// <summary>Encodes <paramref name="image" /> as an uncompressed, top-left-origin TGA.</summary>
    public static byte[] Encode(RawImage image)
    {
        var output = new byte[TgaFormat.HeaderSize + image.Pixels.Length];
        output[TgaFormat.ImageTypeOffset] = TgaFormat.UncompressedTrueColor;
        TgaFormat.WriteUInt16(output, TgaFormat.WidthOffset, image.Width);
        TgaFormat.WriteUInt16(output, TgaFormat.HeightOffset, image.Height);
        output[TgaFormat.BitsPerPixelOffset] = ThirtyTwoBitsPerPixel;
        output[TgaFormat.DescriptorOffset] = TgaFormat.TopLeftWithEightAlphaBits;

        // TGA stores BGRA, exactly our in-memory layout, so the pixels are copied verbatim.
        Buffer.BlockCopy(image.Pixels, 0, output, TgaFormat.HeaderSize, image.Pixels.Length);
        return output;
    }
}
