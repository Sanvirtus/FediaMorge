// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Buffers.Binary;

namespace FediaMorge.Music.Helpers.Generation;

/// <summary>Converts the engine's float output to interleaved 16-bit little-endian PCM.</summary>
public static class PcmConverter
{
    /// <summary>Bytes per stereo 16-bit frame.</summary>
    public const int BytesPerFrame = MusicEngineConstants.Channels * BytesPerSample;

    /// <summary>Bytes per sample.</summary>
    public const int BytesPerSample = sizeof(short);

    /// <summary>Writes <paramref name="frames" /> frames into <paramref name="destination" />.</summary>
    public static void WriteInt16(float[] left, float[] right, int frames, Span<byte> destination)
    {
        for (var frame = 0; frame < frames; frame++)
        {
            var offset = frame * BytesPerFrame;
            BinaryPrimitives.WriteInt16LittleEndian(destination[offset..], ToInt16(left[frame]));
            BinaryPrimitives.WriteInt16LittleEndian(destination[(offset + BytesPerSample)..], ToInt16(right[frame]));
        }
    }

    private static short ToInt16(float sample)
    {
        return (short)MathF.Round(Math.Clamp(sample, -1f, 1f) * short.MaxValue);
    }
}
