// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Runtime.InteropServices;
using FediaMorge.Desktop.Models;
using FediaMorge.Imaging.Models;
using SkiaSharp;

namespace FediaMorge.Desktop.Helpers;

/// <summary>Reads and writes pictures with Skia, the graphics library that Avalonia draws with.</summary>
public static class SkiaImageCodec
{
    private const long
        LargestAnimationBytes = 512L * 1024 * 1024; // decoded; a longer animation shows its first picture

    private const int ShortestFrameMilliseconds = 20; // browsers treat shorter times as a mistake, too
    private const int UsualFrameMilliseconds = 100;

    /// <summary>The first picture, turned the right way up; null when Skia does not know the format.</summary>
    public static RawImage? Decode(byte[] bytes)
    {
        using var codec = SKCodec.Create(new MemoryStream(bytes));
        if (codec is null) return null;
        return DecodeFrame(codec, 0) is { } pixels ? Upright(pixels, codec) : null;
    }

    /// <summary>All pictures of an animated image; empty for a still one.</summary>
    public static IReadOnlyList<AnimationFrame> DecodeAnimation(byte[] bytes)
    {
        using var codec = SKCodec.Create(new MemoryStream(bytes));
        if (codec is null || codec.FrameCount <= 1 ||
            (long)codec.Info.BytesSize * codec.FrameCount > LargestAnimationBytes) return [];
        var frames = new List<AnimationFrame>();
        for (var index = 0; index < codec.FrameCount; index++)
        {
            if (DecodeFrame(codec, index) is not { } pixels) return [];
            var milliseconds = codec.FrameInfo[index].Duration;
            frames.Add(new AnimationFrame(new RawImage(codec.Info.Width, codec.Info.Height, pixels),
                TimeSpan.FromMilliseconds(milliseconds < ShortestFrameMilliseconds
                    ? UsualFrameMilliseconds
                    : milliseconds)));
        }

        return frames;
    }

    /// <summary>Encodes a picture.</summary>
    public static byte[] Encode(RawImage image, SKEncodedImageFormat format, int quality)
    {
        var info = new SKImageInfo(image.Width, image.Height, SKColorType.Bgra8888, SKAlphaType.Unpremul);
        using var pixels = SKImage.FromPixelCopy(info, image.Pixels);
        using var data = pixels.Encode(format, quality) ??
                         throw new ConversionException($"The picture cannot be saved as {format}.");
        return data.ToArray();
    }

    private static byte[]? DecodeFrame(SKCodec codec, int index)
    {
        var info = codec.Info.WithColorType(SKColorType.Bgra8888).WithAlphaType(SKAlphaType.Unpremul)
            .WithColorSpace(SKColorSpace.CreateSrgb());
        var pixels = new byte[info.BytesSize];
        var handle = GCHandle.Alloc(pixels, GCHandleType.Pinned);
        try
        {
            var result = codec.GetPixels(info, handle.AddrOfPinnedObject(), info.RowBytes, new SKCodecOptions(index));
            return result is SKCodecResult.Success or SKCodecResult.IncompleteInput ? pixels : null;
        }
        finally
        {
            handle.Free();
        }
    }

    /// <summary>Cameras store how they were held; this turns the picture accordingly.</summary>
    private static RawImage Upright(byte[] pixels, SKCodec codec)
    {
        var (width, height, origin) = (codec.Info.Width, codec.Info.Height, codec.EncodedOrigin);
        if (origin == SKEncodedOrigin.TopLeft) return new RawImage(width, height, pixels);
        var swapsSides = origin is SKEncodedOrigin.LeftTop or SKEncodedOrigin.RightTop
            or SKEncodedOrigin.RightBottom or SKEncodedOrigin.LeftBottom;
        var (newWidth, newHeight) = swapsSides ? (height, width) : (width, height);
        var source = MemoryMarshal.Cast<byte, uint>(pixels);
        var turned = new byte[pixels.Length];
        var target = MemoryMarshal.Cast<byte, uint>(turned);
        for (var y = 0; y < newHeight; y++)
        for (var x = 0; x < newWidth; x++)
        {
            var (sourceX, sourceY) = origin switch
            {
                SKEncodedOrigin.TopRight => (width - 1 - x, y),
                SKEncodedOrigin.BottomRight => (width - 1 - x, height - 1 - y),
                SKEncodedOrigin.BottomLeft => (x, height - 1 - y),
                SKEncodedOrigin.LeftTop => (y, x),
                SKEncodedOrigin.RightTop => (y, height - 1 - x),
                SKEncodedOrigin.RightBottom => (width - 1 - y, height - 1 - x),
                _ => (width - 1 - y, x)
            };
            target[y * newWidth + x] = source[sourceY * width + sourceX];
        }

        return new RawImage(newWidth, newHeight, turned);
    }
}
