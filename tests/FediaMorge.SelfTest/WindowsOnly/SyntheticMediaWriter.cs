// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Runtime.InteropServices;
using FediaMorge.Media.Helpers;
using FediaMorge.Media.Interfaces.Interop;

namespace FediaMorge.SelfTest.WindowsOnly;

/// <summary>
///     Creates a small MP4 test clip with Media Foundation: an animated 320×240 H.264 video track plus two AAC audio
///     tracks (mono 44.1 kHz and stereo 48 kHz sine tones), so the video pipeline can be tested without sample files.
/// </summary>
internal static class SyntheticMediaWriter
{
    public const int Width = 320;
    public const int Height = 240;
    private const int FramesPerSecond = 30;
    private const int VideoBitrate = 1_000_000;
    private const int BytesPerPixel = 4;
    private const int AudioChunkMilliseconds = 100;
    private const short ToneAmplitude = 8000;

    /// <summary>Writes a clip of <paramref name="seconds" /> seconds to <paramref name="path" />.</summary>
    public static void Write(string path, int seconds)
    {
        MediaFoundationRuntime.EnsureStarted();
        MediaFoundationRuntime.Check(
            MediaFoundationNative.MFCreateSinkWriterFromURL(path, IntPtr.Zero, null, out var writer), "Create writer");
        try
        {
            var videoStream = AddVideoStream(writer);
            var monoStream = AddAudioStream(writer, 1, 44100);
            var stereoStream = AddAudioStream(writer, 2, 48000);
            MediaFoundationRuntime.Check(writer.BeginWriting(), "Begin writing");

            // Streams are interleaved second by second: the sink writer stalls on long clips when one stream runs far ahead.
            for (var second = 0; second < seconds; second++)
            {
                for (var frame = second * FramesPerSecond; frame < (second + 1) * FramesPerSecond; frame++)
                    WriteVideoFrame(writer, videoStream, frame);
                WriteToneSecond(writer, monoStream, 1, 44100, 440, second);
                WriteToneSecond(writer, stereoStream, 2, 48000, 880, second);
            }

            MediaFoundationRuntime.Check(writer.FinalizeWriting(), "Finalize");
        }
        finally
        {
            MediaFoundationRuntime.Release(writer);
        }
    }

    private static int AddVideoStream(IMFSinkWriter writer)
    {
        var output =
            MediaFoundationRuntime.CreateMediaType(MediaFoundationGuids.VideoMajorType, MediaFoundationGuids.H264);
        output.SetUInt32(MediaFoundationGuids.AverageBitrate, VideoBitrate);
        output.SetUInt32(MediaFoundationGuids.InterlaceMode, MediaFoundationConstants.ProgressiveVideo);
        output.SetPair(MediaFoundationGuids.FrameSize, Width, Height);
        output.SetPair(MediaFoundationGuids.FrameRate, FramesPerSecond, 1);
        output.SetPair(MediaFoundationGuids.PixelAspectRatio, 1, 1);
        MediaFoundationRuntime.Check(writer.AddStream(output, out var streamIndex), "Add video");

        var input = MediaFoundationRuntime.CreateMediaType(MediaFoundationGuids.VideoMajorType,
            MediaFoundationGuids.Rgb32);
        input.SetUInt32(MediaFoundationGuids.InterlaceMode, MediaFoundationConstants.ProgressiveVideo);
        input.SetUInt32(MediaFoundationGuids.DefaultStride, Width * BytesPerPixel);
        input.SetPair(MediaFoundationGuids.FrameSize, Width, Height);
        input.SetPair(MediaFoundationGuids.FrameRate, FramesPerSecond, 1);
        input.SetPair(MediaFoundationGuids.PixelAspectRatio, 1, 1);
        MediaFoundationRuntime.Check(writer.SetInputMediaType(streamIndex, input, null), "Video input type");
        return streamIndex;
    }

    private static int AddAudioStream(IMFSinkWriter writer, int channels, int sampleRate)
    {
        var output = AudioMediaTypeFactory.CreateEncoded(MediaFoundationGuids.Aac, channels, sampleRate);
        MediaFoundationRuntime.Check(writer.AddStream(output, out var streamIndex), "Add audio");
        MediaFoundationRuntime.Check(
            writer.SetInputMediaType(streamIndex, AudioMediaTypeFactory.CreatePcm(channels, sampleRate), null),
            "Audio input type");
        return streamIndex;
    }

    /// <summary>A diagonal color gradient that scrolls one pixel per frame.</summary>
    private static void WriteVideoFrame(IMFSinkWriter writer, int streamIndex, int frame)
    {
        var pixels = new byte[Width * Height * BytesPerPixel];
        for (var row = 0; row < Height; row++)
        {
            for (var column = 0; column < Width; column++)
            {
                var offset = (row * Width + column) * BytesPerPixel;
                pixels[offset] = (byte)(column + frame);
                pixels[offset + 1] = (byte)(row * 2);
                pixels[offset + 2] = (byte)(255 - column);
                pixels[offset + 3] = 255;
            }
        }

        var frameDuration = MediaFoundationConstants.TicksPerSecond / FramesPerSecond;
        WriteSample(writer, streamIndex, pixels, frame * frameDuration, frameDuration);
    }

    private static void WriteToneSecond(IMFSinkWriter writer, int streamIndex, int channels, int sampleRate,
        double frequency, int second)
    {
        var framesPerChunk = sampleRate * AudioChunkMilliseconds / 1000;
        for (var firstFrame = second * sampleRate; firstFrame < (second + 1) * sampleRate; firstFrame += framesPerChunk)
        {
            var chunk = new short[framesPerChunk * channels];
            for (var frame = 0; frame < framesPerChunk; frame++)
            {
                var sample =
                    (short)(ToneAmplitude * Math.Sin(2 * Math.PI * frequency * (firstFrame + frame) / sampleRate));
                for (var channel = 0; channel < channels; channel++) chunk[frame * channels + channel] = sample;
            }

            var bytes = MemoryMarshal.AsBytes(chunk.AsSpan()).ToArray();
            var start = firstFrame * MediaFoundationConstants.TicksPerSecond / sampleRate;
            WriteSample(writer, streamIndex, bytes, start,
                framesPerChunk * MediaFoundationConstants.TicksPerSecond / sampleRate);
        }
    }

    private static void WriteSample(IMFSinkWriter writer, int streamIndex, byte[] data, long time, long duration)
    {
        MediaFoundationRuntime.Check(MediaFoundationNative.MFCreateMemoryBuffer(data.Length, out var buffer),
            "Create buffer");
        MediaFoundationRuntime.Check(buffer.Lock(out var memory, out _, out _), "Lock buffer");
        Marshal.Copy(data, 0, memory, data.Length);
        buffer.Unlock();
        buffer.SetCurrentLength(data.Length);

        MediaFoundationRuntime.Check(MediaFoundationNative.MFCreateSample(out var sample), "Create sample");
        sample.AddBuffer(buffer);
        sample.SetSampleTime(time);
        sample.SetSampleDuration(duration);
        MediaFoundationRuntime.Check(writer.WriteSample(streamIndex, sample), "Write sample");
        MediaFoundationRuntime.Release(sample);
        MediaFoundationRuntime.Release(buffer);
    }
}
