// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Media.Interfaces.Interop;

namespace FediaMorge.Media.Helpers;

/// <summary>Connects one source audio stream to a new sink writer stream (pass-through or re-encode).</summary>
internal static class AudioStreamConfigurator
{
    /// <summary>Adds the audio stream to the writer and returns the writer stream index.</summary>
    public static int Configure(IMFSourceReader reader, IMFSinkWriter writer, StreamDescription audio, Guid targetCodec,
        bool allowStreamCopy)
    {
        MediaFoundationRuntime.Check(reader.SetStreamSelection(audio.Index, true), "Select audio");
        return allowStreamCopy && audio.Subtype == targetCodec
            ? ConfigurePassThrough(reader, writer, audio.Index)
            : ConfigureReEncode(reader, writer, audio.Index, targetCodec);
    }

    private static int ConfigurePassThrough(IMFSourceReader reader, IMFSinkWriter writer, int streamIndex)
    {
        MediaFoundationRuntime.Check(reader.GetNativeMediaType(streamIndex, 0, out var nativeType),
            "Read audio format");
        try
        {
            MediaFoundationRuntime.Check(reader.SetCurrentMediaType(streamIndex, IntPtr.Zero, nativeType),
                "Configure audio pass-through");
            MediaFoundationRuntime.Check(writer.AddStream(nativeType, out var writerIndex), "Add audio stream");
            MediaFoundationRuntime.Check(writer.SetInputMediaType(writerIndex, nativeType, null),
                "Configure audio pass-through");
            return writerIndex;
        }
        finally
        {
            MediaFoundationRuntime.Release(nativeType);
        }
    }

    private static int ConfigureReEncode(IMFSourceReader reader, IMFSinkWriter writer, int streamIndex,
        Guid targetCodec)
    {
        RequestDecodedPcm(reader, streamIndex, targetCodec);
        MediaFoundationRuntime.Check(reader.GetCurrentMediaType(streamIndex, out var currentType),
            "Read decoded audio format");

        var channels =
            currentType.GetUInt32OrDefault(MediaFoundationGuids.AudioChannelCount, AudioFormatConstraints.Stereo);
        var sampleRate = currentType.GetUInt32OrDefault(MediaFoundationGuids.AudioSampleRate,
            AudioFormatConstraints.DefaultSampleRate);
        var outputType = AudioMediaTypeFactory.CreateEncoded(targetCodec, channels, sampleRate);
        try
        {
            MediaFoundationRuntime.Check(writer.AddStream(outputType, out var writerIndex),
                "This audio encoder is not available");
            MediaFoundationRuntime.Check(writer.SetInputMediaType(writerIndex, currentType, null),
                "The encoder rejected the audio format");
            return writerIndex;
        }
        finally
        {
            MediaFoundationRuntime.Release(outputType);
            MediaFoundationRuntime.Release(currentType);
        }
    }

    /// <summary>
    ///     Asks the reader for 16-bit PCM in a layout the encoder accepts; the reader decodes, down-mixes and resamples.
    ///     Falls back to 48 kHz stereo when the preferred layout is refused.
    /// </summary>
    private static void RequestDecodedPcm(IMFSourceReader reader, int streamIndex, Guid targetCodec)
    {
        MediaFoundationRuntime.Check(reader.GetNativeMediaType(streamIndex, 0, out var nativeType),
            "Read audio format");
        var nativeChannels =
            nativeType.GetUInt32OrDefault(MediaFoundationGuids.AudioChannelCount, AudioFormatConstraints.Stereo);
        var nativeRate = nativeType.GetUInt32OrDefault(MediaFoundationGuids.AudioSampleRate,
            AudioFormatConstraints.DefaultSampleRate);
        MediaFoundationRuntime.Release(nativeType);

        var (channels, sampleRate) = AudioFormatConstraints.ConstrainFor(targetCodec, nativeChannels, nativeRate);
        if (TrySetPcm(reader, streamIndex, channels, sampleRate)) return;
        if (!TrySetPcm(reader, streamIndex, AudioFormatConstraints.Stereo, AudioFormatConstraints.DefaultSampleRate))
            throw new ConversionException("This audio codec cannot be decoded by Windows.");
    }

    private static bool TrySetPcm(IMFSourceReader reader, int streamIndex, int channels, int sampleRate)
    {
        var pcmType = AudioMediaTypeFactory.CreatePcm(channels, sampleRate);
        try
        {
            return reader.SetCurrentMediaType(streamIndex, IntPtr.Zero, pcmType) >= 0;
        }
        finally
        {
            MediaFoundationRuntime.Release(pcmType);
        }
    }
}
