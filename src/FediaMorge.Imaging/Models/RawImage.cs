// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Imaging.Helpers;

namespace FediaMorge.Imaging.Models;

/// <summary>
///     An uncompressed 32-bit image: BGRA byte order, straight (non-premultiplied) alpha, stride = Width * 4.
///     This is the common currency between every decoder and encoder in FediaMorge.
/// </summary>
public sealed class RawImage
{
    /// <summary>Wraps existing BGRA pixel data.</summary>
    public RawImage(int width, int height, byte[] pixels)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(width);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(height);
        if (pixels.Length < (long)width * height * PixelLayout.BytesPerPixel)
            throw new ArgumentException("Pixel buffer is too small.", nameof(pixels));

        Width = width;
        Height = height;
        Pixels = pixels;
    }

    /// <summary>Width in pixels.</summary>
    public int Width { get; }

    /// <summary>Height in pixels.</summary>
    public int Height { get; }

    /// <summary>BGRA pixels, row-major, top-down.</summary>
    public byte[] Pixels { get; }

    /// <summary>Bytes per row.</summary>
    public int Stride => Width * PixelLayout.BytesPerPixel;

    /// <summary>True when at least one pixel is not fully opaque.</summary>
    public bool HasTransparency()
    {
        for (var alphaIndex = PixelLayout.AlphaOffset;
             alphaIndex < Pixels.Length;
             alphaIndex += PixelLayout.BytesPerPixel)
        {
            if (Pixels[alphaIndex] != PixelLayout.OpaqueAlpha)
                return true;
        }

        return false;
    }

    /// <summary>Composites the image onto an opaque background color (used for formats without alpha, e.g. JPEG).</summary>
    public RawImage FlattenOnto(byte backgroundRed, byte backgroundGreen, byte backgroundBlue)
    {
        var flattened = new byte[Pixels.Length];
        for (var pixelOffset = 0; pixelOffset < Pixels.Length; pixelOffset += PixelLayout.BytesPerPixel)
        {
            var alpha = Pixels[pixelOffset + PixelLayout.AlphaOffset];
            flattened[pixelOffset + PixelLayout.BlueOffset] =
                Blend(Pixels[pixelOffset + PixelLayout.BlueOffset], backgroundBlue, alpha);
            flattened[pixelOffset + PixelLayout.GreenOffset] =
                Blend(Pixels[pixelOffset + PixelLayout.GreenOffset], backgroundGreen, alpha);
            flattened[pixelOffset + PixelLayout.RedOffset] =
                Blend(Pixels[pixelOffset + PixelLayout.RedOffset], backgroundRed, alpha);
            flattened[pixelOffset + PixelLayout.AlphaOffset] = PixelLayout.OpaqueAlpha;
        }

        return new RawImage(Width, Height, flattened);
    }

    /// <summary>
    ///     Resizes with an alpha-weighted box filter (good quality for downscaling, e.g. icon generation)
    ///     that degrades gracefully to nearest-neighbour when upscaling.
    /// </summary>
    public RawImage Resize(int newWidth, int newHeight)
    {
        if (newWidth == Width && newHeight == Height) return this;

        var resized = new byte[newWidth * newHeight * PixelLayout.BytesPerPixel];
        var horizontalScale = (double)Width / newWidth;
        var verticalScale = (double)Height / newHeight;

        Parallel.For(0, newHeight, targetY =>
        {
            var sourceTop = (int)(targetY * verticalScale);
            var sourceBottom = Math.Max(sourceTop + 1,
                Math.Min(Height, (int)Math.Ceiling((targetY + 1) * verticalScale)));
            for (var targetX = 0; targetX < newWidth; targetX++)
            {
                var sourceLeft = (int)(targetX * horizontalScale);
                var sourceRight = Math.Max(sourceLeft + 1,
                    Math.Min(Width, (int)Math.Ceiling((targetX + 1) * horizontalScale)));
                var targetOffset = (targetY * newWidth + targetX) * PixelLayout.BytesPerPixel;
                AverageBlock(sourceLeft, sourceRight, sourceTop, sourceBottom,
                    resized.AsSpan(targetOffset, PixelLayout.BytesPerPixel));
            }
        });

        return new RawImage(newWidth, newHeight, resized);
    }

    /// <summary>Places the image centered on a transparent square canvas (used for icons).</summary>
    public RawImage FitIntoSquare(int size)
    {
        var scale = Math.Min((double)size / Width, (double)size / Height);
        var scaledWidth = Math.Max(1, (int)Math.Round(Width * scale));
        var scaledHeight = Math.Max(1, (int)Math.Round(Height * scale));
        var resized = Resize(scaledWidth, scaledHeight);

        var canvas = new byte[size * size * PixelLayout.BytesPerPixel];
        var leftMargin = (size - scaledWidth) / 2;
        var topMargin = (size - scaledHeight) / 2;
        for (var row = 0; row < scaledHeight; row++)
        {
            var sourceOffset = row * resized.Stride;
            var targetOffset = ((topMargin + row) * size + leftMargin) * PixelLayout.BytesPerPixel;
            Buffer.BlockCopy(resized.Pixels, sourceOffset, canvas, targetOffset, resized.Stride);
        }

        return new RawImage(size, size, canvas);
    }

    /// <summary>Standard "over" compositing of one channel: foreground·α + background·(1−α), rounded.</summary>
    private static byte Blend(byte foreground, byte background, byte alpha)
    {
        var inverseAlpha = PixelLayout.ChannelMaximum - alpha;
        var roundingBias = PixelLayout.ChannelMaximum / 2;
        return (byte)((foreground * alpha + background * inverseAlpha + roundingBias) / PixelLayout.ChannelMaximum);
    }

    /// <summary>
    ///     Alpha-weighted average of the source rectangle [left,right)×[top,bottom) written to <paramref name="target" />.
    ///     Weighting color by alpha prevents invisible pixels from bleeding dark fringes into the result.
    /// </summary>
    private void AverageBlock(int left, int right, int top, int bottom, Span<byte> target)
    {
        double blueSum = 0, greenSum = 0, redSum = 0, alphaSum = 0;
        var sampleCount = 0;
        for (var sourceY = top; sourceY < bottom; sourceY++)
        {
            for (var sourceX = left; sourceX < right; sourceX++)
            {
                var offset = sourceY * Stride + sourceX * PixelLayout.BytesPerPixel;
                double alpha = Pixels[offset + PixelLayout.AlphaOffset];
                blueSum += Pixels[offset + PixelLayout.BlueOffset] * alpha;
                greenSum += Pixels[offset + PixelLayout.GreenOffset] * alpha;
                redSum += Pixels[offset + PixelLayout.RedOffset] * alpha;
                alphaSum += alpha;
                sampleCount++;
            }
        }

        if (alphaSum > 0)
        {
            target[PixelLayout.BlueOffset] = (byte)Math.Round(blueSum / alphaSum);
            target[PixelLayout.GreenOffset] = (byte)Math.Round(greenSum / alphaSum);
            target[PixelLayout.RedOffset] = (byte)Math.Round(redSum / alphaSum);
        }

        target[PixelLayout.AlphaOffset] = (byte)Math.Round(alphaSum / sampleCount);
    }
}
