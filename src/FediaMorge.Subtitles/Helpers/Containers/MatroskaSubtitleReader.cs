// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Buffers.Binary;

namespace FediaMorge.Subtitles.Helpers.Containers;

/// <summary>
///     Minimal Matroska/WebM reader that lists text subtitle tracks and extracts their cues.
///     Only the elements needed for subtitles are interpreted; everything else is skipped by size.
/// </summary>
internal static class MatroskaSubtitleReader
{
    private const int ReadBufferSize = 1 << 16;
    private const long ProgressReportInterval = 32L << 20; // report every 32 MB

    /// <summary>True when the file starts with the EBML magic number.</summary>
    public static bool IsMatroska(string path)
    {
        try
        {
            using var stream = File.OpenRead(path);
            Span<byte> header = stackalloc byte[sizeof(uint)];
            return stream.Read(header) == header.Length &&
                   BinaryPrimitives.ReadUInt32BigEndian(header) == MatroskaElementIds.EbmlHeader;
        }
        catch (IOException)
        {
            return false;
        }
    }

    /// <summary>Lists the text subtitle tracks (image-based PGS/VobSub tracks are not returned).</summary>
    public static IReadOnlyList<ContainerSubtitleTrack> ListTracks(string path)
    {
        using var stream = OpenShared(path);
        var reader = new EbmlReader(stream);
        if (FindSegment(reader) is not { } segment) return [];

        foreach (var element in reader.Children(segment))
        {
            if (element.Id == MatroskaElementIds.Tracks)
            {
                return MatroskaTrackReader.Read(reader, element).Where(track => track.IsTextSubtitle)
                    .Select(track => track.ToContainerTrack()).ToList();
            }

            if (element.Id == MatroskaElementIds.Cluster) break; // Tracks always precede clusters
            reader.Skip(element);
        }

        return [];
    }

    /// <summary>Extracts all cues of one subtitle track. The whole file is scanned, so run this in the background.</summary>
    public static List<SubtitleCue> ExtractCues(string path, long trackNumber, IProgress<double>? progress,
        CancellationToken cancellationToken)
    {
        using var stream = OpenShared(path);
        var reader = new EbmlReader(stream);
        var segment = FindSegment(reader) ?? throw new InvalidDataException("Not a Matroska file.");

        var timestampScale = MatroskaElementIds.DefaultTimestampScale;
        MatroskaTrackEntry? track = null;
        var cues = new List<SubtitleCue>();
        var lastReportedPosition = 0L;

        foreach (var element in reader.Children(segment))
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (element.Id == MatroskaElementIds.Info) timestampScale = ReadTimestampScale(reader, element);
            else if (element.Id == MatroskaElementIds.Tracks)
                track = MatroskaTrackReader.Read(reader, element).FirstOrDefault(entry => entry.Number == trackNumber);
            else if (element.Id == MatroskaElementIds.Cluster && track is not null)
                new MatroskaClusterReader(reader, track, timestampScale).Read(element, cues);
            else reader.Skip(element);

            if (progress is not null && stream.Position - lastReportedPosition > ProgressReportInterval)
            {
                lastReportedPosition = stream.Position;
                progress.Report((double)stream.Position / stream.Length);
            }
        }

        if (track is null) throw new InvalidDataException($"Track {trackNumber} was not found.");
        progress?.Report(1);
        return SubtitleCueList.Normalize(cues);
    }

    private static FileStream OpenShared(string path)
    {
        return new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite, ReadBufferSize);
    }

    private static EbmlElement? FindSegment(EbmlReader reader)
    {
        foreach (var element in reader.TopLevel())
        {
            if (element.Id == MatroskaElementIds.Segment) return element;
            reader.Skip(element);
        }

        return null;
    }

    private static long ReadTimestampScale(EbmlReader reader, EbmlElement info)
    {
        var timestampScale = MatroskaElementIds.DefaultTimestampScale;
        foreach (var child in reader.Children(info))
        {
            if (child.Id == MatroskaElementIds.TimestampScale) timestampScale = (long)reader.ReadUnsigned(child);
            else reader.Skip(child);
        }

        return timestampScale;
    }
}
