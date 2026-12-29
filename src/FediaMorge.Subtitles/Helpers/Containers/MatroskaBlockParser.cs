// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Buffers.Binary;
using System.Text;

namespace FediaMorge.Subtitles.Helpers.Containers;

/// <summary>Turns a Matroska (Simple)Block of a subtitle track into a cue.</summary>
internal static class MatroskaBlockParser
{
    private const int BlockHeaderAfterTrackNumber = 3; // int16 relative timestamp + flags byte
    private const int LacingFlagsMask = 0x06;
    private const long NanosecondsPerTick = 100; // TimeSpan ticks are 100 ns
    private const int AssFieldsBeforeText = 8; // ReadOrder,Layer,Style,Name,MarginL,MarginR,MarginV,Effect

    /// <summary>Parses <paramref name="block" />; returns null for blocks of other tracks or laced blocks.</summary>
    /// <param name="block">Raw block payload.</param>
    /// <param name="durationInTicks">BlockDuration in timestamp-scale units, when present.</param>
    /// <param name="track">The subtitle track being extracted.</param>
    /// <param name="clusterTimestamp">Cluster timestamp in timestamp-scale units.</param>
    /// <param name="timestampScale">Nanoseconds per timestamp unit.</param>
    public static SubtitleCue? Parse(byte[] block, long? durationInTicks, MatroskaTrackEntry track,
        long clusterTimestamp, long timestampScale)
    {
        var offset = 0;
        var trackNumber = EbmlReader.ReadVariableInteger(block, ref offset, false);
        if (trackNumber != track.Number || offset + BlockHeaderAfterTrackNumber > block.Length) return null;

        var relativeTimestamp = BinaryPrimitives.ReadInt16BigEndian(block.AsSpan(offset));
        var flags = block[offset + 2];
        offset += BlockHeaderAfterTrackNumber;
        if ((flags & LacingFlagsMask) != 0) return null; // laced blocks are never used for text subtitles

        var start = ToTimeSpan(clusterTimestamp + relativeTimestamp, timestampScale);
        var end = durationInTicks is > 0 ? start + ToTimeSpan(durationInTicks.Value, timestampScale) : start;
        var payload = Encoding.UTF8.GetString(block, offset, block.Length - offset).TrimEnd('\0');
        return new SubtitleCue(start, end, PayloadToText(payload, track.Codec));
    }

    private static TimeSpan ToTimeSpan(long units, long timestampScale)
    {
        return TimeSpan.FromTicks(units * timestampScale / NanosecondsPerTick);
    }

    private static string PayloadToText(string payload, string codec)
    {
        return codec switch
        {
            "S_TEXT/ASS" or "S_TEXT/SSA" => AssParser.ToPlainText(AssTextField(payload)),
            "S_TEXT/WEBVTT" => VttParser.CleanMarkup(payload),
            _ => payload.Replace("\r\n", "\n", StringComparison.Ordinal)
        };
    }

    /// <summary>Matroska ASS blocks store eight event fields before the dialogue text.</summary>
    private static string AssTextField(string payload)
    {
        var fields = payload.Split(',', AssFieldsBeforeText + 1);
        return fields.Length == AssFieldsBeforeText + 1 ? fields[AssFieldsBeforeText] : payload;
    }
}
