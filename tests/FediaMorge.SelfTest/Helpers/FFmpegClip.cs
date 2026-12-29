// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Diagnostics;
using FediaMorge.FFmpeg.Helpers;
using FediaMorge.FFmpeg.Services;

namespace FediaMorge.SelfTest.Helpers;

/// <summary>Short clips for the ffmpeg tests, made by ffmpeg itself.</summary>
internal static class FFmpegClip
{
    public const int Width = 320;
    public const int Height = 240;
    public const int FrameRate = 25;
    public const int Seconds = 4;
    private static readonly Lazy<string> LazyVideo = new(CreateVideo);

    public static FFmpegVideoConversionService Converter { get; } =
        new(TestServices.Subtitles, TestServices.Translation);

    /// <summary>Four seconds: black pictures for two, then white; a tone; subtitles in a file next to it.</summary>
    public static string Video => LazyVideo.Value;

    /// <summary>Skips the test on a computer without ffmpeg.</summary>
    public static void Require()
    {
        if (!FFmpegPrograms.AreInstalled) throw new SelfTestSkippedException("ffmpeg is not installed");
    }

    /// <summary>Runs ffmpeg with <paramref name="arguments" />.</summary>
    public static void Run(params string[] arguments)
    {
        Require();
        var start = new ProcessStartInfo(FFmpegPrograms.ConverterPath, ["-nostdin", "-v", "error", "-y", .. arguments])
            { RedirectStandardError = true };
        using var process = Process.Start(start)!;
        var errors = process.StandardError.ReadToEnd();
        process.WaitForExit();
        Check.That(process.ExitCode == 0, errors);
    }

    private static string CreateVideo()
    {
        var folder = TestFiles.PathFor("ffmpeg");
        Directory.CreateDirectory(folder);
        var path = Path.Combine(folder, "clip.mkv");
        var picture =
            $"color=black:s={Width}x{Height}:r={FrameRate}:d={Seconds},drawbox=c=white:t=fill:enable='gte(t,2)'";
        Run("-f", "lavfi", "-i", picture, "-f", "lavfi", "-i", $"sine=frequency=440:duration={Seconds}",
            "-metadata", "title=Test clip", "-c:v", "mpeg4", "-q:v", "2", "-c:a", "flac", path);
        File.WriteAllText(Path.ChangeExtension(path, ".en.srt"), "1\n00:00:01,000 --> 00:00:02,000\nHello\n");
        return path;
    }
}
