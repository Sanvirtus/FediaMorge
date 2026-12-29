// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Buffers.Binary;
using System.IO.Compression;

namespace FediaMorge.Translation.Helpers;

/// <summary>Loads <c>pytorch_model.bin</c> checkpoints in both the zip format (torch ≥ 1.6) and the legacy stream format.</summary>
internal static class TorchCheckpointLoader
{
    private const string PickleEntrySuffix = "data.pkl";
    private const int LegacyHeaderPickleCount = 3; // magic number, protocol version, system info

    /// <summary>True when the file is a zip archive ("PK\x03\x04").</summary>
    public static bool IsZipFormat(ReadOnlySpan<byte> header)
    {
        return header.Length >= 4 && header[..4].SequenceEqual("PK\u0003\u0004"u8);
    }

    /// <summary>Zip format: "archive/data.pkl" holds the state dict, "archive/data/&lt;key&gt;" holds each storage.</summary>
    public static Dictionary<string, WeightTensor> LoadZip(Stream stream)
    {
        using var archive = new ZipArchive(stream, ZipArchiveMode.Read, true);
        var pickleEntry =
            archive.Entries.FirstOrDefault(entry =>
                entry.FullName.EndsWith(PickleEntrySuffix, StringComparison.Ordinal))
            ?? throw new InvalidDataException("data.pkl not found in checkpoint.");
        var archivePrefix = pickleEntry.FullName[..^PickleEntrySuffix.Length];

        object? stateDictionary;
        using (var pickleBuffer = new MemoryStream())
        {
            using (var pickleStream = pickleEntry.Open()) pickleStream.CopyTo(pickleBuffer);
            pickleBuffer.Position = 0;
            stateDictionary = new PickleReader(pickleBuffer).Load();
        }

        var storages = new Dictionary<string, float[]>();
        return TensorAssembler.Build(stateDictionary, reference => storages.TryGetValue(reference.Key, out var cached)
            ? cached
            : storages[reference.Key] = ReadZipStorage(archive, archivePrefix, reference));
    }

    /// <summary>
    ///     Legacy format: header pickles, the state dict pickle, a pickle listing storage keys, then each storage as
    ///     an int64 element count followed by raw little-endian data, in key-list order.
    /// </summary>
    public static Dictionary<string, WeightTensor> LoadLegacy(Stream stream)
    {
        for (var headerIndex = 0; headerIndex < LegacyHeaderPickleCount; headerIndex++) new PickleReader(stream).Load();

        var stateReader = new PickleReader(stream);
        var stateDictionary = stateReader.Load();
        var storageKeys = ((List<object?>)new PickleReader(stream).Load()!).Cast<string>().ToList();
        var dataTypes = stateReader.StorageReferences.GroupBy(reference => reference.Key)
            .ToDictionary(group => group.Key, group => group.First().DataType);

        var storages = new Dictionary<string, float[]>();
        var countBytes = new byte[sizeof(long)];
        foreach (var key in storageKeys)
        {
            stream.ReadExactly(countBytes);
            var elementCount = BinaryPrimitives.ReadInt64LittleEndian(countBytes);
            var dataType = dataTypes.GetValueOrDefault(key, "float");
            var bytes = new byte[elementCount * TensorDataConverter.ElementSize(dataType)];
            stream.ReadExactly(bytes);
            storages[key] = TensorDataConverter.ToFloat(bytes, dataType);
        }

        return TensorAssembler.Build(stateDictionary, reference => storages[reference.Key]);
    }

    private static float[] ReadZipStorage(ZipArchive archive, string archivePrefix, StorageReference reference)
    {
        var entry = archive.GetEntry($"{archivePrefix}data/{reference.Key}") ??
                    throw new InvalidDataException($"Storage {reference.Key} missing.");
        using var entryStream = entry.Open();
        using var buffer = new MemoryStream((int)entry.Length);
        entryStream.CopyTo(buffer);
        return TensorDataConverter.ToFloat(buffer.ToArray(), reference.DataType);
    }
}
