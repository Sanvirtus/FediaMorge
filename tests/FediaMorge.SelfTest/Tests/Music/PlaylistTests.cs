// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Music.Helpers.Playlists;
using FediaMorge.Music.Services;
using FediaMorge.SelfTest.Helpers;

namespace FediaMorge.SelfTest.Tests.Music;

/// <summary>Playlist formats (M3U, PLS, .fmplaylist), the playlist library and the radio station store.</summary>
internal static class PlaylistTests
{
    private static readonly Playlist Sample = new()
    {
        Name = "Evening",
        Entries =
        [
            new PlaylistEntry
            {
                Location = @"D:\Music\Band - Song.flac", Title = "Song", Artist = "Band", Album = "Record",
                DurationSeconds = 241
            },
            new PlaylistEntry
                { Location = "https://ice1.somafm.com/groovesalad-128-mp3", Title = "Groove Salad", Genre = "Ambient" }
        ]
    };

    [SelfTest]
    public static void M3uRoundTripKeepsTitlesDurationsAndStreams()
    {
        var format = new M3uPlaylistFormat();
        var text = format.Write(Sample);
        Check.That(text.StartsWith("#EXTM3U"), "extended M3U header");
        Check.That(text.Contains("#EXTINF:241,Band - Song"), "track info line");

        var read = format.Read(text, null, "fallback");
        Check.Equal("Evening", read.Name, "playlist name");
        Check.Equal(2, read.Entries.Count, "entry count");
        Check.Equal("Band", read.Entries[0].Artist, "artist");
        Check.Equal("Song", read.Entries[0].Title, "title");
        Check.Equal(241.0, read.Entries[0].DurationSeconds, "duration");
        Check.Equal(PlaylistEntryKind.Stream, read.Entries[1].Kind, "stream entry");
        Check.Equal(null, read.Entries[1].DurationSeconds, "streams have no duration (-1)");
    }

    [SelfTest]
    public static void PlainM3uResolvesRelativePathsAndFileUris()
    {
        var folder = TestFiles.PathFor("lists");
        var elsewhere = TestFiles.PathFor("two.mp3");
        var content = "\uFEFFsongs/one.mp3\r\n# a comment\r\n\r\n" + new Uri(elsewhere).AbsoluteUri +
                      "\r\nhttp://radio.example/live\r\n";
        var read = new M3uPlaylistFormat().Read(content, folder, "Mix");
        Check.Equal("Mix", read.Name, "falls back to the file name");
        Check.Equal(Path.Combine(folder, "songs", "one.mp3"), read.Entries[0].Location, "relative path");
        Check.Equal(elsewhere, read.Entries[1].Location, "file URI");
        Check.Equal("http://radio.example/live", read.Entries[2].Location, "stream address");
    }

    [SelfTest]
    public static void PlsRoundTripAndStationFiles()
    {
        var format = new PlsPlaylistFormat();
        var read = format.Read(format.Write(Sample), null, "Evening");
        Check.Equal(2, read.Entries.Count, "entry count");
        Check.Equal("Song", read.Entries[0].Title, "title");
        Check.Equal(241.0, read.Entries[0].DurationSeconds, "length");

        // A typical station file: out-of-order keys, mixed case and no titles.
        const string station =
            "[playlist]\nnumberofentries=2\nFile2=http://backup.example:8000/\nfile1=http://main.example:8000/\nLength1=-1\nVersion=2\n";
        var stations = format.Read(station, null, "Station");
        Check.Equal("http://main.example:8000/", stations.Entries[0].Location, "entries sorted by number");
        Check.Equal(2, stations.Entries.Count, "both streams");
    }

    [SelfTest]
    public static void NativePlaylistRoundTripKeepsEverything()
    {
        var format = new FediaMorgePlaylistFormat();
        var text = format.Write(Sample);
        Check.That(text.Contains("\"format\": \"FediaMorge playlist\""), "readable header");
        Check.That(text.Contains("\"kind\": \"Stream\""), "entry kind is written for people reading the file");

        var read = format.Read(text, null, "fallback");
        Check.Equal(Sample.Id, read.Id, "identity");
        Check.Equal("Record", read.Entries[0].Album, "album");
        Check.Equal("Ambient", read.Entries[1].Genre, "genre");
    }

    [SelfTest]
    public static async Task LibrarySavesLoadsRenamesAndDeletes()
    {
        var library = new PlaylistLibraryService(TestFiles.PathFor("playlist-library"));
        var playlist = new Playlist { Name = "Road trip", Entries = [.. Sample.Entries] };
        await library.SaveAsync(playlist);
        playlist.Name = "Road trip 2026";
        await library.SaveAsync(playlist);

        var loaded = (await library.LoadAllAsync()).Single(saved => saved.Id == playlist.Id);
        Check.Equal("Road trip 2026", loaded.Name, "renamed in place");
        Check.Equal(2, loaded.Entries.Count, "entries");

        library.Delete(playlist.Id);
        Check.That((await library.LoadAllAsync()).All(saved => saved.Id != playlist.Id), "deleted");
    }

    [SelfTest]
    public static async Task RadioStationsStartWithStarterListAndPersist()
    {
        var service = new RadioStationService(TestFiles.PathFor("radio-stations.json"));
        File.Delete(service.FilePath);
        Check.Equal(RadioStationService.StarterStations.Count, (await service.LoadAsync()).Count,
            "starter stations on first run");

        RadioStation[] mine =
            [new() { Name = "My station", StreamAddress = "https://example.org/stream.pls", Genre = "Jazz" }];
        await service.SaveAsync(mine);
        var loaded = await service.LoadAsync();
        Check.Equal(1, loaded.Count, "saved list replaces the starter list");
        Check.Equal(mine[0], loaded[0], "station fields");
    }
}
