// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using Windows.Foundation;
using Windows.Graphics.Imaging;
using FediaMorge.Common.Helpers;
using FediaMorge.Imaging.Helpers;

namespace FediaMorge.Imaging.Services;

/// <summary>
///     Converts still images using only Windows and FediaMorge's own code:
///     <list type="bullet">
///         <item>
///             Decoding: Windows Imaging Component (every installed codec, incl. Store WebP/HEIF/AVIF extensions);
///             QOI and TGA use FediaMorge's decoders.
///         </item>
///         <item>
///             Encoding: WIC for PNG, JPEG, BMP, GIF, TIFF, JPEG XR and HEIC/AVIF when installed;
///             FediaMorge's own encoders for WebP (lossless), ICO, QOI and TGA.
///         </item>
///     </list>
/// </summary>
public sealed class ImageConversionService : IImageConversionService
{
    private readonly Lazy<IReadOnlyDictionary<string, Guid>> _wicEncoders = new(WicImageCodec.DiscoverEncoders);

    /// <inheritdoc />
    public IReadOnlyList<MediaFormat> GetAvailableTargets()
    {
        return MediaFormats.ImageTargets.Where(IsTargetAvailable).ToList();
    }

    /// <inheritdoc />
    public bool IsTargetAvailable(MediaFormat target)
    {
        return target.Id switch
        {
            "webp" or "ico" or "qoi" or "tga" => true,
            _ => _wicEncoders.Value.ContainsKey(target.Id)
        };
    }

    /// <inheritdoc />
    public async Task<RawImage> DecodeAsync(string path, CancellationToken cancellationToken = default)
    {
        var bytes = await File.ReadAllBytesAsync(path, cancellationToken).ConfigureAwait(false);
        if (QoiFormat.IsQoi(bytes)) return QoiDecoder.Decode(bytes);
        if (Path.GetExtension(path).Equals(".tga", StringComparison.OrdinalIgnoreCase)) return TgaDecoder.Decode(bytes);

        try
        {
            return await WicImageCodec.DecodeAsync(bytes, cancellationToken).ConfigureAwait(false);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            throw new ConversionException(
                $"Windows cannot decode \"{Path.GetFileName(path)}\".{MissingCodecHint(path)}", ex);
        }
    }

    /// <inheritdoc />
    public async Task<byte[]> EncodeAsync(RawImage image, MediaFormat target, ImageConversionOptions? options = null)
    {
        options ??= new ImageConversionOptions();
        switch (target.Id)
        {
            case "webp" when !_wicEncoders.Value.ContainsKey("webp"):
                return WebpLosslessEncoder.Encode(image);
            case "ico":
                return await IcoEncoder.EncodeAsync(image,
                        iconImage => WicImageCodec.EncodeAsync(iconImage, BitmapEncoder.PngEncoderId, null, true))
                    .ConfigureAwait(false);
            case "qoi":
                return QoiEncoder.Encode(image);
            case "tga":
                return TgaEncoder.Encode(image);
        }

        if (!_wicEncoders.Value.TryGetValue(target.Id, out var encoderId))
            throw new ConversionException($"No {target.DisplayName} encoder is installed on this PC.");

        var supportsAlpha = target.Id is not ("jpg" or "bmp" or "heic");
        if (!supportsAlpha && image.HasTransparency()) image = image.FlattenOnto(255, 255, 255);
        return await WicImageCodec.EncodeAsync(image, encoderId, QualityProperties(target, options), supportsAlpha)
            .ConfigureAwait(false);
    }

    /// <inheritdoc />
    public async Task<ConversionResult> ConvertAsync(
        string inputPath,
        MediaFormat target,
        string? outputPath = null,
        ImageConversionOptions? options = null,
        IProgress<ConversionProgress>? progress = null,
        CancellationToken cancellationToken = default)
    {
        outputPath ??= OutputPathHelper.GetConvertedPath(inputPath, target.Extension);
        progress?.Report(new ConversionProgress(0, ConversionStage.Preparing));
        var image = await DecodeAsync(inputPath, cancellationToken).ConfigureAwait(false);

        progress?.Report(new ConversionProgress(0.4, ConversionStage.Encoding));
        var encoded = await EncodeSafelyAsync(image, target, options, cancellationToken).ConfigureAwait(false);

        progress?.Report(new ConversionProgress(0.9, ConversionStage.Finalizing));
        await WriteAtomicallyAsync(outputPath, encoded, cancellationToken).ConfigureAwait(false);

        progress?.Report(new ConversionProgress(1, ConversionStage.Finalizing));
        return new ConversionResult(outputPath, [], []);
    }

    private async Task<byte[]> EncodeSafelyAsync(RawImage image, MediaFormat target, ImageConversionOptions? options,
        CancellationToken cancellationToken)
    {
        try
        {
            return await Task.Run(() => EncodeAsync(image, target, options), cancellationToken).ConfigureAwait(false);
        }
        catch (Exception ex) when (ex is not (OperationCanceledException or ConversionException))
        {
            throw new ConversionException($"Could not encode {target.DisplayName}: {ex.Message}", ex);
        }
    }

    private static async Task WriteAtomicallyAsync(string outputPath, byte[] data, CancellationToken cancellationToken)
    {
        var temp = OutputPathHelper.GetTemporarySibling(outputPath);
        try
        {
            await File.WriteAllBytesAsync(temp, data, cancellationToken).ConfigureAwait(false);
            File.Move(temp, outputPath, true);
        }
        catch
        {
            OutputPathHelper.TryDelete(temp);
            throw;
        }
    }

    private static BitmapPropertySet? QualityProperties(MediaFormat target, ImageConversionOptions options)
    {
        if (target.Id is not ("jpg" or "heic" or "avif" or "jxr" or "webp")) return null;
        var quality = Math.Clamp(options.Quality, 1, 100) / 100f;
        return new BitmapPropertySet { ["ImageQuality"] = new BitmapTypedValue(quality, PropertyType.Single) };
    }

    private static string MissingCodecHint(string path)
    {
        return Path.GetExtension(path).ToLowerInvariant() switch
        {
            ".webp" => " Install the free \"WebP Image Extensions\" from the Microsoft Store.",
            ".heic" or ".heif" => " Install the free \"HEIF Image Extensions\" from the Microsoft Store.",
            ".avif" => " Install the free \"AV1 Video Extension\" from the Microsoft Store.",
            _ => string.Empty
        };
    }
}
