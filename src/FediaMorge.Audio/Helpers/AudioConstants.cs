// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Audio.Helpers;

/// <summary>The one sample layout used: stereo, 16 bits.</summary>
public static class AudioConstants
{
    public const int Channels = 2;
    public const int BitsPerSample = 16;
    public const int BytesPerFrame = Channels * sizeof(short);

    /// <summary>Blocks a device keeps queued; with <see cref="BlockMilliseconds" /> this is the delay to the ear.</summary>
    internal const int QueuedBlocks = 4;

    internal const int BlockMilliseconds = 40;
    internal const int MillisecondsPerSecond = 1000;

    /// <summary>The samples (both channels) in one queued block.</summary>
    internal static int BlockSamples(int sampleRate)
    {
        return sampleRate * BlockMilliseconds / MillisecondsPerSecond * Channels;
    }
}
