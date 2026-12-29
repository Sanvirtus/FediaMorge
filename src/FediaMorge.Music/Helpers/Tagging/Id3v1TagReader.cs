// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Globalization;
using System.Text;

namespace FediaMorge.Music.Helpers.Tagging;

/// <summary>Reads the 128-byte ID3v1 / ID3v1.1 tag at the end of old MP3 files.</summary>
internal static class Id3v1TagReader
{
    private const int TagSize = 128;
    private const int TitleOffset = 3;
    private const int ArtistOffset = 33;
    private const int AlbumOffset = 63;
    private const int YearOffset = 93;
    private const int CommentOffset = 97;
    private const int GenreOffset = 127;
    private const int TextFieldLength = 30;
    private const int YearLength = 4;
    private const int TrackMarkerOffset = CommentOffset + 28; // ID3v1.1: a zero here means the next byte is the track
    private const int TrackOffset = CommentOffset + 29;

    /// <summary>Reads the tag from the end of <paramref name="stream" />; empty when there is none.</summary>
    public static AudioTags Read(Stream stream)
    {
        if (!stream.CanSeek || stream.Length < TagSize) return AudioTags.Empty;
        var tag = new byte[TagSize];
        stream.Seek(-TagSize, SeekOrigin.End);
        stream.ReadExactly(tag);
        if (tag[0] != (byte)'T' || tag[1] != (byte)'A' || tag[2] != (byte)'G') return AudioTags.Empty;

        var hasTrack = tag[TrackMarkerOffset] == 0 && tag[TrackOffset] != 0;
        return new AudioTags
        {
            Title = ReadField(tag, TitleOffset, TextFieldLength),
            Artist = ReadField(tag, ArtistOffset, TextFieldLength),
            Album = ReadField(tag, AlbumOffset, TextFieldLength),
            Year = ReadField(tag, YearOffset, YearLength),
            Genre = Id3GenreNames.Find(tag[GenreOffset]),
            TrackNumber = hasTrack ? tag[TrackOffset].ToString(CultureInfo.InvariantCulture) : null
        };
    }

    private static string? ReadField(byte[] tag, int offset, int length)
    {
        var text = Encoding.Latin1.GetString(tag, offset, length).TrimEnd('\0', ' ');
        var zeroIndex = text.IndexOf('\0');
        if (zeroIndex >= 0) text = text[..zeroIndex];
        return text.Length == 0 ? null : text;
    }
}
