// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Net;
using System.Net.Sockets;
using System.Text;
using FediaMorge.Audio.Interfaces;
using FediaMorge.FFmpeg.Helpers;
using FediaMorge.FFmpeg.Services;
using FediaMorge.SelfTest.Helpers;

namespace FediaMorge.SelfTest.Tests.FFmpeg;

/// <summary>Sound and pictures decoded by ffmpeg for the players.</summary>
internal static class FFmpegPlaybackTests
{
    private const int ReadSize = 4096;
    private const double SecondsTolerance = 0.1;
    private static readonly TimeSpan Length = TimeSpan.FromSeconds(FFmpegClip.Seconds);
    private static readonly TimeSpan Patience = TimeSpan.FromSeconds(15);

    [SelfTest]
    public static void DecodesSeeksAndChangesSpeed()
    {
        FFmpegClip.Require();
        using var sound = new FFmpegPcmSource(FFmpegClip.Video, Length);
        CheckSeconds(FFmpegClip.Seconds, ReadAll(sound), sound, "whole length");
        sound.Seek(sound.SampleRate * 3);
        CheckSeconds(1, ReadAll(sound), sound, "after seeking");
        CheckSeconds(FFmpegClip.Seconds, sound.Position, sound, "position at the end");
        using var fast = new FFmpegPcmSource(FFmpegClip.Video, Length, null, 2);
        CheckSeconds(FFmpegClip.Seconds / 2.0, ReadAll(fast), fast, "double speed");
        CheckSeconds(FFmpegClip.Seconds, fast.Position, fast, "position at double speed");
        using var padded = new FFmpegPcmSource(FFmpegClip.Video, Length * 2, null, 1, true);
        CheckSeconds(FFmpegClip.Seconds * 2, ReadAll(padded), padded, "silence to the end");
    }

    [SelfTest]
    public static async Task DecodesPicturesAtTheirTime()
    {
        FFmpegClip.Require();
        var video = (await MediaProbe.ReadAsync(FFmpegClip.Video)).Video!;
        using var fromStart = new VideoFrameReader(FFmpegClip.Video, video, TimeSpan.Zero);
        Check.Equal((byte)0, BrightnessAt(fromStart, 0), "black at the start");
        Check.Equal((byte)0, BrightnessAt(fromStart, 1.9), "black before 2 seconds");
        Check.Equal(byte.MaxValue, BrightnessAt(fromStart, 2.1), "white after 2 seconds");
        using var fromMiddle = new VideoFrameReader(FFmpegClip.Video, video, TimeSpan.FromSeconds(3));
        Check.Equal(byte.MaxValue, BrightnessAt(fromMiddle, 3), "white after seeking");
        Check.That(SpinWait.SpinUntil(() =>
        {
            fromMiddle.TakeFrameFor(Length);
            return fromMiddle.IsAtEnd;
        }, Patience), "reaches the end");
    }

    [SelfTest]
    public static void ReportsABrokenFile()
    {
        FFmpegClip.Require();
        var path = TestFiles.PathFor("broken.mp3");
        File.WriteAllText(path, "This is no music.");
        using var sound = new FFmpegPcmSource(path, Length);
        try
        {
            ReadAll(sound);
            Check.That(false, "a broken file is reported");
        }
        catch (IOException exception)
        {
            Check.That(exception.Message.Length > 0, "with a reason");
        }
    }

    /// <summary>A station that answers and then sends nothing must not keep the player waiting for ever.</summary>
    [SelfTest]
    public static async Task ClosingASilentStreamEndsTheRead()
    {
        FFmpegClip.Require();
        using var server = new TcpListener(IPAddress.Loopback, 0);
        server.Start();
        using var stream =
            new FFmpegPcmSource($"http://127.0.0.1:{((IPEndPoint)server.LocalEndpoint).Port}/live", null);
        var reading = Task.Run(() => stream.Read(new short[ReadSize]));
        using var client = await server.AcceptTcpClientAsync().WaitAsync(Patience);
        await client.GetStream().WriteAsync(
            Encoding.ASCII.GetBytes("HTTP/1.0 200 OK\r\nContent-Type: audio/mpeg\r\n\r\n"));
        await Task.Delay(TimeSpan.FromMilliseconds(300));
        Check.That(!reading.IsCompleted, "waits for the station");
        stream.Dispose();
        try
        {
            Check.Equal(0, await reading.WaitAsync(Patience), "samples after closing");
        }
        catch (Exception exception) when (exception is IOException or ObjectDisposedException)
        {
            // Also fine: the player ignores failures of a source it has closed.
        }
    }

    private static byte BrightnessAt(VideoFrameReader reader, double seconds)
    {
        byte? brightness = null;
        var time = TimeSpan.FromSeconds(seconds);
        var frameLength = TimeSpan.FromSeconds(1.0 / FFmpegClip.FrameRate);
        SpinWait.SpinUntil(() =>
        {
            if (reader.TakeFrameFor(time) is not { } frame) return false;
            brightness = frame.Pixels[frame.Pixels.Length / 2];
            var isLast = frame.Time > time - frameLength;
            reader.GiveBack(frame);
            return isLast;
        }, Patience);
        return brightness ?? throw new CheckFailedException($"no picture at {seconds} s");
    }

    private static long ReadAll(IPcmSource source)
    {
        var buffer = new short[ReadSize];
        long samples = 0;
        while (source.Read(buffer) is var count and > 0) samples += count;
        return samples / 2;
    }

    private static void CheckSeconds(double expected, long frames, IPcmSource source, string what)
    {
        var seconds = (double)frames / source.SampleRate;
        Check.That(Math.Abs(expected - seconds) < SecondsTolerance, $"{what}: {seconds} s instead of {expected}");
    }
}
