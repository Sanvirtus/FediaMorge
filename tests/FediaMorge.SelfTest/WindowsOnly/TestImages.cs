// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.SelfTest.WindowsOnly;

/// <summary>Deterministic test images that exercise gradients, flat areas and transparency.</summary>
internal static class TestImages
{
    private const int BytesPerPixel = 4;

    /// <summary>A gradient with a flat opaque square and a semi-transparent stripe.</summary>
    public static RawImage Create(int width = 97, int height = 61, bool withTransparency = true)
    {
        var pixels = new byte[width * height * BytesPerPixel];
        for (var row = 0; row < height; row++)
        {
            for (var column = 0; column < width; column++)
            {
                var offset = (row * width + column) * BytesPerPixel;
                var inFlatSquare = column is > 10 and < 40 && row is > 10 and < 40;
                pixels[offset] = inFlatSquare ? (byte)200 : (byte)(column * 255 / width);
                pixels[offset + 1] = inFlatSquare ? (byte)30 : (byte)(row * 255 / height);
                pixels[offset + 2] = (byte)(column * row % 256);
                pixels[offset + 3] = withTransparency && column > width - 15 ? (byte)(row * 4 % 256) : (byte)255;
            }
        }

        return new RawImage(width, height, pixels);
    }
}
