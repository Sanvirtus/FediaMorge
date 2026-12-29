// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Runtime.InteropServices;
using Avalonia;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using FediaMorge.Imaging.Models;

namespace FediaMorge.Desktop.Helpers;

/// <summary>Turns decoded pixels into bitmaps for the screen.</summary>
public static class BitmapFactory
{
    private static readonly Vector Resolution = new(96, 96);

    /// <summary>A bitmap with a copy of <paramref name="image" />.</summary>
    public static Bitmap Create(RawImage image)
    {
        var handle = GCHandle.Alloc(image.Pixels, GCHandleType.Pinned);
        try
        {
            return new Bitmap(PixelFormat.Bgra8888, AlphaFormat.Unpremul, handle.AddrOfPinnedObject(),
                new PixelSize(image.Width, image.Height), Resolution, image.Stride);
        }
        finally
        {
            handle.Free();
        }
    }

    /// <summary>An empty bitmap for the pictures of a video.</summary>
    public static WriteableBitmap CreateForVideo(int width, int height)
    {
        return new WriteableBitmap(new PixelSize(width, height), Resolution, PixelFormat.Bgra8888, AlphaFormat.Opaque);
    }

    /// <summary>Copies BGRA pixels into <paramref name="bitmap" />.</summary>
    public static void Fill(WriteableBitmap bitmap, byte[] pixels)
    {
        using var target = bitmap.Lock();
        var rowBytes = pixels.Length / target.Size.Height;
        for (var row = 0; row < target.Size.Height; row++)
            Marshal.Copy(pixels, row * rowBytes, target.Address + row * target.RowBytes, rowBytes);
    }
}
