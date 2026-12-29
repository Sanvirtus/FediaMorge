// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.FFmpeg.Helpers;

/// <summary>Reads and writes the picture formats that only ffmpeg knows here; PNG goes in and comes out.</summary>
public static class FFmpegImages
{
    /// <summary>Decodes the first picture of a file to PNG.</summary>
    public static Task<byte[]> ReadAsPngAsync(string path, CancellationToken cancellationToken = default)
    {
        return FFmpegProcess.RunAsync(FFmpegPrograms.ConverterPath,
        [
            .. InputArguments.Common, .. InputArguments.For(path), "-frames:v", "1", "-c:v", "png", "-f", "image2pipe",
            "pipe:1"
        ], cancellationToken);
    }

    /// <summary>Encodes a PNG file as <paramref name="outputPath" />; the ending chooses the format.</summary>
    public static async Task WriteAsync(string pngPath, string outputPath, IEnumerable<string> encoderArguments,
        CancellationToken cancellationToken = default)
    {
        await FFmpegProcess.RunAsync(FFmpegPrograms.ConverterPath,
        [
            .. InputArguments.Common, "-y", .. InputArguments.For(pngPath), "-frames:v", "1", .. encoderArguments,
            InputArguments.FileAddress(outputPath)
        ], cancellationToken).ConfigureAwait(false);
    }

    /// <summary>True when this ffmpeg has the encoder <paramref name="name" />.</summary>
    public static async Task<bool> HasEncoderAsync(string name)
    {
        return FFmpegPrograms.AreInstalled && (await EncoderCatalog.ReadAsync().ConfigureAwait(false)).Contains(name);
    }
}
