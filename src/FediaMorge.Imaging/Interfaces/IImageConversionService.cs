// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Imaging.Interfaces;

/// <summary>Decodes, encodes and converts still images with the decoders of the system and FediaMorge's own codecs.</summary>
public interface IImageConversionService
{
    /// <summary>Image targets that can be produced on this machine right now.</summary>
    IReadOnlyList<MediaFormat> GetAvailableTargets();

    /// <summary>True when an encoder for <paramref name="target" /> is available.</summary>
    bool IsTargetAvailable(MediaFormat target);

    /// <summary>Decodes the first frame of any supported image, honoring EXIF orientation.</summary>
    Task<RawImage> DecodeAsync(string path, CancellationToken cancellationToken = default);

    /// <summary>Encodes <paramref name="image" /> into <paramref name="target" />'s file format.</summary>
    Task<byte[]> EncodeAsync(RawImage image, MediaFormat target, ImageConversionOptions? options = null);

    /// <summary>Converts a file; never leaves a partial output behind on failure or cancellation.</summary>
    Task<ConversionResult> ConvertAsync(
        string inputPath,
        MediaFormat target,
        string? outputPath = null,
        ImageConversionOptions? options = null,
        IProgress<ConversionProgress>? progress = null,
        CancellationToken cancellationToken = default);
}
