// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Graphics.Imaging;
using Windows.Storage.Streams;

namespace FediaMorge.Imaging.Helpers;

/// <summary>Thin async wrapper over Windows Imaging Component (via <c>Windows.Graphics.Imaging</c>).</summary>
internal static class WicImageCodec
{
    /// <summary>Decodes the first frame to straight-alpha BGRA, honoring EXIF orientation.</summary>
    public static async Task<RawImage> DecodeAsync(byte[] bytes, CancellationToken cancellationToken)
    {
        using var stream = new InMemoryRandomAccessStream();
        await stream.WriteAsync(bytes.AsBuffer()).AsTask(cancellationToken).ConfigureAwait(false);
        stream.Seek(0);

        var decoder = await BitmapDecoder.CreateAsync(stream).AsTask(cancellationToken).ConfigureAwait(false);
        var frame = await decoder.GetFrameAsync(0).AsTask(cancellationToken).ConfigureAwait(false);

        // The Windows WebP decoder shifts colors when asked to color-manage, even for files without an ICC
        // profile (verified by FediaMorge's self-tests), so WebP pixels are taken as stored.
        var colorMode = decoder.DecoderInformation.CodecId == BitmapDecoder.WebpDecoderId
            ? ColorManagementMode.DoNotColorManage
            : ColorManagementMode.ColorManageToSRgb;
        var data = await GetPixelsAsync(frame, colorMode, cancellationToken).ConfigureAwait(false)
                   ?? await GetPixelsAsync(frame, ColorManagementMode.DoNotColorManage, cancellationToken)
                       .ConfigureAwait(false)
                   ?? throw new InvalidDataException("WIC could not read the pixel data.");

        return new RawImage((int)frame.OrientedPixelWidth, (int)frame.OrientedPixelHeight, data.DetachPixelData());
    }

    /// <summary>Encodes BGRA pixels with the WIC encoder <paramref name="encoderId" />.</summary>
    public static async Task<byte[]> EncodeAsync(RawImage image, Guid encoderId, BitmapPropertySet? properties,
        bool keepAlpha)
    {
        using var stream = new InMemoryRandomAccessStream();
        var encoder = properties is null
            ? await BitmapEncoder.CreateAsync(encoderId, stream)
            : await BitmapEncoder.CreateAsync(encoderId, stream, properties);

        encoder.SetPixelData(
            BitmapPixelFormat.Bgra8,
            keepAlpha ? BitmapAlphaMode.Straight : BitmapAlphaMode.Ignore,
            (uint)image.Width,
            (uint)image.Height,
            96,
            96,
            image.Pixels);
        await encoder.FlushAsync();

        var result = new byte[stream.Size];
        stream.Seek(0);
        await stream.ReadAsync(result.AsBuffer(), (uint)result.Length, InputStreamOptions.None);
        return result;
    }

    /// <summary>Maps FediaMorge format ids to the WIC encoders installed on this machine.</summary>
    public static IReadOnlyDictionary<string, Guid> DiscoverEncoders()
    {
        var encoderIdsByFormat = new Dictionary<string, Guid>(StringComparer.OrdinalIgnoreCase)
        {
            ["png"] = BitmapEncoder.PngEncoderId,
            ["jpg"] = BitmapEncoder.JpegEncoderId,
            ["bmp"] = BitmapEncoder.BmpEncoderId,
            ["gif"] = BitmapEncoder.GifEncoderId,
            ["tiff"] = BitmapEncoder.TiffEncoderId,
            ["jxr"] = BitmapEncoder.JpegXREncoderId
        };

        try
        {
            foreach (var codec in BitmapEncoder.GetEncoderInformationEnumerator())
                AddOptionalEncoder(encoderIdsByFormat, codec);
        }
        catch (Exception)
        {
            // Enumeration is best effort; the built-in encoders above are always present.
        }

        return encoderIdsByFormat;
    }

    private static void AddOptionalEncoder(Dictionary<string, Guid> encoderIdsByFormat, BitmapCodecInformation codec)
    {
        var extensions = codec.FileExtensions.Select(extension => extension.ToLowerInvariant()).ToHashSet();
        if (extensions.Contains(".heic") || extensions.Contains(".heif")) encoderIdsByFormat["heic"] = codec.CodecId;
        if (extensions.Contains(".avif")) encoderIdsByFormat["avif"] = codec.CodecId;
        if (extensions.Contains(".webp")) encoderIdsByFormat["webp"] = codec.CodecId;
    }

    private static async Task<PixelDataProvider?> GetPixelsAsync(BitmapFrame frame, ColorManagementMode colorMode,
        CancellationToken cancellationToken)
    {
        try
        {
            return await frame.GetPixelDataAsync(
                BitmapPixelFormat.Bgra8,
                BitmapAlphaMode.Straight,
                new BitmapTransform(),
                ExifOrientationMode.RespectExifOrientation,
                colorMode).AsTask(cancellationToken).ConfigureAwait(false);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            // Some codecs reject color management; the caller retries without it.
            return null;
        }
    }
}
