// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Audio.Interfaces;

namespace FediaMorge.SelfTest.Helpers;

/// <summary>A source whose samples are the number of their frame, so a test sees which part was played.</summary>
internal sealed class CountingPcmSource(long totalFrames) : IPcmSource
{
    private const int Channels = 2;

    public int SampleRate => 8000;

    public long TotalFrames => totalFrames;

    public long Position { get; private set; }

    public int Read(Span<short> samples)
    {
        var frames = (int)Math.Min(samples.Length / Channels, TotalFrames - Position);
        for (var frame = 0; frame < frames; frame++)
            samples[frame * Channels] = samples[frame * Channels + 1] = (short)(Position + frame);
        Position += frames;
        return frames * Channels;
    }

    public void Seek(long frame)
    {
        Position = frame;
    }
}
