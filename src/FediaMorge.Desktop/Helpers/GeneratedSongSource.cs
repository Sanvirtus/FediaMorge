// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Audio.Helpers;
using FediaMorge.Music.Helpers.Generation.Mixing;

namespace FediaMorge.Desktop.Helpers;

/// <summary>Renders a generated song while it plays; seeking starts a new renderer at that place.</summary>
public sealed class GeneratedSongSource(IMusicGeneratorService generator, GeneratedSongInfo song) : IPcmSource
{
    private float[] _left = [];
    private SongRenderer _renderer = generator.CreateRenderer(song);
    private float[] _right = [];

    /// <inheritdoc />
    public int SampleRate => song.SampleRate;

    /// <inheritdoc />
    public long TotalFrames => song.TotalFrames;

    /// <inheritdoc />
    public long Position => _renderer.Position;

    /// <inheritdoc />
    public int Read(Span<short> samples)
    {
        var frames = (int)Math.Min(samples.Length / AudioConstants.Channels, TotalFrames - Position);
        if (frames <= 0) return 0;
        if (_left.Length < frames)
        {
            _left = new float[frames];
            _right = new float[frames];
        }

        _renderer.Render(_left, _right, 0, frames);
        for (var frame = 0; frame < frames; frame++)
        {
            samples[frame * AudioConstants.Channels] = ToInt16(_left[frame]);
            samples[frame * AudioConstants.Channels + 1] = ToInt16(_right[frame]);
        }

        return frames * AudioConstants.Channels;
    }

    /// <inheritdoc />
    public void Seek(long frame)
    {
        _renderer = generator.CreateRenderer(song, frame);
    }

    private static short ToInt16(float sample)
    {
        return (short)MathF.Round(Math.Clamp(sample, -1f, 1f) * short.MaxValue);
    }
}
