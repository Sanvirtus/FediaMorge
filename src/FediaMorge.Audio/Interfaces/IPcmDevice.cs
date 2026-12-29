// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Audio.Interfaces;

/// <summary>An open sound output that takes interleaved stereo 16-bit samples.</summary>
public interface IPcmDevice : IDisposable
{
    /// <summary>
    ///     Queues <paramref name="samples" /> and waits while the queue is full, so the caller stays just ahead of what
    ///     is heard. When nothing more is written, the device falls silent and starts again with the next call.
    /// </summary>
    /// <exception cref="AudioOutputException">The device was lost.</exception>
    void Write(ReadOnlySpan<short> samples);
}
