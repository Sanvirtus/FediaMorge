// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Runtime.Intrinsics;

namespace FediaMorge.Music.Helpers.Generation.Synthesis;

/// <summary>
///     The ringing metal of a real cymbal: dozens of modes crowded together at no particular ratio, so dense that no
///     note stands out. Low modes ring on while the high ones fade, which darkens the sound as it dies.
/// </summary>
public sealed class CymbalPlate
{
    private const int Lanes = 8;
    private const int BankCount = 5;
    private const int ModeCount = Lanes * BankCount;
    private const float Scatter = 0.8f; // how far a mode strays from an even spacing
    private const float HighModeDamping = 2.5f;
    private const float QuietestMode = 0.35f;
    private readonly Vector256<float>[] _cosines = new Vector256<float>[BankCount];
    private readonly Vector256<float>[] _imaginary = new Vector256<float>[BankCount];
    private readonly Vector256<float>[] _real = new Vector256<float>[BankCount];
    private readonly Vector256<float>[] _sines = new Vector256<float>[BankCount];

    /// <summary>Hits the cymbal.</summary>
    /// <param name="lowest">Frequency of the lowest mode in hertz.</param>
    /// <param name="highest">Frequency of the highest mode in hertz.</param>
    /// <param name="seconds">How long the lowest mode rings.</param>
    /// <param name="seed">The cymbal: the same seed always gives the same instrument.</param>
    public void Strike(float lowest, float highest, float seconds, uint seed)
    {
        var random = new NoiseSource(seed);
        Span<float> cosines = stackalloc float[ModeCount];
        Span<float> sines = stackalloc float[ModeCount];
        Span<float> levels = stackalloc float[ModeCount];
        for (var mode = 0; mode < ModeCount; mode++)
        {
            var position = Math.Clamp((mode + Scatter * random.NextBipolar()) / (ModeCount - 1), 0f, 1f);
            var angle = MathF.Tau * lowest * MathF.Pow(highest / lowest, position) * SignalMath.SamplePeriod;
            var decay = SignalMath.DecayCoefficient(seconds / (1f + HighModeDamping * position));
            cosines[mode] = MathF.Cos(angle) * decay;
            sines[mode] = MathF.Sin(angle) * decay;
            levels[mode] = (QuietestMode + (1f - QuietestMode) * random.NextUnipolar()) / MathF.Sqrt(ModeCount);
        }

        for (var bank = 0; bank < BankCount; bank++)
        {
            _cosines[bank] = Vector256.Create(cosines.Slice(bank * Lanes, Lanes));
            _sines[bank] = Vector256.Create(sines.Slice(bank * Lanes, Lanes));
            _imaginary[bank] = Vector256.Create(levels.Slice(bank * Lanes, Lanes));
            _real[bank] = Vector256<float>.Zero;
        }
    }

    /// <summary>The next sample of the ringing plate.</summary>
    public float Next()
    {
        var sum = Vector256<float>.Zero;
        for (var bank = 0; bank < BankCount; bank++)
        {
            var real = _real[bank];
            var imaginary = _imaginary[bank];
            _imaginary[bank] = imaginary * _cosines[bank] - real * _sines[bank];
            real = real * _cosines[bank] + imaginary * _sines[bank];
            _real[bank] = real;
            sum += real;
        }

        return Vector256.Sum(sum);
    }
}
