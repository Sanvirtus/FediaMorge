// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Audio.Interfaces;

/// <summary>Something to play: a stream of interleaved stereo 16-bit samples that can seek.</summary>
public interface IPcmSource
{
    /// <summary>Frames per second.</summary>
    int SampleRate { get; }

    /// <summary>How much faster than normal it plays: frames of the original per frame that is heard.</summary>
    double Speed => 1;

    /// <summary>The length in frames.</summary>
    long TotalFrames { get; }

    /// <summary>The next frame that <see cref="Read" /> returns.</summary>
    long Position { get; }

    /// <summary>Fills <paramref name="samples" /> and returns the number of samples written; 0 at the end.</summary>
    int Read(Span<short> samples);

    /// <summary>Continues from <paramref name="frame" />.</summary>
    void Seek(long frame);
}
