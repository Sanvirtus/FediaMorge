// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Globalization;

namespace FediaMorge.Translation.Helpers;

/// <summary>
///     Interprets the few Python callables that appear in PyTorch state dicts. Nothing is ever executed:
///     only OrderedDict and the tensor rebuild functions are recognized, every other object becomes null.
/// </summary>
internal static class PickleObjectFactory
{
    private const string TorchUtilitiesModule = "torch._utils";
    private const string StorageTag = "storage";
    private const int MinimumPersistentIdLength = 3;

    /// <summary>Handles REDUCE / NEWOBJ: <paramref name="callable" /> applied to <paramref name="arguments" />.</summary>
    public static object? Reduce(object? callable, object?[] arguments)
    {
        return callable switch
        {
            PickleGlobal { Module: "collections", Name: "OrderedDict" } => new Dictionary<object, object?>(),
            PickleGlobal
            {
                Module: TorchUtilitiesModule, Name: "_rebuild_tensor_v2" or "_rebuild_tensor"
            } => RebuildTensor(arguments),
            PickleGlobal
            {
                Module: TorchUtilitiesModule, Name: "_rebuild_parameter"
            } => arguments[0], // a Parameter wraps a tensor
            _ => null
        };
    }

    /// <summary>Handles BINPERSID: ("storage", storage_type, key, location, element_count[, view_metadata]).</summary>
    public static StorageReference CreateStorageReference(object? persistentId)
    {
        if (persistentId is not object?[] { Length: >= MinimumPersistentIdLength } fields ||
            fields[0] as string != StorageTag)
            throw new InvalidDataException("Unsupported persistent id in checkpoint.");

        var dataType = fields[1] is PickleGlobal storageType ? StorageDataType(storageType.Name) : "float";
        var key = Convert.ToString(fields[2], CultureInfo.InvariantCulture)!;
        return new StorageReference(key, dataType);
    }

    private static string StorageDataType(string storageTypeName)
    {
        return storageTypeName switch
        {
            "FloatStorage" => "float",
            "HalfStorage" => "half",
            "BFloat16Storage" => "bfloat16",
            _ => throw new NotSupportedException($"Unsupported storage type {storageTypeName}.")
        };
    }

    /// <summary>_rebuild_tensor_v2(storage, storage_offset, size, stride, requires_grad, backward_hooks).</summary>
    private static TensorReference RebuildTensor(object?[] arguments)
    {
        var storage = (StorageReference)arguments[0]!;
        var offset = (int)(long)arguments[1]!;
        var shape = ((object?[])arguments[2]!).Select(dimension => (int)(long)dimension!).ToArray();
        var strides = ((object?[])arguments[3]!).Select(stride => (int)(long)stride!).ToArray();
        return new TensorReference(storage, offset, shape, strides);
    }
}
