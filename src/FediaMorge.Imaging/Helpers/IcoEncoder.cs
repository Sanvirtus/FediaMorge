// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Buffers.Binary;

namespace FediaMorge.Imaging.Helpers;

/// <summary>
///     Writes Windows .ico files containing several PNG-compressed sizes (16…256 px), which every
///     version of Windows since Vista understands.
/// </summary>
internal static class IcoEncoder
{
    private const int HeaderSize = 6;
    private const int DirectoryEntrySize = 16;
    private const ushort IconResourceType = 1;
    private const ushort ColorPlanes = 1;
    private const ushort BitsPerPixel = 32;
    private const int LargestIconSize = 256;
    private const int SmallestIconSize = 16;

    private static readonly int[] StandardSizes = [256, 128, 64, 48, 32, 24, 16];

    /// <param name="image">Source image; non-square images are centered on a transparent square.</param>
    /// <param name="encodePngAsync">PNG encoder used for each size (FediaMorge passes its WIC PNG encoder).</param>
    public static async Task<byte[]> EncodeAsync(RawImage image, Func<RawImage, Task<byte[]>> encodePngAsync)
    {
        var largestSide = Math.Max(image.Width, image.Height);
        var sizes = StandardSizes.Where(size => size <= largestSide).DefaultIfEmpty(SmallestIconSize).ToList();

        var entries = new List<(int Size, byte[] Png)>();
        foreach (var size in sizes)
            entries.Add((size, await encodePngAsync(image.FitIntoSquare(size)).ConfigureAwait(false)));

        return BuildIconFile(entries);
    }

    private static byte[] BuildIconFile(List<(int Size, byte[] Png)> entries)
    {
        var imageDataOffset = HeaderSize + DirectoryEntrySize * entries.Count;
        var output = new byte[imageDataOffset + entries.Sum(entry => entry.Png.Length)];

        // ICONDIR: reserved (0), resource type (1 = icon), image count.
        BinaryPrimitives.WriteUInt16LittleEndian(output.AsSpan(2), IconResourceType);
        BinaryPrimitives.WriteUInt16LittleEndian(output.AsSpan(4), (ushort)entries.Count);

        for (var entryIndex = 0; entryIndex < entries.Count; entryIndex++)
        {
            var (size, png) = entries[entryIndex];
            WriteDirectoryEntry(output.AsSpan(HeaderSize + entryIndex * DirectoryEntrySize, DirectoryEntrySize), size,
                png.Length, imageDataOffset);
            png.CopyTo(output, imageDataOffset);
            imageDataOffset += png.Length;
        }

        return output;
    }

    /// <summary>ICONDIRENTRY: width, height (0 means 256), palette size, reserved, planes, bit depth, data size, data offset.</summary>
    private static void WriteDirectoryEntry(Span<byte> entry, int size, int dataLength, int dataOffset)
    {
        var storedSize = (byte)(size >= LargestIconSize ? 0 : size);
        entry[0] = storedSize;
        entry[1] = storedSize;
        BinaryPrimitives.WriteUInt16LittleEndian(entry[4..], ColorPlanes);
        BinaryPrimitives.WriteUInt16LittleEndian(entry[6..], BitsPerPixel);
        BinaryPrimitives.WriteUInt32LittleEndian(entry[8..], (uint)dataLength);
        BinaryPrimitives.WriteUInt32LittleEndian(entry[12..], (uint)dataOffset);
    }
}
