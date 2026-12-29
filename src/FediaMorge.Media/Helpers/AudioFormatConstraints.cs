// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Media.Helpers;

/// <summary>Channel counts and sample rates accepted by the built-in Windows audio encoders.</summary>
internal static class AudioFormatConstraints
{
    public const int Stereo = 2;
    public const int DefaultSampleRate = 48000;
    public const int CompactDiscSampleRate = 44100;
    public const int BytesPerSixteenBitSample = 2;
    public const int SixteenBits = 16;

    private static readonly int[] AacChannelCounts = [1, 2, 6];
    private static readonly int[] AacSampleRates = [44100, 48000];
    private static readonly int[] Mp3SampleRates = [32000, 44100, 48000];
    private static readonly int[] WmaSampleRates = [22050, 32000, 44100, 48000];

    /// <summary>Clamps channel count / sample rate to values the encoder for <paramref name="codec" /> supports.</summary>
    public static (int Channels, int SampleRate) ConstrainFor(Guid codec, int channels, int sampleRate)
    {
        if (codec == MediaFoundationGuids.Aac)
        {
            return (
                AacChannelCounts.Contains(channels) ? channels : Stereo,
                AacSampleRates.Contains(sampleRate) ? sampleRate : DefaultSampleRate);
        }

        var allowedRates = codec == MediaFoundationGuids.Mp3 ? Mp3SampleRates : WmaSampleRates;
        return (Math.Min(channels, Stereo), allowedRates.Contains(sampleRate) ? sampleRate : CompactDiscSampleRate);
    }
}
