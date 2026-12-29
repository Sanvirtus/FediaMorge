// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Translation.Helpers;

/// <summary>
///     Marian's fixed sinusoidal position embeddings: the first half of each vector holds sin(pos / 10000^(2i/d)),
///     the second half the matching cosines (not interleaved, unlike the original Transformer paper).
/// </summary>
internal static class SinusoidalPositions
{
    private const double FrequencyBase = 10000.0;

    /// <summary>Builds a [positionCount, dimension] table.</summary>
    public static WeightTensor Create(int positionCount, int dimension)
    {
        var half = dimension / 2;
        var table = new float[positionCount * dimension];
        for (var position = 0; position < positionCount; position++)
        {
            for (var frequencyIndex = 0; frequencyIndex < half; frequencyIndex++)
            {
                var angle = position / Math.Pow(FrequencyBase, 2.0 * frequencyIndex / dimension);
                table[position * dimension + frequencyIndex] = (float)Math.Sin(angle);
                table[position * dimension + half + frequencyIndex] = (float)Math.Cos(angle);
            }
        }

        return new WeightTensor(table, 0, [positionCount, dimension]);
    }
}
