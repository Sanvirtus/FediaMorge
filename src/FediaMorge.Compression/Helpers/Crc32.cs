// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Compression.Helpers;

/// <summary>
///     The CRC-32 used by ZIP, gzip and 7z (reflected polynomial 0xEDB88320), computed eight bytes at a time
///     ("slicing by 8") so checking a large file costs far less than compressing it.
/// </summary>
public static class Crc32
{
    private const uint Polynomial = 0xEDB88320u;
    private const uint InitialValue = 0xFFFFFFFFu;
    private const int TableCount = 8;
    private const int TableSize = 256;
    private const int BitsPerByte = 8;
    private const int ByteMask = 0xFF;

    private static readonly uint[] Tables = BuildTables();

    /// <summary>The CRC of <paramref name="data" />.</summary>
    public static uint Compute(ReadOnlySpan<byte> data)
    {
        return Finish(Append(Start(), data));
    }

    /// <summary>The running value to pass to <see cref="Append" /> before the first block.</summary>
    public static uint Start()
    {
        return InitialValue;
    }

    /// <summary>The final CRC from a running value.</summary>
    public static uint Finish(uint running)
    {
        return running ^ InitialValue;
    }

    /// <summary>Adds <paramref name="data" /> to a running value.</summary>
    public static uint Append(uint running, ReadOnlySpan<byte> data)
    {
        var crc = running;
        var position = 0;
        for (; position + TableCount <= data.Length; position += TableCount)
        {
            var low = crc ^ (uint)(data[position] | (data[position + 1] << 8) | (data[position + 2] << 16) |
                                   (data[position + 3] << 24));
            var high = (uint)(data[position + 4] | (data[position + 5] << 8) | (data[position + 6] << 16) |
                              (data[position + 7] << 24));
            crc = Tables[7 * TableSize + (low & ByteMask)] ^ Tables[6 * TableSize + ((low >> 8) & ByteMask)]
                                                           ^ Tables[5 * TableSize + ((low >> 16) & ByteMask)] ^
                                                           Tables[4 * TableSize + (low >> 24)]
                                                           ^ Tables[3 * TableSize + (high & ByteMask)] ^
                                                           Tables[2 * TableSize + ((high >> 8) & ByteMask)]
                                                           ^ Tables[TableSize + ((high >> 16) & ByteMask)] ^
                                                           Tables[high >> 24];
        }

        for (; position < data.Length; position++)
            crc = Tables[(crc ^ data[position]) & ByteMask] ^ (crc >> BitsPerByte);
        return crc;
    }

    /// <summary>Table 0 is the classic byte table; table k advances a byte that is k positions further back.</summary>
    private static uint[] BuildTables()
    {
        var tables = new uint[TableCount * TableSize];
        for (uint value = 0; value < TableSize; value++)
        {
            var crc = value;
            for (var bit = 0; bit < BitsPerByte; bit++) crc = (crc & 1) != 0 ? (crc >> 1) ^ Polynomial : crc >> 1;
            tables[value] = crc;
        }

        for (var table = 1; table < TableCount; table++)
        {
            for (var value = 0; value < TableSize; value++)
            {
                var previous = tables[(table - 1) * TableSize + value];
                tables[table * TableSize + value] = (previous >> BitsPerByte) ^ tables[previous & ByteMask];
            }
        }

        return tables;
    }
}
