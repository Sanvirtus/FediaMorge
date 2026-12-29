// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Audio.Interfaces;

namespace FediaMorge.SelfTest.Helpers;

/// <summary>Records what would be heard, much faster than real time.</summary>
internal sealed class FakePcmDevice : IPcmDevice
{
    private readonly List<short> _samples = [];

    public IReadOnlyList<short> Samples
    {
        get
        {
            lock (_samples) return [.. _samples];
        }
    }

    public bool IsDisposed { get; private set; }

    public void Write(ReadOnlySpan<short> samples)
    {
        lock (_samples) _samples.AddRange(samples);
        Thread.Sleep(1);
    }

    public void Dispose()
    {
        IsDisposed = true;
    }
}
