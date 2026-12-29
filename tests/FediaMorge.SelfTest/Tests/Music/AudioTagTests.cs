// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Text;
using FediaMorge.Music.Helpers.Streaming;
using FediaMorge.Music.Services;
using FediaMorge.SelfTest.Helpers;

namespace FediaMorge.SelfTest.Tests.Music;

/// <summary>ID3v2/ID3v1/FLAC tag reading and Icecast "now playing" parsing.</summary>
internal static class AudioTagTests
{
    private static readonly byte[] FakeCover = [0x89, (byte)'P', (byte)'N', (byte)'G', 1, 2, 3, 4];

    [SelfTest]
    public static void ReadsId3v23WithUtf16TextGenreNumberAndFrontCover()
    {
        var path = TestFiles.PathFor("tagged-v23.mp3");
        File.WriteAllBytes(path, AudioTagTestWriter.Id3v23("Привет мир", "Ünïcødé Artist", FakeCover));
        var tags = AudioTagService.ReadEmbeddedTags(path);
        Check.Equal("Привет мир", tags.Title, "UTF-16 title");
        Check.Equal("Ünïcødé Artist", tags.Artist, "UTF-16 artist");
        Check.Equal("Rock", tags.Genre, "ID3v1 genre number");
        Check.SequenceEqual(FakeCover, tags.CoverArt, "front cover bytes");
    }

    [SelfTest]
    public static void ReadsId3v24WithUtf8AndSynchsafeSizes()
    {
        var path = TestFiles.PathFor("tagged-v24.mp3");
        File.WriteAllBytes(path, AudioTagTestWriter.Id3v24("日本語のタイトル", "Album", "2024-05-01"));
        var tags = AudioTagService.ReadEmbeddedTags(path);
        Check.Equal("日本語のタイトル", tags.Title, "UTF-8 title");
        Check.Equal("Album", tags.Album, "album");
        Check.Equal("2024-05-01", tags.Year, "recording date");
    }

    [SelfTest]
    public static void ReadsId3v1AtTheEndOfTheFile()
    {
        var tag = new byte[128];
        Encoding.Latin1.GetBytes("TAG").CopyTo(tag, 0);
        Encoding.Latin1.GetBytes("Old Song").CopyTo(tag, 3);
        Encoding.Latin1.GetBytes("Old Artist").CopyTo(tag, 33);
        Encoding.Latin1.GetBytes("1999").CopyTo(tag, 93);
        tag[126] = 7; // ID3v1.1 track number (byte 125 stays zero)
        tag[127] = 8; // genre 8 = Jazz
        var path = TestFiles.PathFor("tagged-v1.mp3");
        File.WriteAllBytes(path, [0xFF, 0xFB, 0x90, 0x00, .. tag]);

        var tags = AudioTagService.ReadEmbeddedTags(path);
        Check.Equal("Old Song", tags.Title, "title");
        Check.Equal("1999", tags.Year, "year");
        Check.Equal("7", tags.TrackNumber, "track");
        Check.Equal("Jazz", tags.Genre, "genre");
    }

    [SelfTest]
    public static void ReadsFlacCommentsPictureAndDuration()
    {
        var path = TestFiles.PathFor("tagged.flac");
        File.WriteAllBytes(path, AudioTagTestWriter.Flac("Flac Title", "Flac Artist", FakeCover));
        var tags = AudioTagService.ReadEmbeddedTags(path);
        Check.Equal("Flac Title", tags.Title, "title");
        Check.Equal("Flac Artist", tags.Artist, "lower-case key");
        Check.Equal(10.0, tags.DurationSeconds, "duration from STREAMINFO");
        Check.SequenceEqual(FakeCover, tags.CoverArt, "picture block");
    }

    [SelfTest]
    public static void ParsesIcecastStreamTitles()
    {
        byte[] block = [.. "StreamTitle='Daft Punk - Around the World';StreamUrl='';"u8, 0, 0, 0];
        Check.Equal("Daft Punk - Around the World", IcyMetadataParser.ReadStreamTitle(block), "UTF-8 title");
        Check.Equal("Café", IcyMetadataParser.ReadStreamTitle(Encoding.Latin1.GetBytes("StreamTitle='Café';")),
            "Latin-1 fallback");
        Check.Equal("It's", IcyMetadataParser.ReadStreamTitle("StreamTitle='It's';"u8), "apostrophe inside the title");
        Check.Equal(null, IcyMetadataParser.ReadStreamTitle("StreamUrl='x';"u8), "no title");
    }
}
