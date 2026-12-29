// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Numerics;
using System.Runtime.InteropServices;

namespace FediaMorge.Translation.Helpers;

/// <summary>SIMD-accelerated vector primitives (System.Numerics.Vector&lt;float&gt;, built into .NET).</summary>
internal static class VectorMath
{
    // erf approximation constants (Abramowitz &amp; Stegun 7.1.26, maximum error 1.5e-7).
    private const float ErfP = 0.3275911f;
    private const float ErfA1 = 0.254829592f;
    private const float ErfA2 = -0.284496736f;
    private const float ErfA3 = 1.421413741f;
    private const float ErfA4 = -1.453152027f;
    private const float ErfA5 = 1.061405429f;

    /// <summary>Dot product using four independent SIMD accumulators to hide floating-point latency.</summary>
    public static float Dot(ReadOnlySpan<float> left, ReadOnlySpan<float> right)
    {
        var width = Vector<float>.Count;
        var leftVectors = MemoryMarshal.Cast<float, Vector<float>>(left);
        var rightVectors = MemoryMarshal.Cast<float, Vector<float>>(right);
        Vector<float> sum0 = default, sum1 = default, sum2 = default, sum3 = default;

        var vectorIndex = 0;
        for (; vectorIndex + 3 < leftVectors.Length; vectorIndex += 4)
        {
            sum0 += leftVectors[vectorIndex] * rightVectors[vectorIndex];
            sum1 += leftVectors[vectorIndex + 1] * rightVectors[vectorIndex + 1];
            sum2 += leftVectors[vectorIndex + 2] * rightVectors[vectorIndex + 2];
            sum3 += leftVectors[vectorIndex + 3] * rightVectors[vectorIndex + 3];
        }

        for (; vectorIndex < leftVectors.Length; vectorIndex++)
            sum0 += leftVectors[vectorIndex] * rightVectors[vectorIndex];

        var total = Vector.Sum(sum0 + sum1 + sum2 + sum3);
        for (var tail = leftVectors.Length * width; tail < left.Length; tail++) total += left[tail] * right[tail];
        return total;
    }

    /// <summary>target[k] += addend[k].</summary>
    public static void AddInPlace(Span<float> target, ReadOnlySpan<float> addend)
    {
        for (var index = 0; index < target.Length; index++) target[index] += addend[index];
    }

    /// <summary>target[k] += weight · addend[k].</summary>
    public static void AddScaledInPlace(Span<float> target, ReadOnlySpan<float> addend, float weight)
    {
        for (var index = 0; index < target.Length; index++) target[index] += weight * addend[index];
    }

    /// <summary>Numerically stable softmax (subtracts the maximum before exponentiating).</summary>
    public static void SoftmaxInPlace(Span<float> values)
    {
        var maximum = float.NegativeInfinity;
        foreach (var value in values) maximum = Math.Max(maximum, value);

        var sum = 0f;
        for (var index = 0; index < values.Length; index++)
        {
            values[index] = MathF.Exp(values[index] - maximum);
            sum += values[index];
        }

        for (var index = 0; index < values.Length; index++) values[index] /= sum;
    }

    /// <summary>Index of the largest value.</summary>
    public static int ArgMax(ReadOnlySpan<float> values)
    {
        var bestIndex = 0;
        for (var index = 1; index < values.Length; index++)
        {
            if (values[index] > values[bestIndex])
                bestIndex = index;
        }

        return bestIndex;
    }

    /// <summary>Applies the activation named in config.json ("swish"/"silu", "gelu", "relu").</summary>
    public static void ActivateInPlace(Span<float> values, string activationFunction)
    {
        for (var index = 0; index < values.Length; index++)
        {
            var value = values[index];
            values[index] = activationFunction switch
            {
                "gelu" => 0.5f * value * (1f + Erf(value / MathF.Sqrt(2f))),
                "relu" => Math.Max(0f, value),
                _ => value / (1f + MathF.Exp(-value)) // swish / SiLU: x · sigmoid(x)
            };
        }
    }

    /// <summary>Gauss error function (.NET has no built-in erf); used by the exact GELU activation.</summary>
    private static float Erf(float value)
    {
        var sign = MathF.Sign(value);
        var magnitude = MathF.Abs(value);
        var rationalTerm = 1f / (1f + ErfP * magnitude);

        // Horner evaluation of a1·t + a2·t² + a3·t³ + a4·t⁴ + a5·t⁵.
        var polynomial =
            ((((ErfA5 * rationalTerm + ErfA4) * rationalTerm + ErfA3) * rationalTerm + ErfA2) * rationalTerm + ErfA1) *
            rationalTerm;
        return sign * (1f - polynomial * MathF.Exp(-magnitude * magnitude));
    }
}
