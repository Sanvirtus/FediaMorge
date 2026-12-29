// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Music.Helpers.Generation.Mixing;

/// <summary>A Schroeder allpass: diffuses the comb echoes into a smooth tail without colouring it.</summary>
public sealed class ReverbAllpass
{
    private const float Feedback = 0.5f;

    private readonly float[] _buffer;
    private int _index;

    /// <summary>Creates an allpass of <paramref name="size" /> samples.</summary>
    public ReverbAllpass(int size)
    {
        _buffer = new float[size];
    }

    /// <summary>Processes one sample.</summary>
    public float Process(float input)
    {
        var buffered = _buffer[_index];
        _buffer[_index] = input + buffered * Feedback;
        if (++_index >= _buffer.Length) _index = 0;
        return buffered - input;
    }
}
