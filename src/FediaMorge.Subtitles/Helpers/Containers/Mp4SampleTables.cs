// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Buffers.Binary;

namespace FediaMorge.Subtitles.Helpers.Containers;

/// <summary>
///     Parsers for the MP4 sample tables (stts, stsz, stsc, stco/co64). All start with version/flags and an entry
///     count.
/// </summary>
internal static class Mp4SampleTables
{
    private const int EntryCountOffset = 4;
    private const int FirstEntryOffset = 8;
    private const int UniformSampleSizeOffset = 4;
    private const int SampleSizeCountOffset = 8;
    private const int FirstSampleSizeOffset = 12;
    private const int TimeToSampleEntrySize = 8;
    private const int SampleToChunkEntrySize = 12;

    /// <summary>stts: (sample count, sample duration) pairs.</summary>
    public static void ReadTimeToSample(byte[] payload, Mp4TextTrack track)
    {
        var entryCount = ReadUInt32(payload, EntryCountOffset);
        for (var entry = 0; entry < entryCount; entry++)
        {
            var entryOffset = FirstEntryOffset + entry * TimeToSampleEntrySize;
            track.TimeToSample.Add((ReadUInt32(payload, entryOffset), ReadUInt32(payload, entryOffset + sizeof(uint))));
        }
    }

    /// <summary>stsz: either one uniform size for all samples or one size per sample.</summary>
    public static void ReadSampleSizes(byte[] payload, Mp4TextTrack track)
    {
        var uniformSize = ReadUInt32(payload, UniformSampleSizeOffset);
        var sampleCount = ReadUInt32(payload, SampleSizeCountOffset);
        for (var sample = 0; sample < sampleCount; sample++)
        {
            var size = uniformSize != 0
                ? uniformSize
                : ReadUInt32(payload, FirstSampleSizeOffset + sample * sizeof(uint));
            track.SampleSizes.Add((int)size);
        }
    }

    /// <summary>stsc: (first chunk, samples per chunk, sample description index) triples.</summary>
    public static void ReadSampleToChunk(byte[] payload, Mp4TextTrack track)
    {
        var entryCount = ReadUInt32(payload, EntryCountOffset);
        for (var entry = 0; entry < entryCount; entry++)
        {
            var entryOffset = FirstEntryOffset + entry * SampleToChunkEntrySize;
            track.SampleToChunk.Add((ReadUInt32(payload, entryOffset),
                ReadUInt32(payload, entryOffset + sizeof(uint))));
        }
    }

    /// <summary>stco (32-bit) or co64 (64-bit) chunk offsets.</summary>
    public static void ReadChunkOffsets(byte[] payload, Mp4TextTrack track, bool is64Bit)
    {
        var entryCount = ReadUInt32(payload, EntryCountOffset);
        var entrySize = is64Bit ? sizeof(ulong) : sizeof(uint);
        for (var entry = 0; entry < entryCount; entry++)
        {
            var entryOffset = FirstEntryOffset + entry * entrySize;
            track.ChunkOffsets.Add(is64Bit
                ? (long)BinaryPrimitives.ReadUInt64BigEndian(payload.AsSpan(entryOffset))
                : ReadUInt32(payload, entryOffset));
        }
    }

    private static uint ReadUInt32(byte[] payload, int offset)
    {
        return BinaryPrimitives.ReadUInt32BigEndian(payload.AsSpan(offset));
    }
}
