// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Text;

namespace FediaMorge.Subtitles.Helpers.Containers;

/// <summary>
///     Minimal ISO-BMFF (MP4/MOV/M4V) reader for timed-text tracks: 3GPP "tx3g" (mov_text) and WebVTT "wvtt".
/// </summary>
internal static class Mp4SubtitleReader
{
    private const int BoxHeaderSize = 8;
    private const int TextLengthPrefixSize = 2;
    private static readonly HashSet<string> FirstBoxTypes = ["ftyp", "moov", "mdat", "wide", "free", "skip"];

    /// <summary>True when the file starts with a recognizable top-level box.</summary>
    public static bool IsMp4(string path)
    {
        try
        {
            using var stream = File.OpenRead(path);
            Span<byte> header = stackalloc byte[BoxHeaderSize];
            if (stream.Read(header) != BoxHeaderSize) return false;
            return FirstBoxTypes.Contains(Encoding.ASCII.GetString(header[sizeof(uint)..]));
        }
        catch (IOException)
        {
            return false;
        }
    }

    /// <summary>Lists the text subtitle tracks.</summary>
    public static IReadOnlyList<ContainerSubtitleTrack> ListTracks(string path)
    {
        using var stream = OpenShared(path);
        return ReadTextTracks(stream)
            .Select(track =>
                new ContainerSubtitleTrack(track.TrackId, track.SampleFormat, track.Language, track.Name,
                    track.IsEnabled))
            .ToList();
    }

    /// <summary>Extracts every cue of the track with <paramref name="trackId" />.</summary>
    public static List<SubtitleCue> ExtractCues(string path, long trackId, CancellationToken cancellationToken)
    {
        using var stream = OpenShared(path);
        var track = ReadTextTracks(stream).FirstOrDefault(candidate => candidate.TrackId == trackId)
                    ?? throw new InvalidDataException($"Track {trackId} was not found.");

        var cues = new List<SubtitleCue>();
        var offsets = track.ResolveSampleOffsets();
        var sampleIndex = 0;
        long sampleStart = 0;

        foreach (var (sampleCount, sampleDuration) in track.TimeToSample)
        {
            for (var run = 0; run < sampleCount && sampleIndex < track.SampleSizes.Count; run++, sampleIndex++)
            {
                cancellationToken.ThrowIfCancellationRequested();
                var start = sampleStart;
                sampleStart += sampleDuration;

                // Samples of two bytes or less are empty "gap" samples between cues.
                if (track.SampleSizes[sampleIndex] <= TextLengthPrefixSize || sampleIndex >= offsets.Count) continue;
                var text = Mp4SampleDecoder.Decode(
                    ReadSample(stream, offsets[sampleIndex], track.SampleSizes[sampleIndex]), track.SampleFormat);
                if (!string.IsNullOrWhiteSpace(text))
                    cues.Add(new SubtitleCue(track.ToTime(start), track.ToTime(sampleStart), text));
            }
        }

        return SubtitleCueList.Normalize(cues);
    }

    private static FileStream OpenShared(string path)
    {
        return new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
    }

    private static byte[] ReadSample(Stream stream, long offset, int size)
    {
        var buffer = new byte[size];
        stream.Position = offset;
        stream.ReadExactly(buffer);
        return buffer;
    }

    private static List<Mp4TextTrack> ReadTextTracks(Stream stream)
    {
        var parser = new Mp4TrackParser(stream);
        var movieBoxes = Mp4BoxReader.ReadBoxes(stream, 0, stream.Length).Where(box => box.Type == "moov");
        return movieBoxes
            .SelectMany(movie => Mp4BoxReader.ReadBoxes(stream, movie.PayloadStart, movie.PayloadSize))
            .Where(box => box.Type == "trak")
            .Select(parser.Parse)
            .Where(track => track.IsTextSubtitle)
            .ToList();
    }
}
