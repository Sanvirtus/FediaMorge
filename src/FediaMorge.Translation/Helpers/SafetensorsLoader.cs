// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Buffers.Binary;
using System.Text.Json;

namespace FediaMorge.Translation.Helpers;

/// <summary>Loads <c>.safetensors</c> files: an 8-byte header length, a JSON header, then raw tensor data.</summary>
internal static class SafetensorsLoader
{
    private const string MetadataKey = "__metadata__";
    private const int HeaderLengthSize = sizeof(ulong);

    /// <summary>Loads every tensor of the file.</summary>
    public static async Task<Dictionary<string, WeightTensor>> LoadAsync(string path,
        CancellationToken cancellationToken)
    {
        var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read, 1 << 20, true);
        await using var streamScope = stream.ConfigureAwait(false); // never resume on the caller's (UI) thread
        var lengthBytes = new byte[HeaderLengthSize];
        await stream.ReadExactlyAsync(lengthBytes, cancellationToken).ConfigureAwait(false);
        var header = new byte[(int)BinaryPrimitives.ReadUInt64LittleEndian(lengthBytes)];
        await stream.ReadExactlyAsync(header, cancellationToken).ConfigureAwait(false);
        var dataStart = HeaderLengthSize + header.Length;

        var tensors = new Dictionary<string, WeightTensor>();
        using var json = JsonDocument.Parse(header);
        foreach (var entry in json.RootElement.EnumerateObject().Where(entry => entry.Name != MetadataKey))
        {
            tensors[entry.Name] = await ReadTensorAsync(stream, dataStart, entry.Value, cancellationToken)
                .ConfigureAwait(false);
        }

        return tensors;
    }

    private static async Task<WeightTensor> ReadTensorAsync(Stream stream, long dataStart, JsonElement description,
        CancellationToken cancellationToken)
    {
        var shape = description.GetProperty("shape").EnumerateArray().Select(dimension => dimension.GetInt32())
            .ToArray();
        var offsets = description.GetProperty("data_offsets").EnumerateArray().Select(offset => offset.GetInt64())
            .ToArray();
        var bytes = new byte[offsets[1] - offsets[0]];
        stream.Position = dataStart + offsets[0];
        await stream.ReadExactlyAsync(bytes, cancellationToken).ConfigureAwait(false);
        return new WeightTensor(
            TensorDataConverter.ToFloat(bytes, ToStorageType(description.GetProperty("dtype").GetString())), 0, shape);
    }

    private static string ToStorageType(string? safetensorsType)
    {
        return safetensorsType switch
        {
            "F32" => "float",
            "F16" => "half",
            "BF16" => "bfloat16",
            _ => throw new NotSupportedException($"Unsupported tensor dtype {safetensorsType}.")
        };
    }
}
