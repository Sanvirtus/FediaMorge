// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Buffers.Binary;

namespace FediaMorge.Translation.Helpers;

/// <summary>Converts raw little-endian tensor bytes (float32, float16, bfloat16) to float32.</summary>
internal static class TensorDataConverter
{
    private const int BFloat16Shift = 16; // bfloat16 is the upper half of a float32

    /// <summary>Bytes per element of a storage data type.</summary>
    public static int ElementSize(string dataType)
    {
        return dataType is "half" or "bfloat16" ? sizeof(ushort) : sizeof(float);
    }

    /// <summary>Converts <paramref name="bytes" /> of the given data type to floats.</summary>
    public static float[] ToFloat(byte[] bytes, string dataType)
    {
        return dataType switch
        {
            "float" => FromSingle(bytes),
            "half" => FromHalf(bytes),
            "bfloat16" => FromBFloat16(bytes),
            _ => throw new NotSupportedException($"Unsupported tensor storage type '{dataType}'.")
        };
    }

    private static float[] FromSingle(byte[] bytes)
    {
        var values = new float[bytes.Length / sizeof(float)];
        Buffer.BlockCopy(bytes, 0, values, 0, values.Length * sizeof(float));
        return values;
    }

    private static float[] FromHalf(byte[] bytes)
    {
        var values = new float[bytes.Length / sizeof(ushort)];
        for (var index = 0; index < values.Length; index++)
        {
            values[index] =
                (float)BitConverter.UInt16BitsToHalf(
                    BinaryPrimitives.ReadUInt16LittleEndian(bytes.AsSpan(index * sizeof(ushort))));
        }

        return values;
    }

    private static float[] FromBFloat16(byte[] bytes)
    {
        var values = new float[bytes.Length / sizeof(ushort)];
        for (var index = 0; index < values.Length; index++)
        {
            values[index] = BitConverter.Int32BitsToSingle(
                BinaryPrimitives.ReadUInt16LittleEndian(bytes.AsSpan(index * sizeof(ushort))) << BFloat16Shift);
        }

        return values;
    }
}
