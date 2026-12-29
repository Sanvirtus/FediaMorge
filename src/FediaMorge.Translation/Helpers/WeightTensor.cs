// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Translation.Helpers;

/// <summary>A dense float32 tensor that may be a view into a larger shared storage (tied weights share storage).</summary>
/// <param name="storage">Backing array.</param>
/// <param name="offset">Index of the first element in <paramref name="storage" />.</param>
/// <param name="shape">Dimensions, outermost first.</param>
internal sealed class WeightTensor(float[] storage, int offset, int[] shape)
{
    /// <summary>Backing array (possibly shared with other tensors).</summary>
    public float[] Storage { get; } = storage;

    /// <summary>Index of the first element.</summary>
    public int Offset { get; } = offset;

    /// <summary>Dimensions, outermost first.</summary>
    public int[] Shape { get; } = shape;

    /// <summary>Total number of elements.</summary>
    public int Length => Shape.Aggregate(1, (product, dimension) => product * dimension);

    /// <summary>The tensor's elements, row-major.</summary>
    public ReadOnlySpan<float> Values => Storage.AsSpan(Offset, Length);

    /// <inheritdoc />
    public override string ToString()
    {
        return $"[{string.Join("×", Shape)}]";
    }
}
