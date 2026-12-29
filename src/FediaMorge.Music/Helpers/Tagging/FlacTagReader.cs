// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Buffers.Binary;

namespace FediaMorge.Music.Helpers.Tagging;

/// <summary>
///     Reads FLAC metadata blocks: STREAMINFO (for the duration), VORBIS_COMMENT (title, artist…) and PICTURE.
/// </summary>
internal static class FlacTagReader
{
    private const int MarkerLength = 4;
    private const int BlockHeaderLength = 4;
    private const byte LastBlockFlag = 0x80;
    private const byte BlockTypeMask = 0x7F;
    private const byte StreamInfoBlock = 0;
    private const byte VorbisCommentBlock = 4;
    private const byte PictureBlock = 6;
    private const int MaximumBlockLength = 16 * 1024 * 1024; // the 24-bit length field allows at most 16 MB

    /// <summary>True when <paramref name="header" /> starts with the "fLaC" marker.</summary>
    public static bool IsFlac(ReadOnlySpan<byte> header)
    {
        return header.Length >= MarkerLength && header[0] == (byte)'f' && header[1] == (byte)'L' &&
               header[2] == (byte)'a' && header[3] == (byte)'C';
    }

    /// <summary>
    ///     Reads the metadata of the FLAC stream that starts at the current position of <paramref name="stream" />.
    /// </summary>
    public static AudioTags Read(Stream stream)
    {
        Span<byte> marker = stackalloc byte[MarkerLength];
        if (stream.ReadAtLeast(marker, MarkerLength, false) < MarkerLength || !IsFlac(marker)) return AudioTags.Empty;

        var tags = AudioTags.Empty;
        Span<byte> blockHeader = stackalloc byte[BlockHeaderLength];
        var isLastBlock = false;
        while (!isLastBlock && stream.ReadAtLeast(blockHeader, BlockHeaderLength, false) == BlockHeaderLength)
        {
            isLastBlock = (blockHeader[0] & LastBlockFlag) != 0;
            var blockType = (byte)(blockHeader[0] & BlockTypeMask);
            var length = (blockHeader[1] << 16) | (blockHeader[2] << 8) | blockHeader[3]; // 24-bit big-endian
            if (length > MaximumBlockLength) break;
            if (blockType is not (StreamInfoBlock or VorbisCommentBlock or PictureBlock))
            {
                stream.Seek(length, SeekOrigin.Current);
                continue;
            }

            var block = new byte[length];
            if (stream.ReadAtLeast(block, length, false) < length) break;
            tags = ApplyBlock(tags, blockType, block);
        }

        return tags;
    }

    private static AudioTags ApplyBlock(AudioTags tags, byte blockType, byte[] block)
    {
        return blockType switch
        {
            StreamInfoBlock => tags with { DurationSeconds = ReadDuration(block) },
            VorbisCommentBlock => VorbisCommentReader.Read(block).MergeWith(tags),
            _ => tags.CoverArt is null ? tags with { CoverArt = ReadPicture(block) } : tags
        };
    }

    /// <summary>STREAMINFO: sample rate (20 bits) at bit 80 and total samples (36 bits) at bit 108.</summary>
    private static double? ReadDuration(byte[] block)
    {
        const int PackedFieldsOffset = 10;
        const int PackedFieldsLength = 8;
        const int SampleRateShift = 44; // bits 63..44 of the packed 64-bit field
        const long SampleRateMask = 0xFFFFF; // 20 bits
        const long TotalSamplesMask = 0xFFFFFFFFF; // 36 bits, the lowest bits of the packed field
        if (block.Length < PackedFieldsOffset + PackedFieldsLength) return null;

        var packed = BinaryPrimitives.ReadUInt64BigEndian(block.AsSpan(PackedFieldsOffset));
        var sampleRate = (long)(packed >> SampleRateShift) & SampleRateMask;
        var totalSamples = (long)packed & TotalSamplesMask;
        return sampleRate > 0 && totalSamples > 0 ? (double)totalSamples / sampleRate : null;
    }

    /// <summary>PICTURE: type, MIME and description (length-prefixed), four image properties, then the data.</summary>
    private static byte[]? ReadPicture(byte[] block)
    {
        const int FieldSize = sizeof(uint);
        const int ImagePropertiesLength = 4 * FieldSize; // width, height, color depth, palette size
        var offset = FieldSize; // picture type
        offset += FieldSize + ReadLength(block, offset); // MIME type
        offset += FieldSize + ReadLength(block, offset); // description
        offset += ImagePropertiesLength;
        var dataLength = ReadLength(block, offset);
        offset += FieldSize;
        return dataLength > 0 && offset + dataLength <= block.Length
            ? block.AsSpan(offset, dataLength).ToArray()
            : null;
    }

    private static int ReadLength(byte[] block, int offset)
    {
        return offset + sizeof(uint) <= block.Length
            ? (int)Math.Min(BinaryPrimitives.ReadUInt32BigEndian(block.AsSpan(offset)), int.MaxValue)
            : 0;
    }
}
