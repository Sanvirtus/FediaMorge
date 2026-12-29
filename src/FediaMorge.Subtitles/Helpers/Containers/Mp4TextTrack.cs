// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Subtitles.Helpers.Containers;

/// <summary>A timed-text track and its sample tables, as read from an MP4 'trak' box.</summary>
internal sealed class Mp4TextTrack
{
    private const uint DefaultTimescale = 1000;

    public long TrackId { get; set; }

    /// <summary>Sample entry format: "tx3g" (mov_text) or "wvtt" (WebVTT).</summary>
    public string SampleFormat { get; set; } = string.Empty;

    public string? HandlerType { get; set; }

    public string? Language { get; set; }

    public string? Name { get; set; }

    public bool IsEnabled { get; set; } = true;

    /// <summary>Time units per second.</summary>
    public uint Timescale { get; set; } = DefaultTimescale;

    /// <summary>stts: runs of (sample count, duration per sample).</summary>
    public List<(uint SampleCount, uint SampleDuration)> TimeToSample { get; } = [];

    /// <summary>stsz: byte size of every sample.</summary>
    public List<int> SampleSizes { get; } = [];

    /// <summary>stsc: from chunk number (1-based) onward, this many samples per chunk.</summary>
    public List<(uint FirstChunk, uint SamplesPerChunk)> SampleToChunk { get; } = [];

    /// <summary>stco/co64: file offset of every chunk.</summary>
    public List<long> ChunkOffsets { get; } = [];

    /// <summary>True when the track is a text subtitle track FediaMorge can read.</summary>
    public bool IsTextSubtitle =>
        HandlerType is "sbtl" or "text" or "subt" && SampleFormat is "tx3g" or "text" or "wvtt";

    /// <summary>Resolves the absolute file offset of every sample from the chunk tables.</summary>
    public List<long> ResolveSampleOffsets()
    {
        var offsets = new List<long>(SampleSizes.Count);
        var sampleIndex = 0;
        for (var chunkIndex = 0; chunkIndex < ChunkOffsets.Count && sampleIndex < SampleSizes.Count; chunkIndex++)
        {
            var chunkNumber = (uint)chunkIndex + 1;
            var samplesInChunk = SampleToChunk.LastOrDefault(entry => entry.FirstChunk <= chunkNumber).SamplesPerChunk;
            var offset = ChunkOffsets[chunkIndex];
            for (var sampleInChunk = 0;
                 sampleInChunk < samplesInChunk && sampleIndex < SampleSizes.Count;
                 sampleInChunk++, sampleIndex++)
            {
                offsets.Add(offset);
                offset += SampleSizes[sampleIndex];
            }
        }

        return offsets;
    }

    /// <summary>Converts a time in track units to a <see cref="TimeSpan" />.</summary>
    public TimeSpan ToTime(long units)
    {
        return TimeSpan.FromTicks(units * TimeSpan.TicksPerSecond / Math.Max(1u, Timescale));
    }
}
