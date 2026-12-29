// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Translation.Helpers;

/// <summary>A dense layer y = x·Wᵀ + b with PyTorch's weight layout [outputFeatures, inputFeatures].</summary>
internal sealed class LinearLayer
{
    // Below this many multiply-adds the cost of parallelizing outweighs the gain.
    private const long ParallelWorkThreshold = 1 << 16;
    private const int OutputsPerParallelChunk = 64;
    private readonly WeightTensor? _bias;

    private readonly WeightTensor _weight;

    public LinearLayer(WeightTensor weight, WeightTensor? bias)
    {
        _weight = weight;
        _bias = bias;
        OutputFeatures = weight.Shape[0];
        InputFeatures = weight.Shape[1];
    }

    public int OutputFeatures { get; }

    public int InputFeatures { get; }

    /// <summary>Applies the layer to <paramref name="rowCount" /> input rows stored back to back.</summary>
    public float[] Forward(float[] input, int rowCount)
    {
        var output = new float[rowCount * OutputFeatures];
        var work = (long)rowCount * OutputFeatures * InputFeatures;
        var chunkCount = (OutputFeatures + OutputsPerParallelChunk - 1) / OutputsPerParallelChunk;

        if (work < ParallelWorkThreshold) ComputeOutputs(input, rowCount, 0, OutputFeatures, output);
        else
        {
            Parallel.For(0, chunkCount,
                chunk => ComputeOutputs(input, rowCount, chunk * OutputsPerParallelChunk,
                    Math.Min(OutputFeatures, (chunk + 1) * OutputsPerParallelChunk), output));
        }

        return output;
    }

    /// <summary>
    ///     Computes outputs [firstOutput, lastOutput) for every row. Iterating weight rows in the outer loop keeps each
    ///     weight row in cache while it is applied to all input rows.
    /// </summary>
    private void ComputeOutputs(float[] input, int rowCount, int firstOutput, int lastOutput, float[] output)
    {
        var weights = _weight.Storage.AsSpan(_weight.Offset, _weight.Length);
        for (var outputIndex = firstOutput; outputIndex < lastOutput; outputIndex++)
        {
            var weightRow = weights.Slice(outputIndex * InputFeatures, InputFeatures);
            var bias = _bias is null ? 0f : _bias.Storage[_bias.Offset + outputIndex];
            for (var row = 0; row < rowCount; row++)
            {
                var inputRow = input.AsSpan(row * InputFeatures, InputFeatures);
                output[row * OutputFeatures + outputIndex] = VectorMath.Dot(weightRow, inputRow) + bias;
            }
        }
    }
}
