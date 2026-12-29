// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Text;
using Windows.Foundation;
using Windows.Graphics.Imaging;
using Windows.Storage.Streams;

namespace FediaMorge.Imaging.Helpers;

/// <summary>Writes multi-frame, looping GIF files with the Windows Imaging Component GIF encoder.</summary>
public sealed class AnimatedGifWriter : IAsyncDisposable
{
    private const string FrameDelayProperty = "/grctlext/Delay";
    private const string ApplicationExtensionProperty = "/appext/Application";
    private const string ApplicationDataProperty = "/appext/Data";
    private const string LoopingApplicationName = "NETSCAPE2.0";
    private const int CentisecondsPerSecond = 100;

    // NETSCAPE2.0 data sub-block: length 3, sub-block id 1, loop count 0 (= forever, little-endian), terminator.
    private static readonly byte[] LoopForeverData = [3, 1, 0, 0, 0];
    private readonly BitmapEncoder _encoder;
    private readonly ushort _frameDelayCentiseconds;

    private readonly IRandomAccessStream _stream;
    private bool _hasFrames;

    private AnimatedGifWriter(IRandomAccessStream stream, BitmapEncoder encoder, TimeSpan frameDuration)
    {
        _stream = stream;
        _encoder = encoder;
        _frameDelayCentiseconds = (ushort)Math.Max(1, Math.Round(frameDuration.TotalSeconds * CentisecondsPerSecond));
    }

    /// <summary>Flushes the file.</summary>
    public async ValueTask DisposeAsync()
    {
        if (_hasFrames) await _encoder.FlushAsync();
        _stream.Dispose();
    }

    /// <summary>Creates a writer for <paramref name="path" />.</summary>
    public static async Task<AnimatedGifWriter> CreateAsync(string path, TimeSpan frameDuration)
    {
        var stream = File.Create(path).AsRandomAccessStream();
        var encoder = await BitmapEncoder.CreateAsync(BitmapEncoder.GifEncoderId, stream);
        return new AnimatedGifWriter(stream, encoder, frameDuration);
    }

    /// <summary>Appends a frame.</summary>
    public async Task AddFrameAsync(RawImage frame)
    {
        if (_hasFrames) await _encoder.GoToNextFrameAsync();
        else await TrySetPropertiesAsync(_encoder.BitmapContainerProperties, LoopingProperties());

        _encoder.SetPixelData(BitmapPixelFormat.Bgra8, BitmapAlphaMode.Ignore, (uint)frame.Width, (uint)frame.Height,
            96, 96, frame.Pixels);
        var delay = new BitmapPropertySet
            { [FrameDelayProperty] = new BitmapTypedValue(_frameDelayCentiseconds, PropertyType.UInt16) };
        await TrySetPropertiesAsync(_encoder.BitmapProperties, delay);
        _hasFrames = true;
    }

    private static BitmapPropertySet LoopingProperties()
    {
        return new BitmapPropertySet
        {
            [ApplicationExtensionProperty] = new BitmapTypedValue(Encoding.ASCII.GetBytes(LoopingApplicationName),
                PropertyType.UInt8Array),
            [ApplicationDataProperty] = new BitmapTypedValue(LoopForeverData, PropertyType.UInt8Array)
        };
    }

    /// <summary>Metadata is a nicety; a codec that rejects it still produces a valid GIF.</summary>
    private static async Task TrySetPropertiesAsync(BitmapProperties target, BitmapPropertySet properties)
    {
        try
        {
            await target.SetPropertiesAsync(properties);
        }
        catch (Exception)
        {
            // Ignore unsupported metadata.
        }
    }
}
