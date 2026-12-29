// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Buffers.Binary;
using System.Text;

namespace FediaMorge.Subtitles.Helpers.Containers;

/// <summary>Reads the boxes of one MP4 'trak' that matter for timed text.</summary>
internal sealed class Mp4TrackParser(Stream stream)
{
    // Full boxes start with a 1-byte version and 3 bytes of flags.
    private const int FullBoxHeaderSize = 4;
    private const int TrackEnabledFlag = 0x1;
    private const int FlagsLowByteOffset = 3;
    private const int HandlerTypeOffset = 8;
    private const int HandlerNameOffset = 24;
    private const int SampleEntryFormatOffset = 12;
    private const int FourCharacterCodeLength = 4;
    private const int PackedLanguageLetterBits = 5;
    private const int PackedLanguageLetterMask = 0x1F;
    private const int PackedLanguageLetterBase = 0x60; // stored letters are ASCII − 0x60
    private const long SmallHeaderBoxLimit = 64;

    private static readonly HashSet<string> ContainerBoxes = ["mdia", "minf", "stbl"];

    /// <summary>Parses a 'trak' payload.</summary>
    public Mp4TextTrack Parse(Mp4Box trackBox)
    {
        var track = new Mp4TextTrack();
        Walk(trackBox, track);
        return track;
    }

    private void Walk(Mp4Box parent, Mp4TextTrack track)
    {
        foreach (var box in Mp4BoxReader.ReadBoxes(stream, parent.PayloadStart, parent.PayloadSize))
        {
            if (ContainerBoxes.Contains(box.Type))
            {
                Walk(box, track);
                continue;
            }

            switch (box.Type)
            {
                case "tkhd": ReadTrackHeader(Mp4BoxReader.ReadPayload(stream, box, SmallHeaderBoxLimit), track); break;
                case "mdhd": ReadMediaHeader(Mp4BoxReader.ReadPayload(stream, box, SmallHeaderBoxLimit), track); break;
                case "hdlr": ReadHandler(Mp4BoxReader.ReadPayload(stream, box), track); break;
                case "stsd":
                    ReadSampleDescription(Mp4BoxReader.ReadPayload(stream, box, SmallHeaderBoxLimit), track); break;
                case "stts": Mp4SampleTables.ReadTimeToSample(Mp4BoxReader.ReadPayload(stream, box), track); break;
                case "stsz": Mp4SampleTables.ReadSampleSizes(Mp4BoxReader.ReadPayload(stream, box), track); break;
                case "stsc": Mp4SampleTables.ReadSampleToChunk(Mp4BoxReader.ReadPayload(stream, box), track); break;
                case "stco":
                    Mp4SampleTables.ReadChunkOffsets(Mp4BoxReader.ReadPayload(stream, box), track, false); break;
                case "co64":
                    Mp4SampleTables.ReadChunkOffsets(Mp4BoxReader.ReadPayload(stream, box), track, true); break;
            }
        }
    }

    /// <summary>tkhd: track_ID follows creation/modification times (32-bit in version 0, 64-bit in version 1).</summary>
    private static void ReadTrackHeader(byte[] payload, Mp4TextTrack track)
    {
        var isVersion1 = payload[0] == 1;
        var trackIdOffset = FullBoxHeaderSize + (isVersion1 ? 2 * sizeof(ulong) : 2 * sizeof(uint));
        track.TrackId = BinaryPrimitives.ReadUInt32BigEndian(payload.AsSpan(trackIdOffset));
        track.IsEnabled = (payload[FlagsLowByteOffset] & TrackEnabledFlag) != 0;
    }

    /// <summary>mdhd: timescale after the two timestamps, then duration, then the packed ISO-639-2 language.</summary>
    private static void ReadMediaHeader(byte[] payload, Mp4TextTrack track)
    {
        var isVersion1 = payload[0] == 1;
        var timeFieldSize = isVersion1 ? sizeof(ulong) : sizeof(uint);
        var timescaleOffset = FullBoxHeaderSize + 2 * timeFieldSize;
        track.Timescale = BinaryPrimitives.ReadUInt32BigEndian(payload.AsSpan(timescaleOffset));

        var languageOffset = timescaleOffset + sizeof(uint) + timeFieldSize;
        var packedLanguage = BinaryPrimitives.ReadUInt16BigEndian(payload.AsSpan(languageOffset));
        track.Language = UnpackLanguage(packedLanguage);
    }

    /// <summary>Three 5-bit letters, most significant first, each stored as (ASCII − 0x60).</summary>
    private static string UnpackLanguage(ushort packed)
    {
        var letters = new char[3];
        for (var letterIndex = 0; letterIndex < letters.Length; letterIndex++)
        {
            var shift = (letters.Length - 1 - letterIndex) * PackedLanguageLetterBits;
            letters[letterIndex] = (char)(((packed >> shift) & PackedLanguageLetterMask) + PackedLanguageLetterBase);
        }

        return new string(letters);
    }

    private static void ReadHandler(byte[] payload, Mp4TextTrack track)
    {
        track.HandlerType = Encoding.ASCII.GetString(payload, HandlerTypeOffset, FourCharacterCodeLength);
        if (payload.Length <= HandlerNameOffset) return;

        var name = Encoding.UTF8.GetString(payload, HandlerNameOffset, payload.Length - HandlerNameOffset)
            .Trim('\0', ' ');
        if (name.Length > 0 && !name.Contains("Handler", StringComparison.OrdinalIgnoreCase)) track.Name = name;
    }

    /// <summary>stsd: entry count, then the first sample entry whose type is the sample format.</summary>
    private static void ReadSampleDescription(byte[] payload, Mp4TextTrack track)
    {
        if (payload.Length >= SampleEntryFormatOffset + FourCharacterCodeLength)
            track.SampleFormat = Encoding.ASCII.GetString(payload, SampleEntryFormatOffset, FourCharacterCodeLength);
    }
}
