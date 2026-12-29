// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Diagnostics;
using FediaMorge.Audio.Models;
using FediaMorge.Audio.Services;
using FediaMorge.SelfTest.Helpers;

namespace FediaMorge.SelfTest.Tests.Audio;

/// <summary>The player on a fake sound output, and the real one where the machine has it.</summary>
internal static class PcmPlayerTests
{
    private const int Frames = 8000;
    private const int SeekFrame = 6000;
    private static readonly TimeSpan Patience = TimeSpan.FromSeconds(10);

    [SelfTest]
    public static void PlaysEverySampleOnce()
    {
        var device = new FakePcmDevice();
        using var player = new PcmPlayer(_ => device);
        using var finished = new ManualResetEventSlim();
        player.Finished += (_, _) => finished.Set();
        player.Play(new CountingPcmSource(Frames));
        Check.That(finished.Wait(Patience), "reaches the end");
        var expected = Enumerable.Range(0, Frames).SelectMany(frame => new[] { (short)frame, (short)frame });
        Check.That(device.Samples.SequenceEqual(expected), "all samples, in order");
        Check.That(device.IsDisposed, "the output is closed");
        Check.That(!player.IsPlaying, "not playing at the end");
    }

    [SelfTest]
    public static void PausesAndSeeks()
    {
        var device = new FakePcmDevice();
        using var player = new PcmPlayer(_ => device);
        using var finished = new ManualResetEventSlim();
        player.Finished += (_, _) => finished.Set();
        player.Play(new CountingPcmSource(Frames));
        player.Pause();
        player.Seek(TimeSpan.FromSeconds(SeekFrame / 8000.0));
        Thread.Sleep(50);
        var heard = device.Samples.Count;
        Thread.Sleep(50);
        Check.Equal(heard, device.Samples.Count, "silent while paused");
        player.Resume();
        Check.That(finished.Wait(Patience), "reaches the end after a pause");
        // One block can already be on its way when the pause comes; it may be from the old or from the new place.
        var expected = Enumerable.Range(SeekFrame, Frames - SeekFrame)
            .SelectMany(frame => new[] { (short)frame, (short)frame }).ToList();
        Check.That(device.Samples.TakeLast(expected.Count).SequenceEqual(expected), "plays on from the new place");
    }

    [SelfTest]
    public static void ReportsAMissingOutput()
    {
        using var player = new PcmPlayer(_ => throw new AudioOutputException("none"));
        using var failed = new ManualResetEventSlim();
        player.Failed += (_, _) => failed.Set();
        player.Play(new CountingPcmSource(Frames));
        Check.That(failed.Wait(Patience), "failure reported");
        Check.That(!player.IsPlaying, "not playing after a failure");
    }

    [SelfTest]
    public static void SystemOutputTakesSilence()
    {
        const int sampleRate = 44100;
        try
        {
            using var device = PcmDeviceFactory.Open(sampleRate);
            var watch = Stopwatch.StartNew();
            device.Write(new short[sampleRate]); // half a second of stereo silence
            Check.That(watch.ElapsedMilliseconds is > 150 and < 2000, $"waits for the queue ({watch.Elapsed})");
        }
        catch (AudioOutputException exception)
        {
            throw new SelfTestSkippedException(exception.Message); // build servers have no sound card
        }
    }
}
