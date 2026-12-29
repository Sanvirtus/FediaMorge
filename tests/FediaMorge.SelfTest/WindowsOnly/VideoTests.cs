// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Common.Helpers;
using FediaMorge.Imaging.Helpers;
using FediaMorge.SelfTest.Helpers;

namespace FediaMorge.SelfTest.WindowsOnly;

/// <summary>Media Foundation conversion tests on a generated clip (1 H.264 video + 2 AAC audio tracks).</summary>
internal static class VideoTests
{
    [SelfTest]
    public static async Task InspectsVideoAndBothAudioTracks()
    {
        var media = await WindowsTestServices.Video.InspectAsync(SyntheticClip.FilePath);
        Console.WriteLine(
            $"      {media.Duration}, video {media.Video}, audio: {string.Join(" | ", media.Audio.Select(track => track.Describe()))}");
        Check.Equal(2, media.Audio.Count, "audio track count");
        Check.Equal(SyntheticMediaWriter.Width, media.Video?.Width, "video width");
        Check.That(media.Duration > TimeSpan.FromSeconds(1.5), "duration");
    }

    [SelfTest]
    public static async Task Mp4ToMp4KeepsAllAudioTracks()
    {
        var media = await ConvertAndInspectAsync("mp4", TrackSelection.All, "all-tracks.mp4");
        Check.Equal(2, media.Audio.Count, "audio track count");
    }

    [SelfTest]
    public static async Task Mp4ToWmvKeepsOnlySelectedAudioTrack()
    {
        var source = await WindowsTestServices.Video.InspectAsync(SyntheticClip.FilePath);
        var stereoTrack = source.Audio.Single(track => track.Channels == 2);
        var media = await ConvertAndInspectAsync("wmv", TrackSelection.Only(stereoTrack.Id), "selected-track.wmv");
        Check.Equal(1, media.Audio.Count, "audio track count");
        Check.Equal(2, media.Audio[0].Channels, "kept the stereo track");
        Check.That(media.Video is not null, "video kept");
    }

    [SelfTest]
    public static async Task StripsAllAudio()
    {
        var media = await ConvertAndInspectAsync("mp4", TrackSelection.None, "no-audio.mp4");
        Check.Equal(0, media.Audio.Count, "audio track count");
    }

    [SelfTest]
    public static async Task ExtractsAudioToMp3()
    {
        var media = await ConvertAndInspectAsync("mp3", TrackSelection.All, "audio.mp3");
        Check.Equal(1, media.Audio.Count, "audio track count");
        Check.That(media.Video is null, "MP3 has no video");
    }

    [SelfTest]
    public static async Task ConvertsToHevcWhenEncoderAvailable()
    {
        try
        {
            var media = await ConvertAndInspectAsync("hevc", TrackSelection.All, "hevc.mp4");
            Check.Equal("HEVC", media.Video?.Codec, "video codec");
        }
        catch (ConversionException exception)
        {
            throw new SelfTestSkippedException($"no HEVC encoder ({exception.Message})");
        }
    }

    [SelfTest]
    public static async Task ConvertsToAnimatedGif()
    {
        var output = TestFiles.PathFor("clip.gif");
        await WindowsTestServices.Video.ConvertAsync(new VideoConversionOptions
        {
            InputPath = SyntheticClip.FilePath,
            Target = MediaFormats.Find(MediaKind.Video, "gif")!,
            OutputPath = output
        });

        var firstFrame = await WicImageCodec.DecodeAsync(await File.ReadAllBytesAsync(output), CancellationToken.None);
        Console.WriteLine($"      GIF {new FileInfo(output).Length} bytes, {firstFrame.Width}×{firstFrame.Height}");
        Check.Equal(SyntheticMediaWriter.Width, firstFrame.Width, "GIF width");
    }

    private static async Task<MediaInfo> ConvertAndInspectAsync(string formatId, TrackSelection audio,
        string outputName)
    {
        var output = TestFiles.PathFor(outputName);
        var result = await WindowsTestServices.Video.ConvertAsync(new VideoConversionOptions
        {
            InputPath = SyntheticClip.FilePath,
            Target = MediaFormats.Find(MediaKind.Video, formatId)!,
            OutputPath = output,
            Audio = audio
        });

        foreach (var warning in result.Warnings) Console.WriteLine("      warning: " + warning);
        return await WindowsTestServices.Video.InspectAsync(output);
    }
}
