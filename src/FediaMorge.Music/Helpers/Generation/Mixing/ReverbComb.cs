// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Music.Helpers.Generation.Mixing;

/// <summary>A damped feedback comb filter: one of the eight parallel resonators of the reverb.</summary>
public sealed class ReverbComb
{
    private readonly float[] _buffer;
    private readonly float _damping;
    private readonly float _feedback;
    private int _index;
    private float _store;

    /// <summary>Creates a comb of <paramref name="size" /> samples.</summary>
    public ReverbComb(int size, float feedback, float damping)
    {
        _buffer = new float[size];
        _feedback = feedback;
        _damping = damping;
    }

    /// <summary>Processes one sample.</summary>
    public float Process(float input)
    {
        var output = _buffer[_index];
        _store = output * (1f - _damping) + _store * _damping;
        _buffer[_index] = input + _store * _feedback;
        if (++_index >= _buffer.Length) _index = 0;
        return output;
    }
}
