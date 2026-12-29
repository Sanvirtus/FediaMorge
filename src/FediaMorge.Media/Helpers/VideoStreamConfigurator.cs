// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Media.Interfaces.Interop;

namespace FediaMorge.Media.Helpers;

/// <summary>Connects the source reader's video stream to a new sink writer stream (pass-through or re-encode).</summary>
internal static class VideoStreamConfigurator
{
    private const int FallbackFrameRate = 30;
    private const int MinimumBitrate = 500_000;
    private const int MaximumBitrate = 40_000_000;
    private const double MaximumFramesPerSecond = 120;

    // Bits per pixel per frame: a quality-oriented heuristic per codec (HEVC is ~40% more efficient than H.264).
    private const double H264BitsPerPixel = 0.1;
    private const double HevcBitsPerPixel = 0.06;
    private const double WmvBitsPerPixel = 0.15;

    /// <summary>Adds the video stream to the writer and returns the writer stream index.</summary>
    public static int Configure(IMFSourceReader reader, IMFSinkWriter writer, StreamDescription video, Guid targetCodec,
        bool allowStreamCopy)
    {
        MediaFoundationRuntime.Check(reader.SetStreamSelection(video.Index, true), "Select video");
        return allowStreamCopy && video.Subtype == targetCodec
            ? ConfigurePassThrough(reader, writer, video.Index)
            : ConfigureReEncode(reader, writer, video.Index, targetCodec);
    }

    /// <summary>The compressed samples are muxed unchanged.</summary>
    private static int ConfigurePassThrough(IMFSourceReader reader, IMFSinkWriter writer, int streamIndex)
    {
        MediaFoundationRuntime.Check(reader.GetNativeMediaType(streamIndex, 0, out var nativeType),
            "Read video format");
        try
        {
            MediaFoundationRuntime.Check(reader.SetCurrentMediaType(streamIndex, IntPtr.Zero, nativeType),
                "Configure video pass-through");
            MediaFoundationRuntime.Check(writer.AddStream(nativeType, out var writerIndex), "Add video stream");
            MediaFoundationRuntime.Check(writer.SetInputMediaType(writerIndex, nativeType, null),
                "Configure video pass-through");
            return writerIndex;
        }
        finally
        {
            MediaFoundationRuntime.Release(nativeType);
        }
    }

    /// <summary>Decodes to NV12 (accepted by every Windows video encoder) and encodes to the target codec.</summary>
    private static int ConfigureReEncode(IMFSourceReader reader, IMFSinkWriter writer, int streamIndex,
        Guid targetCodec)
    {
        var decodedType =
            MediaFoundationRuntime.CreateMediaType(MediaFoundationGuids.VideoMajorType, MediaFoundationGuids.Nv12);
        try
        {
            MediaFoundationRuntime.Check(reader.SetCurrentMediaType(streamIndex, IntPtr.Zero, decodedType),
                "This video codec cannot be decoded by Windows");
        }
        finally
        {
            MediaFoundationRuntime.Release(decodedType);
        }

        MediaFoundationRuntime.Check(reader.GetCurrentMediaType(streamIndex, out var currentType),
            "Read decoded format");
        var outputType = CreateEncodedType(currentType, targetCodec);
        try
        {
            MediaFoundationRuntime.Check(writer.AddStream(outputType, out var writerIndex),
                "This video encoder is not available");
            MediaFoundationRuntime.Check(writer.SetInputMediaType(writerIndex, currentType, null),
                "The encoder rejected the video format");
            return writerIndex;
        }
        finally
        {
            MediaFoundationRuntime.Release(outputType);
            MediaFoundationRuntime.Release(currentType);
        }
    }

    private static IMFMediaType CreateEncodedType(IMFMediaType decodedType, Guid targetCodec)
    {
        var (width, height) = decodedType.GetPair(MediaFoundationGuids.FrameSize);
        var (rateNumerator, rateDenominator) = decodedType.GetPair(MediaFoundationGuids.FrameRate);
        if (rateNumerator <= 0 || rateDenominator <= 0)
        {
            (rateNumerator, rateDenominator) = (FallbackFrameRate, 1);
            decodedType.SetPair(MediaFoundationGuids.FrameRate, rateNumerator, rateDenominator);
        }

        var outputType = MediaFoundationRuntime.CreateMediaType(MediaFoundationGuids.VideoMajorType, targetCodec);
        outputType.SetPair(MediaFoundationGuids.FrameSize, width, height);
        outputType.SetPair(MediaFoundationGuids.FrameRate, rateNumerator, rateDenominator);
        outputType.SetPair(MediaFoundationGuids.PixelAspectRatio, 1, 1);
        outputType.SetUInt32(MediaFoundationGuids.InterlaceMode, MediaFoundationConstants.ProgressiveVideo);
        outputType.SetUInt32(MediaFoundationGuids.AverageBitrate,
            EstimateBitrate(width, height, (double)rateNumerator / rateDenominator, targetCodec));
        if (targetCodec == MediaFoundationGuids.H264)
            outputType.SetUInt32(MediaFoundationGuids.VideoProfile, MediaFoundationConstants.H264HighProfile);
        return outputType;
    }

    private static int EstimateBitrate(int width, int height, double framesPerSecond, Guid codec)
    {
        var bitsPerPixel = codec == MediaFoundationGuids.Hevc ? HevcBitsPerPixel :
            codec == MediaFoundationGuids.Wmv3 ? WmvBitsPerPixel : H264BitsPerPixel;
        var bitrate = width * height * Math.Clamp(framesPerSecond, 1, MaximumFramesPerSecond) * bitsPerPixel;
        return (int)Math.Clamp(bitrate, MinimumBitrate, MaximumBitrate);
    }
}
