// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Music.Helpers.Generation.Synthesis;

/// <summary>
///     A real drum head: a handful of ringing modes at the uneven ratios of a circular skin, not one clean tone. The
///     higher ones fade first and a hard hit stretches the skin, so the pitch starts a little high and settles.
/// </summary>
public sealed class DrumMembrane
{
    private const float HighModeDamping = 0.55f;
    private const float StretchSeconds = 0.022f;

    // Where the modes of a circular skin lie, relative to the lowest.
    private static readonly float[] Ratios = [1f, 1.59f, 2.14f, 2.3f, 2.65f, 2.92f];
    private readonly float[] _coefficients = new float[Ratios.Length];
    private readonly float[] _levels = new float[Ratios.Length];
    private readonly float[] _phases = new float[Ratios.Length];
    private float _frequency;
    private float _stretch;
    private float _stretchCoefficient;

    /// <summary>Strikes the head.</summary>
    /// <param name="frequency">The lowest mode in hertz.</param>
    /// <param name="seconds">How long the lowest mode rings.</param>
    /// <param name="overtones">0 to 1: level of the upper modes, high for a hit near the rim or a hard stick.</param>
    /// <param name="stretch">How far above its pitch the head starts, as a share of the pitch.</param>
    public void Strike(float frequency, float seconds, float overtones, float stretch)
    {
        _frequency = frequency;
        _stretch = stretch;
        _stretchCoefficient = SignalMath.SmoothingCoefficient(StretchSeconds);
        var level = 1f;
        for (var mode = 0; mode < Ratios.Length; mode++)
        {
            _phases[mode] = 0f;
            _levels[mode] = level;
            _coefficients[mode] = SignalMath.DecayCoefficient(seconds / (1f + HighModeDamping * mode));
            level = mode == 0 ? overtones : level * overtones;
        }
    }

    /// <summary>The next sample of the ringing head.</summary>
    public float Next()
    {
        var increment = _frequency * (1f + _stretch) * SignalMath.SamplePeriod;
        _stretch *= _stretchCoefficient;
        var sum = 0f;
        for (var mode = 0; mode < Ratios.Length; mode++)
        {
            sum += SignalMath.Sine(_phases[mode]) * _levels[mode];
            _phases[mode] += increment * Ratios[mode];
            if (_phases[mode] >= 1f) _phases[mode] -= 1f;
            _levels[mode] *= _coefficients[mode];
        }

        return sum;
    }
}
