// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Subtitles.Helpers.Containers;

/// <summary>Matroska element ids used by FediaMorge (see the Matroska specification, RFC 9559).</summary>
internal static class MatroskaElementIds
{
    public const uint EbmlHeader = 0x1A45DFA3;
    public const uint Segment = 0x18538067;
    public const uint SeekHead = 0x114D9B74;
    public const uint Info = 0x1549A966;
    public const uint TimestampScale = 0x2AD7B1;
    public const uint Tracks = 0x1654AE6B;
    public const uint TrackEntry = 0xAE;
    public const uint TrackNumber = 0xD7;
    public const uint TrackType = 0x83;
    public const uint CodecId = 0x86;
    public const uint Language = 0x22B59C;
    public const uint LanguageBcp47 = 0x22B59D;
    public const uint Name = 0x536E;
    public const uint FlagDefault = 0x88;
    public const uint Cluster = 0x1F43B675;
    public const uint ClusterTimestamp = 0xE7;
    public const uint SimpleBlock = 0xA3;
    public const uint BlockGroup = 0xA0;
    public const uint Block = 0xA1;
    public const uint BlockDuration = 0x9B;
    public const uint Cues = 0x1C53BB6B;
    public const uint Chapters = 0x1043A770;
    public const uint Tags = 0x1254C367;
    public const uint Attachments = 0x1941A469;

    /// <summary>TrackType value of subtitle tracks.</summary>
    public const int SubtitleTrackType = 0x11;

    /// <summary>Default TimestampScale: one tick = 1,000,000 ns = 1 ms.</summary>
    public const long DefaultTimestampScale = 1_000_000;

    /// <summary>Elements that live directly inside a Segment (used to detect the end of unknown-size clusters).</summary>
    public static readonly IReadOnlySet<uint> SegmentChildren = new HashSet<uint>
    {
        SeekHead, Info, Tracks, Cluster, Cues, Chapters, Tags, Attachments
    };
}
