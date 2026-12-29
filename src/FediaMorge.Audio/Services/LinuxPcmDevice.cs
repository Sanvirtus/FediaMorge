// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Audio.Helpers;

namespace FediaMorge.Audio.Services;

/// <summary>Plays through ALSA's default device.</summary>
internal sealed unsafe class LinuxPcmDevice : IPcmDevice
{
    private const string DefaultDevice = "default";
    private const int MicrosecondsPerMillisecond = 1000;

    private const uint LatencyMicroseconds =
        AudioConstants.QueuedBlocks * AudioConstants.BlockMilliseconds * MicrosecondsPerMillisecond;

    private readonly nint _device;
    private bool _isDisposed;

    public LinuxPcmDevice(int sampleRate)
    {
        var error = AlsaLibrary.Open(out _device, DefaultDevice, AlsaLibrary.Playback, 0);
        if (error < 0) throw new AudioOutputException($"ALSA has no sound output (error {error}).");
        error = AlsaLibrary.SetParameters(_device, AlsaLibrary.LittleEndian16, AlsaLibrary.Interleaved,
            AudioConstants.Channels, (uint)sampleRate, 1, LatencyMicroseconds);
        if (error >= 0) return;
        AlsaLibrary.Close(_device);
        throw new AudioOutputException($"The sound output does not take {sampleRate} Hz stereo (error {error}).");
    }

    /// <inheritdoc />
    public void Write(ReadOnlySpan<short> samples)
    {
        while (!samples.IsEmpty)
        {
            nint written;
            fixed (short* start = samples)
                written = AlsaLibrary.Write(_device, start, (nuint)(samples.Length / AudioConstants.Channels));

            // A pause lets the queue run dry, which ALSA reports as an error with the next block; recovering restarts it.
            if (written < 0 && AlsaLibrary.Recover(_device, (int)written, 1) is < 0 and var error)
                throw new AudioOutputException($"The sound output failed (error {error}).");
            if (written > 0) samples = samples[((int)written * AudioConstants.Channels)..];
        }
    }

    /// <inheritdoc />
    public void Dispose()
    {
        if (_isDisposed) return;
        _isDisposed = true;
        AlsaLibrary.Drop(_device);
        AlsaLibrary.Close(_device);
    }
}
