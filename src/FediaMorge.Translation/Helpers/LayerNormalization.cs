// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Translation.Helpers;

/// <summary>Layer normalization: (x − mean) / √(variance + ε) · γ + β, applied to each row independently.</summary>
internal sealed class LayerNormalization(WeightTensor scale, WeightTensor shift)
{
    private const float Epsilon = 1e-5f;

    /// <summary>Normalizes every row of <paramref name="values" /> in place.</summary>
    public void ApplyInPlace(float[] values, int rowCount)
    {
        var width = scale.Length;
        var gamma = scale.Values;
        var beta = shift.Values;
        for (var row = 0; row < rowCount; row++)
        {
            var span = values.AsSpan(row * width, width);
            var mean = Average(span);
            var variance = 0f;
            foreach (var value in span) variance += (value - mean) * (value - mean);
            var inverseDeviation = 1f / MathF.Sqrt(variance / width + Epsilon);

            for (var index = 0; index < width; index++)
                span[index] = (span[index] - mean) * inverseDeviation * gamma[index] + beta[index];
        }
    }

    private static float Average(ReadOnlySpan<float> values)
    {
        var sum = 0f;
        foreach (var value in values) sum += value;
        return sum / values.Length;
    }
}
