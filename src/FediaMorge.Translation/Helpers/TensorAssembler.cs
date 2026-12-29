// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Translation.Helpers;

/// <summary>Turns a loaded state dict (names → tensor references) into <see cref="WeightTensor" />s.</summary>
internal static class TensorAssembler
{
    /// <summary>Builds named tensors; contiguous tensors share their storage array instead of copying it.</summary>
    public static Dictionary<string, WeightTensor> Build(object? stateDictionary,
        Func<StorageReference, float[]> loadStorage)
    {
        var entries = Unwrap(stateDictionary);
        var tensors = new Dictionary<string, WeightTensor>();
        foreach (var (key, value) in entries)
        {
            if (key is not string name || value is not TensorReference reference) continue;
            var storage = loadStorage(reference.Storage);
            tensors[name] = IsContiguous(reference.Shape, reference.Strides)
                ? new WeightTensor(storage, reference.Offset, reference.Shape)
                : new WeightTensor(Materialize(storage, reference), 0, reference.Shape);
        }

        return tensors;
    }

    /// <summary>Some checkpoints wrap the weights: {"state_dict": {...}} or {"model": {...}}.</summary>
    private static Dictionary<object, object?> Unwrap(object? root)
    {
        if (root is not Dictionary<object, object?> dictionary)
            throw new InvalidDataException("Checkpoint is not a state dict.");
        var holdsTensors = dictionary.Values.Any(value => value is TensorReference);
        var nested = dictionary.Values.OfType<Dictionary<object, object?>>().FirstOrDefault();
        return !holdsTensors && nested is not null ? nested : dictionary;
    }

    /// <summary>Row-major contiguous: each stride equals the product of all inner dimensions.</summary>
    private static bool IsContiguous(int[] shape, int[] strides)
    {
        var expectedStride = 1;
        for (var dimension = shape.Length - 1; dimension >= 0; dimension--)
        {
            if (shape[dimension] != 1 && strides[dimension] != expectedStride) return false;
            expectedStride *= shape[dimension];
        }

        return true;
    }

    /// <summary>Copies a strided view into a new contiguous array.</summary>
    private static float[] Materialize(float[] storage, TensorReference reference)
    {
        var shape = reference.Shape;
        var length = shape.Aggregate(1, (product, dimension) => product * dimension);
        var result = new float[length];
        var coordinates = new int[shape.Length];
        for (var flatIndex = 0; flatIndex < length; flatIndex++)
        {
            var sourceIndex = reference.Offset;
            for (var dimension = 0; dimension < shape.Length; dimension++)
                sourceIndex += coordinates[dimension] * reference.Strides[dimension];
            result[flatIndex] = storage[sourceIndex];
            AdvanceCoordinates(coordinates, shape);
        }

        return result;
    }

    /// <summary>Increments a multi-dimensional index like an odometer.</summary>
    private static void AdvanceCoordinates(int[] coordinates, int[] shape)
    {
        for (var dimension = shape.Length - 1; dimension >= 0; dimension--)
        {
            if (++coordinates[dimension] < shape[dimension]) return;
            coordinates[dimension] = 0;
        }
    }
}
