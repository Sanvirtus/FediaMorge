// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Subtitles.Helpers.Containers;

/// <summary>Reads the Tracks element of a Matroska file.</summary>
internal static class MatroskaTrackReader
{
    /// <summary>Reads every TrackEntry inside <paramref name="tracksElement" />.</summary>
    public static List<MatroskaTrackEntry> Read(EbmlReader reader, EbmlElement tracksElement)
    {
        var tracks = new List<MatroskaTrackEntry>();
        foreach (var entryElement in reader.Children(tracksElement))
        {
            if (entryElement.Id == MatroskaElementIds.TrackEntry) tracks.Add(ReadEntry(reader, entryElement));
            else reader.Skip(entryElement);
        }

        return tracks;
    }

    private static MatroskaTrackEntry ReadEntry(EbmlReader reader, EbmlElement entryElement)
    {
        var track = new MatroskaTrackEntry();
        foreach (var field in reader.Children(entryElement))
        {
            switch (field.Id)
            {
                case MatroskaElementIds.TrackNumber: track.Number = (long)reader.ReadUnsigned(field); break;
                case MatroskaElementIds.TrackType: track.Type = (int)reader.ReadUnsigned(field); break;
                case MatroskaElementIds.CodecId: track.Codec = reader.ReadString(field); break;
                case MatroskaElementIds.Language: track.Language ??= reader.ReadString(field); break;
                case MatroskaElementIds.LanguageBcp47:
                    track.Language = reader.ReadString(field); break; // takes precedence
                case MatroskaElementIds.Name: track.Name = reader.ReadString(field); break;
                case MatroskaElementIds.FlagDefault: track.IsDefault = reader.ReadUnsigned(field) != 0; break;
                default: reader.Skip(field); break;
            }
        }

        return track;
    }
}
