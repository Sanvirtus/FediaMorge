// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Common.Helpers;
using FediaMorge.FFmpeg.Helpers;
using FediaMorge.FFmpeg.Services;
using FediaMorge.Music.Services;
using FediaMorge.SelfTest.Helpers;

namespace FediaMorge.SelfTest.Tests.FFmpeg;

/// <summary>Conversion with the ffmpeg program of the user, as on macOS and Linux.</summary>
internal static class FFmpegConversionTests
{
    private const double DurationTolerance = 0.3;

    [SelfTest]
    public static async Task ReadsTracksAndSubtitles()
    {
        FFmpegClip.Require();
        var media = await FFmpegClip.Converter.InspectAsync(FFmpegClip.Video);
        Check.Equal(FFmpegClip.Width, media.Video!.Width, "width");
        Check.Equal(FFmpegClip.Height, media.Video.Height, "height");
        Check.Equal(FFmpegClip.FrameRate, media.Video.FrameRate, "frame rate");
        Check.Equal("flac", media.Audio.Single().Codec, "audio codec");
        Check.Equal("en", media.Subtitles.Single().Language, "subtitle language");
    }

    [SelfTest]
    public static async Task ConvertsToEveryFormat()
    {
        FFmpegClip.Require();
        foreach (var target in MediaFormats.VideoTargets)
        {
            var output = OutputPath("out-" + target.Id + target.Extension);
            var options = new VideoConversionOptions
                { InputPath = FFmpegClip.Video, Target = target, OutputPath = output };
            var result = await FFmpegClip.Converter.ConvertAsync(options);
            var converted = await MediaProbe.ReadAsync(output);
            Check.That(Math.Abs(converted.Duration!.Value.TotalSeconds - FFmpegClip.Seconds) < DurationTolerance,
                $"{target.Id}: length {converted.Duration}");
            Check.Equal(!MediaFormats.AudioTargets.Contains(target), converted.Video is not null,
                $"{target.Id}: video");
            Check.Equal(target.Id != "gif", converted.Audio.Count == 1, $"{target.Id}: sound");
            Check.Equal(converted.Video is not null && target.Id != "gif", result.AdditionalFiles.Count == 1,
                $"{target.Id}: subtitles");
        }

        Check.That(Directory.GetFiles(Path.GetDirectoryName(FFmpegClip.Video)!, "*.tmp*").Length == 0, "no leftovers");
    }

    [SelfTest]
    public static async Task RemovesTracksAndTakesOddNames()
    {
        FFmpegClip.Require();
        var folder = TestFiles.PathFor("ffmpeg odd");
        Directory.CreateDirectory(folder);
        var input = Path.Combine(folder, "-i 100% 'odd', [name];ö.mkv");
        File.Copy(FFmpegClip.Video, input, true);
        var result = await FFmpegClip.Converter.ConvertAsync(new VideoConversionOptions
            { InputPath = input, Target = MediaFormats.VideoTargets[0], Audio = TrackSelection.None });
        var converted = await MediaProbe.ReadAsync(result.OutputPath);
        Check.Equal(0, converted.Audio.Count, "sound removed");
    }

    [SelfTest]
    public static async Task CancellingLeavesNothing()
    {
        FFmpegClip.Require();
        var input = OutputPath("long.mkv");
        FFmpegClip.Run("-f", "lavfi", "-i", "testsrc2=s=1280x720:d=60", "-c:v", "mpeg4", input);
        var output = OutputPath("cancelled.mp4");
        File.Delete(output);
        using var cancellation = new CancellationTokenSource();
        var before = Directory.GetFiles(Path.GetDirectoryName(output)!).Length;
        var conversion = FFmpegClip.Converter.ConvertAsync(new VideoConversionOptions
            {
                InputPath = input, Target = MediaFormats.VideoTargets[0], OutputPath = output, PreferStreamCopy = false
            },
            null, cancellation.Token);
        cancellation.CancelAfter(TimeSpan.FromSeconds(1));
        try
        {
            await conversion;
            Check.That(false, "the conversion was cancelled");
        }
        catch (OperationCanceledException)
        {
            Check.Equal(before, Directory.GetFiles(Path.GetDirectoryName(output)!).Length, "files after cancelling");
        }
    }

    [SelfTest]
    public static async Task ReadsTagsAndCover()
    {
        FFmpegClip.Require();
        var cover = OutputPath("cover.png");
        var song = OutputPath("tagged.m4a");
        FFmpegClip.Run("-f", "lavfi", "-i", "color=red:s=64x64", "-frames:v", "1", cover);
        FFmpegClip.Run("-f", "lavfi", "-i", "sine=duration=2", "-i", cover, "-map", "0:a", "-map", "1:v", "-c:a", "aac",
            "-c:v", "png", "-disposition:v:0", "attached_pic", "-metadata", "title=Name", "-metadata", "artist=Band",
            song);
        var tags = await new FFmpegAudioTagReader().ReadAsync(song, true);
        Check.Equal("Name", tags.Title, "title");
        Check.Equal("Band", tags.Artist, "artist");
        Check.SequenceEqual(File.ReadAllBytes(cover).AsSpan(0, 8), tags.CoverArt.AsSpan(0, 8), "cover");
        Check.That((await MediaProbe.ReadAsync(song)).Video is null, "a cover is no video");
    }

    [SelfTest]
    public static async Task SavesAGeneratedSong()
    {
        FFmpegClip.Require();
        var generator = new MusicGeneratorService(new FFmpegAudioFileEncoder(FFmpegClip.Converter));
        var song = generator.Describe("classical", 1); // under a minute
        var path = OutputPath("song.mp3");
        await generator.SaveAsync(song, path, generator.SaveFormats.Single(format => format.Id == "mp3"));
        var saved = await MediaProbe.ReadAsync(path);
        Check.That(Math.Abs((saved.Duration!.Value - song.Duration).TotalSeconds) < 1, $"length {saved.Duration}");
    }

    private static string OutputPath(string name)
    {
        return Path.Combine(Path.GetDirectoryName(FFmpegClip.Video)!, name);
    }
}
