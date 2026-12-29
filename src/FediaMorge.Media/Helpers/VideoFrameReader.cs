// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Runtime.InteropServices;
using FediaMorge.Imaging.Helpers;
using FediaMorge.Media.Interfaces.Interop;

namespace FediaMorge.Media.Helpers;

/// <summary>Decodes video frames to 32-bit BGRA images, scaled down by Media Foundation's video processor.</summary>
internal sealed class VideoFrameReader : IDisposable
{
    private readonly IMFSourceReader _reader;
    private readonly int _streamIndex;

    private VideoFrameReader(IMFSourceReader reader, int streamIndex, int width, int height, int stride)
    {
        _reader = reader;
        _streamIndex = streamIndex;
        Width = width;
        Height = height;
        Stride = stride;
    }

    /// <summary>Output frame width.</summary>
    public int Width { get; }

    /// <summary>Output frame height.</summary>
    public int Height { get; }

    /// <summary>Bytes per row; negative when Media Foundation delivers bottom-up rows.</summary>
    private int Stride { get; }

    /// <inheritdoc />
    public void Dispose()
    {
        MediaFoundationRuntime.Release(_reader);
    }

    /// <summary>Opens the first video stream and requests RGB32 frames at most <paramref name="maximumWidth" /> wide.</summary>
    public static VideoFrameReader Open(string path, int maximumWidth)
    {
        var reader = SourceReaderFactory.Open(path, false);
        var video = SourceReaderFactory.EnumerateStreams(reader).FirstOrDefault(stream => stream.IsVideo);
        if (!video.IsVideo)
        {
            MediaFoundationRuntime.Release(reader);
            throw new ConversionException("The file has no video stream.");
        }

        MediaFoundationRuntime.Check(reader.SetStreamSelection(MediaFoundationConstants.AllStreams, false),
            "Deselect streams");
        MediaFoundationRuntime.Check(reader.SetStreamSelection(video.Index, true), "Select video");
        RequestScaledRgb(reader, video.Index, maximumWidth);

        MediaFoundationRuntime.Check(reader.GetCurrentMediaType(video.Index, out var currentType), "Read frame format");
        var (width, height) = currentType.GetPair(MediaFoundationGuids.FrameSize);
        var stride =
            currentType.GetUInt32OrDefault(MediaFoundationGuids.DefaultStride, width * PixelLayout.BytesPerPixel);
        MediaFoundationRuntime.Release(currentType);
        return new VideoFrameReader(reader, video.Index, width, height, stride);
    }

    /// <summary>Yields frames spaced at least <paramref name="interval" /> apart.</summary>
    public IEnumerable<RawImage> ReadFrames(TimeSpan interval, CancellationToken cancellationToken)
    {
        var nextFrameTime = 0L;
        while (true)
        {
            cancellationToken.ThrowIfCancellationRequested();
            MediaFoundationRuntime.Check(
                _reader.ReadSample(_streamIndex, 0, out _, out var flags, out var timestamp, out var sample),
                "Reading the video failed");
            try
            {
                if ((flags & MediaFoundationConstants.ReaderFlagEndOfStream) != 0) yield break;
                if (sample is null || timestamp < nextFrameTime) continue;
                nextFrameTime = timestamp + interval.Ticks;
                yield return CopyFrame(sample);
            }
            finally
            {
                MediaFoundationRuntime.Release(sample);
            }
        }
    }

    /// <summary>Asks for RGB32 at a reduced, even size; falls back to the native size when resizing is refused.</summary>
    private static void RequestScaledRgb(IMFSourceReader reader, int streamIndex, int maximumWidth)
    {
        MediaFoundationRuntime.Check(reader.GetNativeMediaType(streamIndex, 0, out var nativeType),
            "Read video format");
        var (nativeWidth, nativeHeight) = nativeType.GetPair(MediaFoundationGuids.FrameSize);
        MediaFoundationRuntime.Release(nativeType);

        var scale = Math.Min(1.0, (double)maximumWidth / Math.Max(1, nativeWidth));
        var targetWidth = Math.Max(2, (int)(nativeWidth * scale) & ~1); // "& ~1" rounds down to an even number
        var targetHeight = Math.Max(2, (int)(nativeHeight * scale) & ~1);

        var rgbType =
            MediaFoundationRuntime.CreateMediaType(MediaFoundationGuids.VideoMajorType, MediaFoundationGuids.Rgb32);
        try
        {
            rgbType.SetPair(MediaFoundationGuids.FrameSize, targetWidth, targetHeight);
            if (reader.SetCurrentMediaType(streamIndex, IntPtr.Zero, rgbType) >= 0) return;

            MediaFoundationRuntime.Check(rgbType.DeleteItem(MediaFoundationGuids.FrameSize), "Reset frame size");
            MediaFoundationRuntime.Check(reader.SetCurrentMediaType(streamIndex, IntPtr.Zero, rgbType),
                "This video codec cannot be decoded by Windows");
        }
        finally
        {
            MediaFoundationRuntime.Release(rgbType);
        }
    }

    /// <summary>Copies the sample into a top-down BGRA image with opaque alpha (RGB32's fourth byte is undefined).</summary>
    private RawImage CopyFrame(IMFSample sample)
    {
        MediaFoundationRuntime.Check(sample.ConvertToContiguousBuffer(out var buffer), "Read frame");
        try
        {
            MediaFoundationRuntime.Check(buffer.Lock(out var data, out _, out _), "Lock frame");
            try
            {
                return CopyRows(data);
            }
            finally
            {
                buffer.Unlock();
            }
        }
        finally
        {
            MediaFoundationRuntime.Release(buffer);
        }
    }

    private RawImage CopyRows(IntPtr data)
    {
        var rowBytes = Width * PixelLayout.BytesPerPixel;
        var pixels = new byte[rowBytes * Height];
        var absoluteStride = Math.Abs(Stride);
        for (var row = 0; row < Height; row++)
        {
            var sourceRow = Stride < 0 ? Height - 1 - row : row;
            Marshal.Copy(data + sourceRow * absoluteStride, pixels, row * rowBytes, rowBytes);
        }

        for (var alphaIndex = PixelLayout.AlphaOffset;
             alphaIndex < pixels.Length;
             alphaIndex += PixelLayout.BytesPerPixel)
            pixels[alphaIndex] = PixelLayout.OpaqueAlpha;

        return new RawImage(Width, Height, pixels);
    }
}
