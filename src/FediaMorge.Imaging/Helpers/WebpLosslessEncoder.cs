// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Buffers.Binary;

namespace FediaMorge.Imaging.Helpers;

/// <summary>
///     A self-contained WebP lossless (VP8L) encoder written from RFC 9649.
/// </summary>
/// <remarks>
///     Windows only ships a WebP <em>decoder</em>, so FediaMorge brings its own encoder. Pipeline:
///     subtract-green transform → per-block predictor transform → LZ77 backward references →
///     length-limited canonical prefix codes (package-merge). The output is bit-exact lossless.
/// </remarks>
internal static class WebpLosslessEncoder
{
    private const int RiffSizeFieldOffset = 4;
    private const int WebpTagOffset = 8;
    private const int ChunkTagOffset = 12;
    private const int ChunkSizeFieldOffset = 16;
    private const int RiffPreambleSize = 8;
    private const int OddLengthPaddingMask = 1;

    /// <summary>Encodes <paramref name="image" /> as a lossless .webp file.</summary>
    public static byte[] Encode(RawImage image)
    {
        if (image.Width > WebpFormat.MaxDimension || image.Height > WebpFormat.MaxDimension)
        {
            throw new NotSupportedException(
                $"WebP images are limited to {WebpFormat.MaxDimension}×{WebpFormat.MaxDimension} pixels.");
        }

        // On little-endian machines BGRA bytes read as 32-bit words are exactly ARGB words.
        var argbPixels = new uint[image.Width * image.Height];
        Buffer.BlockCopy(image.Pixels, 0, argbPixels, 0, image.Pixels.Length);

        var writer = new LsbBitWriter(argbPixels.Length);
        WriteHeader(writer, image);
        var residuals = WriteTransforms(writer, argbPixels, image.Width, image.Height);
        WebpImageWriter.Write(writer, residuals, image.Width, true);
        return WrapInRiffContainer(writer.ToArray());
    }

    private static void WriteHeader(LsbBitWriter writer, RawImage image)
    {
        writer.Write(WebpFormat.Signature, 8);
        writer.Write((uint)(image.Width - 1), WebpFormat.DimensionBits);
        writer.Write((uint)(image.Height - 1), WebpFormat.DimensionBits);
        writer.Write(image.HasTransparency() ? 1u : 0u, 1); // alpha_is_used hint
        writer.Write(0, WebpFormat.VersionBits);
    }

    /// <summary>Writes the subtract-green and predictor transforms and returns the residual image to encode.</summary>
    private static uint[] WriteTransforms(LsbBitWriter writer, uint[] argbPixels, int width, int height)
    {
        writer.Write(1, 1); // a transform follows
        writer.Write(WebpFormat.SubtractGreenTransform, WebpFormat.TransformTypeBits);
        WebpTransforms.SubtractGreen(argbPixels);

        writer.Write(1, 1); // another transform follows
        writer.Write(WebpFormat.PredictorTransform, WebpFormat.TransformTypeBits);
        writer.Write(WebpTransforms.PredictorBlockBits - WebpFormat.BlockSizeBitsOffset, WebpFormat.BlockSizeBits);
        var (modes, residuals) = WebpTransforms.ApplyPredictor(argbPixels, width, height);
        var blocksWide = WebpTransforms.BlockCount(width, WebpTransforms.PredictorBlockBits);
        WebpImageWriter.Write(writer, modes, blocksWide, false);

        writer.Write(0, 1); // no more transforms
        return residuals;
    }

    /// <summary>"RIFF" size "WEBP" "VP8L" size data [padding byte when the data length is odd].</summary>
    private static byte[] WrapInRiffContainer(byte[] bitstream)
    {
        var paddedLength = bitstream.Length + (bitstream.Length & OddLengthPaddingMask);
        var output = new byte[WebpFormat.RiffHeaderSize + paddedLength];
        "RIFF"u8.CopyTo(output);
        BinaryPrimitives.WriteUInt32LittleEndian(output.AsSpan(RiffSizeFieldOffset),
            (uint)(output.Length - RiffPreambleSize));
        "WEBP"u8.CopyTo(output.AsSpan(WebpTagOffset));
        "VP8L"u8.CopyTo(output.AsSpan(ChunkTagOffset));
        BinaryPrimitives.WriteUInt32LittleEndian(output.AsSpan(ChunkSizeFieldOffset), (uint)bitstream.Length);
        bitstream.CopyTo(output, WebpFormat.RiffHeaderSize);
        return output;
    }
}
