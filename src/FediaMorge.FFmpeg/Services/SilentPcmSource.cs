// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.FFmpeg.Services;

/// <summary>Silence of a given length: the clock for a video without sound.</summary>
public sealed class SilentPcmSource(TimeSpan duration, double speed = 1) : IPcmSource
{
    private double _position;

    /// <inheritdoc />
    public double Speed => speed;

    /// <inheritdoc />
    public int SampleRate => 48000;

    /// <inheritdoc />
    public long TotalFrames => (long)(duration.TotalSeconds * SampleRate);

    /// <inheritdoc />
    public long Position => (long)_position;

    /// <inheritdoc />
    public int Read(Span<short> samples)
    {
        if (_position >= TotalFrames) return 0;
        samples.Clear();
        _position += samples.Length / AudioConstants.Channels * speed;
        return samples.Length;
    }

    /// <inheritdoc />
    public void Seek(long frame)
    {
        _position = frame;
    }
}
