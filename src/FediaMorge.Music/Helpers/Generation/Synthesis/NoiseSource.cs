// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Runtime.CompilerServices;

namespace FediaMorge.Music.Helpers.Generation.Synthesis;

/// <summary>
///     xorshift32 white noise without allocations. A mutable struct: always call it through a field, never a copy.
/// </summary>
public struct NoiseSource
{
    private const uint FallbackSeed = 0x9E3779B9u; // the golden ratio; xorshift must never start at zero
    private const int FirstShift = 13;
    private const int SecondShift = 17;
    private const int ThirdShift = 5;
    private const float SignedRangeScale = 1f / 2147483648f; // maps a signed 32-bit value to [-1, 1)

    private uint _state;

    /// <summary>Creates a generator from <paramref name="seed" />.</summary>
    public NoiseSource(uint seed)
    {
        _state = seed == 0 ? FallbackSeed : seed;
    }

    /// <summary>A value in [-1, 1).</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public float NextBipolar()
    {
        if (_state == 0) _state = FallbackSeed;
        _state ^= _state << FirstShift;
        _state ^= _state >> SecondShift;
        _state ^= _state << ThirdShift;
        return (int)_state * SignedRangeScale;
    }

    /// <summary>A value in [0, 1).</summary>
    public float NextUnipolar()
    {
        return NextBipolar() * 0.5f + 0.5f;
    }
}
