// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Common.Helpers;
using FediaMorge.Desktop.Helpers;
using FediaMorge.FFmpeg.Helpers;
using FediaMorge.Imaging.Helpers;
using FediaMorge.Imaging.Interfaces;
using FediaMorge.Imaging.Models;
using SkiaSharp;

namespace FediaMorge.Desktop.Services;

/// <summary>
///     Converts pictures on macOS and Linux: Skia for the usual formats, Fedia Morge's own codecs for ICO, QOI and TGA,
///     and ffmpeg, where it is installed, for the rest.
/// </summary>
public sealed class DesktopImageService : IImageConversionService
{
    private const string AvifEncoder = "libaom-av1";
    private const double LargestAvifLoss = 63; // libaom counts quality backwards: 0 is best
    private const double FullQuality = 100;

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
            "png" or "jpg" or "webp" or "ico" or "qoi" or "tga" => true,
            "bmp" or "gif" or "tiff" => FFmpegPrograms.AreInstalled,
            "avif" => Task.Run(() => FFmpegImages.HasEncoderAsync(AvifEncoder)).GetAwaiter().GetResult(), // a moment
            _ => false
        };
    }

    /// <inheritdoc />
    public async Task<RawImage> DecodeAsync(string path, CancellationToken cancellationToken = default)
    {
        var bytes = await File.ReadAllBytesAsync(path, cancellationToken).ConfigureAwait(false);
        if (QoiFormat.IsQoi(bytes)) return QoiDecoder.Decode(bytes);
        if (Path.GetExtension(path).Equals(".tga", StringComparison.OrdinalIgnoreCase)) return TgaDecoder.Decode(bytes);
        if (await Task.Run(() => SkiaImageCodec.Decode(bytes), cancellationToken).ConfigureAwait(false) is { } image)
            return image;

        var png = await FFmpegImages.ReadAsPngAsync(path, cancellationToken).ConfigureAwait(false);
        return SkiaImageCodec.Decode(png) ??
               throw new ConversionException($"\"{Path.GetFileName(path)}\" cannot be read as a picture.");
    }

    /// <inheritdoc />
    public async Task<byte[]> EncodeAsync(RawImage image, MediaFormat target, ImageConversionOptions? options = null)
    {
        var quality = Math.Clamp((options ?? new ImageConversionOptions()).Quality, 1, (int)FullQuality);
        return target.Id switch
        {
            "png" => ToPng(image),
            "jpg" => SkiaImageCodec.Encode(image.HasTransparency()
                ? image.FlattenOnto(byte.MaxValue, byte.MaxValue, byte.MaxValue)
                : image, SKEncodedImageFormat.Jpeg, quality),
            "webp" => SkiaImageCodec.Encode(image, SKEncodedImageFormat.Webp, quality),
            "ico" => await IcoEncoder.EncodeAsync(image, icon => Task.FromResult(ToPng(icon))).ConfigureAwait(false),
            "qoi" => QoiEncoder.Encode(image),
            "tga" => TgaEncoder.Encode(image),
            "avif" => await EncodeWithFFmpegAsync(image, target, AvifArguments(quality)).ConfigureAwait(false),
            "bmp" or "gif" or "tiff" => await EncodeWithFFmpegAsync(image, target, []).ConfigureAwait(false),
            _ => throw new ConversionException($"{target.DisplayName} is not available here.")
        };
    }

    /// <inheritdoc />
    public async Task<ConversionResult> ConvertAsync(string inputPath, MediaFormat target, string? outputPath = null,
        ImageConversionOptions? options = null, IProgress<ConversionProgress>? progress = null,
        CancellationToken cancellationToken = default)
    {
        const double decodedShare = 0.4;
        outputPath ??= OutputPathHelper.GetConvertedPath(inputPath, target.Extension);
        progress?.Report(new ConversionProgress(0, ConversionStage.Preparing));
        var image = await DecodeAsync(inputPath, cancellationToken).ConfigureAwait(false);
        progress?.Report(new ConversionProgress(decodedShare, ConversionStage.Encoding));
        var encoded = await Task.Run(() => EncodeAsync(image, target, options), cancellationToken)
            .ConfigureAwait(false);

        var temporaryPath = OutputPathHelper.GetTemporarySibling(Path.GetFullPath(outputPath));
        try
        {
            await File.WriteAllBytesAsync(temporaryPath, encoded, cancellationToken).ConfigureAwait(false);
            File.Move(temporaryPath, outputPath, true);
        }
        finally
        {
            OutputPathHelper.TryDelete(temporaryPath);
        }

        progress?.Report(new ConversionProgress(1, ConversionStage.Finalizing));
        return new ConversionResult(outputPath, [], []);
    }

    private static byte[] ToPng(RawImage image)
    {
        return SkiaImageCodec.Encode(image, SKEncodedImageFormat.Png, (int)FullQuality);
    }

    private static string[] AvifArguments(int quality)
    {
        var loss = (int)Math.Round((FullQuality - quality) / FullQuality * LargestAvifLoss);
        return ["-c:v", AvifEncoder, "-still-picture", "1", "-crf", $"{loss}", "-cpu-used", "6", "-pix_fmt", "yuv420p"];
    }

    private static async Task<byte[]> EncodeWithFFmpegAsync(RawImage image, MediaFormat target, string[] arguments)
    {
        var input = Path.Combine(AppPaths.TempDirectory, $"{Guid.NewGuid():N}.png");
        var output = Path.ChangeExtension(input, target.Extension);
        try
        {
            await File.WriteAllBytesAsync(input, ToPng(image)).ConfigureAwait(false);
            await FFmpegImages.WriteAsync(input, output, arguments).ConfigureAwait(false);
            return await File.ReadAllBytesAsync(output).ConfigureAwait(false);
        }
        finally
        {
            OutputPathHelper.TryDelete(input);
            OutputPathHelper.TryDelete(output);
        }
    }
}
