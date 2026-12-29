// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Runtime.InteropServices;
using FediaMorge.Media.Interfaces.Interop;

namespace FediaMorge.Media.Helpers;

/// <summary>Creates PCM and encoded audio media types.</summary>
internal static class AudioMediaTypeFactory
{
    /// <summary>16-bit interleaved PCM.</summary>
    public static IMFMediaType CreatePcm(int channels, int sampleRate)
    {
        var blockAlignment = channels * AudioFormatConstraints.BytesPerSixteenBitSample;
        var pcmType =
            MediaFoundationRuntime.CreateMediaType(MediaFoundationGuids.AudioMajorType, MediaFoundationGuids.Pcm);
        pcmType.SetUInt32(MediaFoundationGuids.AudioBitsPerSample, AudioFormatConstraints.SixteenBits);
        pcmType.SetUInt32(MediaFoundationGuids.AudioChannelCount, channels);
        pcmType.SetUInt32(MediaFoundationGuids.AudioSampleRate, sampleRate);
        pcmType.SetUInt32(MediaFoundationGuids.AudioBlockAlignment, blockAlignment);
        pcmType.SetUInt32(MediaFoundationGuids.AudioAverageBytesPerSecond, blockAlignment * sampleRate);
        return pcmType;
    }

    /// <summary>The encoder output type for <paramref name="codec" />.</summary>
    public static IMFMediaType CreateEncoded(Guid codec, int channels, int sampleRate)
    {
        if (codec == MediaFoundationGuids.Aac) return CreateAac(channels, sampleRate);
        return codec == MediaFoundationGuids.Flac
            ? CreateFlac(channels, sampleRate)
            : FindAvailableType(codec, channels, sampleRate);
    }

    /// <summary>Lossless FLAC keeps the 16-bit PCM layout it is fed.</summary>
    private static IMFMediaType CreateFlac(int channels, int sampleRate)
    {
        var flacType =
            MediaFoundationRuntime.CreateMediaType(MediaFoundationGuids.AudioMajorType, MediaFoundationGuids.Flac);
        flacType.SetUInt32(MediaFoundationGuids.AudioBitsPerSample, AudioFormatConstraints.SixteenBits);
        flacType.SetUInt32(MediaFoundationGuids.AudioChannelCount, channels);
        flacType.SetUInt32(MediaFoundationGuids.AudioSampleRate, sampleRate);
        return flacType;
    }

    private static IMFMediaType CreateAac(int channels, int sampleRate)
    {
        var aacType =
            MediaFoundationRuntime.CreateMediaType(MediaFoundationGuids.AudioMajorType, MediaFoundationGuids.Aac);
        aacType.SetUInt32(MediaFoundationGuids.AudioBitsPerSample, AudioFormatConstraints.SixteenBits);
        aacType.SetUInt32(MediaFoundationGuids.AudioChannelCount, channels);
        aacType.SetUInt32(MediaFoundationGuids.AudioSampleRate, sampleRate);
        aacType.SetUInt32(MediaFoundationGuids.AudioAverageBytesPerSecond, MediaFoundationConstants.AacBytesPerSecond);
        return aacType;
    }

    /// <summary>MP3 and WMA encoders publish the exact output types they accept; pick the best matching one.</summary>
    private static IMFMediaType FindAvailableType(Guid codec, int channels, int sampleRate)
    {
        MediaFoundationRuntime.Check(
            MediaFoundationNative.MFTranscodeGetAudioOutputAvailableTypes(codec,
                MediaFoundationConstants.TranscodeEncoderEnumerationFlags, null, out var availableTypes),
            "No encoder for this audio format");
        try
        {
            return PickHighestBitrate(availableTypes, channels, sampleRate)
                   ?? throw new COMException(
                       $"No {MediaCodecNames.Describe(codec)} encoding for {channels} channels at {sampleRate} Hz.",
                       MediaFoundationConstants.NoMoreTypes);
        }
        finally
        {
            MediaFoundationRuntime.Release(availableTypes);
        }
    }

    private static IMFMediaType? PickHighestBitrate(IMFCollection availableTypes, int channels, int sampleRate)
    {
        MediaFoundationRuntime.Check(availableTypes.GetElementCount(out var count), "Enumerate audio types");
        IMFMediaType? bestType = null;
        var bestBitrate = -1;
        for (var typeIndex = 0; typeIndex < count; typeIndex++)
        {
            MediaFoundationRuntime.Check(availableTypes.GetElement(typeIndex, out var element), "Read audio type");
            var candidate = (IMFMediaType)element;
            var bitrate = candidate.GetUInt32OrDefault(MediaFoundationGuids.AudioAverageBytesPerSecond);
            var matches = candidate.GetUInt32OrDefault(MediaFoundationGuids.AudioChannelCount) == channels
                          && candidate.GetUInt32OrDefault(MediaFoundationGuids.AudioSampleRate) == sampleRate
                          && bitrate > bestBitrate
                          && bitrate <= MediaFoundationConstants.MaximumAudioBytesPerSecond;

            if (!matches)
            {
                MediaFoundationRuntime.Release(candidate);
                continue;
            }

            MediaFoundationRuntime.Release(bestType);
            bestType = candidate;
            bestBitrate = bitrate;
        }

        return bestType;
    }
}
