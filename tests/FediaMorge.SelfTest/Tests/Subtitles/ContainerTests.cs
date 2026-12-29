// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.SelfTest.Helpers;
using FediaMorge.Subtitles.Helpers.Containers;
using static FediaMorge.SelfTest.Helpers.EbmlTestWriter;

namespace FediaMorge.SelfTest.Tests.Subtitles;

/// <summary>Embedded subtitle extraction from Matroska.</summary>
internal static class ContainerTests
{
    [SelfTest]
    public static async Task ListsAndExtractsMatroskaTextSubtitles()
    {
        var path = TestFiles.PathFor("subtitles.mkv");
        await File.WriteAllBytesAsync(path, BuildMatroska());

        var tracks = MatroskaSubtitleReader.ListTracks(path);
        Check.Equal(2, tracks.Count, "text subtitle tracks (the video track is ignored)");
        Check.Equal("ger", tracks[0].Language, "first track language");
        Check.Equal("Deutsch", tracks[0].Name, "first track name");

        var german = MatroskaSubtitleReader.ExtractCues(path, 2, null, CancellationToken.None);
        Check.Equal(2, german.Count, "German cue count (second cue lives in an unknown-size cluster)");
        Check.Equal(TimeSpan.FromMilliseconds(1500), german[0].Start, "first cue start");
        Check.Equal(TimeSpan.FromMilliseconds(3500), german[0].End, "first cue end");
        Check.Equal("Hallo Welt", german[0].Text, "first cue text");
        Check.Equal(TimeSpan.FromSeconds(10), german[1].Start, "second cue start");

        var english = MatroskaSubtitleReader.ExtractCues(path, 3, null, CancellationToken.None);
        Check.Equal("<i>Hello</i> there, friend", english.Single().Text, "ASS cue text");
    }

    [SelfTest]
    public static async Task SubtitleSourceServiceFindsEmbeddedAndSideCarTracks()
    {
        var video = TestFiles.PathFor("movie.mkv");
        await File.WriteAllBytesAsync(video, BuildMatroska());
        await File.WriteAllTextAsync(TestFiles.PathFor("movie.fr.srt"), "1\n00:00:01,000 --> 00:00:02,000\nBonjour\n");

        var tracks = await TestServices.Subtitles.DiscoverAsync(video);
        Check.Equal(3, tracks.Count, "two embedded + one side-car");
        Check.Equal("de", tracks[0].Language, "embedded language normalized to ISO 639-1");
        Check.Equal("fr", tracks[2].Language, "side-car language from file name");

        var cues = await TestServices.Subtitles.LoadAsync(video, tracks[2]);
        Check.Equal("Bonjour", cues.Single().Text, "side-car cue");
    }

    private static byte[] BuildMatroska()
    {
        var header = Element(0x1A45DFA3, Text(0x4282, "matroska"));
        var info = Element(0x1549A966, Unsigned(0x2AD7B1, 1_000_000));
        var tracks = Element(
            0x1654AE6B,
            Element(0xAE, Unsigned(0xD7, 1), Unsigned(0x83, 1), Text(0x86, "V_MPEG4/ISO/AVC")),
            Element(0xAE, Unsigned(0xD7, 2), Unsigned(0x83, 0x11), Text(0x86, "S_TEXT/UTF8"), Text(0x22B59C, "ger"),
                Text(0x536E, "Deutsch")),
            Element(0xAE, Unsigned(0xD7, 3), Unsigned(0x83, 0x11), Text(0x86, "S_TEXT/ASS")));

        var firstCluster = Element(
            0x1F43B675,
            Unsigned(0xE7, 1000),
            Element(0xA3, BlockPayload(1, 0, "fake video frame")),
            Element(0xA0, Element(0xA1, BlockPayload(2, 500, "Hallo Welt")), Unsigned(0x9B, 2000)),
            Element(0xA0, Element(0xA1, BlockPayload(3, 0, "0,0,Default,,0,0,0,,{\\i1}Hello{\\i0} there, friend")),
                Unsigned(0x9B, 1500)));

        var liveCluster = UnknownSizeElement(
            0x1F43B675,
            Unsigned(0xE7, 10_000),
            Element(0xA0, Element(0xA1, BlockPayload(2, 0, "Zweite Zeile")), Unsigned(0x9B, 1000)));

        // The segment itself also has an unknown size, as produced by live recorders.
        return [.. header, .. UnknownSizeElement(0x18538067, info, tracks, firstCluster, liveCluster)];
    }
}
