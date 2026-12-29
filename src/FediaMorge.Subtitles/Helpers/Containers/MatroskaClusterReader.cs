// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Subtitles.Helpers.Containers;

/// <summary>Collects the subtitle cues of one track from a Matroska Cluster.</summary>
internal sealed class MatroskaClusterReader(EbmlReader reader, MatroskaTrackEntry track, long timestampScale)
{
    /// <summary>Reads every block of <paramref name="cluster" /> that belongs to the track.</summary>
    public void Read(EbmlElement cluster, List<SubtitleCue> cues)
    {
        long clusterTimestamp = 0;
        foreach (var child in reader.Children(cluster, MatroskaElementIds.SegmentChildren))
        {
            switch (child.Id)
            {
                case MatroskaElementIds.ClusterTimestamp:
                    clusterTimestamp = (long)reader.ReadUnsigned(child);
                    break;
                case MatroskaElementIds.SimpleBlock:
                    AddCue(ReadSimpleBlock(child, clusterTimestamp), cues);
                    break;
                case MatroskaElementIds.BlockGroup:
                    AddCue(ReadBlockGroup(child, clusterTimestamp), cues);
                    break;
                default:
                    reader.Skip(child);
                    break;
            }
        }
    }

    private static void AddCue(SubtitleCue? cue, List<SubtitleCue> cues)
    {
        if (cue is not null) cues.Add(cue);
    }

    /// <summary>Peeks at the track number first so video/audio payloads are skipped without being read.</summary>
    private SubtitleCue? ReadSimpleBlock(EbmlElement element, long clusterTimestamp)
    {
        var blockStart = reader.Position;
        var trackNumber = reader.ReadVariableInteger(out _, false);
        if (trackNumber != track.Number)
        {
            reader.Seek(element.DataEnd);
            return null;
        }

        reader.Seek(blockStart);
        return MatroskaBlockParser.Parse(reader.ReadBytes(element), null, track, clusterTimestamp, timestampScale);
    }

    /// <summary>A BlockGroup holds a Block plus optional BlockDuration (subtitles usually use this form).</summary>
    private SubtitleCue? ReadBlockGroup(EbmlElement group, long clusterTimestamp)
    {
        byte[]? blockData = null;
        long? duration = null;
        foreach (var child in reader.Children(group))
        {
            if (child.Id == MatroskaElementIds.Block) blockData = reader.ReadBytes(child);
            else if (child.Id == MatroskaElementIds.BlockDuration) duration = (long)reader.ReadUnsigned(child);
            else reader.Skip(child);
        }

        return blockData is null
            ? null
            : MatroskaBlockParser.Parse(blockData, duration, track, clusterTimestamp, timestampScale);
    }
}
