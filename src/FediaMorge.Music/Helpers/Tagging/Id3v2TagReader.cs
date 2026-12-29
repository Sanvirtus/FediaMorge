// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Buffers.Binary;
using System.Text;

namespace FediaMorge.Music.Helpers.Tagging;

/// <summary>
///     Reads ID3v2.2, v2.3 and v2.4 tags (the tag block at the start of MP3 files, also found in AAC and WAV):
///     header, optional extended header, unsynchronisation, and the frame list.
/// </summary>
internal static class Id3v2TagReader
{
    /// <summary>Size of the "ID3" tag header.</summary>
    public const int HeaderSize = 10;

    private const int MaximumTagSize = 64 * 1024 * 1024; // 64 MB: far above real tags (cover art is a few MB)
    private const byte UnsynchronisationFlag = 0x80;
    private const byte ExtendedHeaderFlag = 0x40;
    private const byte Version22 = 2;
    private const byte Version23 = 3;
    private const byte Version24 = 4;

    // ID3v2.4 per-frame format flags (second flag byte).
    private const byte FrameCompressedFlag = 0x08;
    private const byte FrameEncryptedFlag = 0x04;
    private const byte FrameUnsynchronisedFlag = 0x02;
    private const byte FrameDataLengthFlag = 0x01;
    private const int DataLengthIndicatorSize = 4;

    // ID3v2.3 per-frame encoding flags (second flag byte).
    private const byte Version23CompressedFlag = 0x80;
    private const byte Version23EncryptedFlag = 0x40;

    /// <summary>True when <paramref name="header" /> starts an ID3v2 tag.</summary>
    public static bool IsTagHeader(ReadOnlySpan<byte> header)
    {
        return header.Length >= HeaderSize && header[0] == (byte)'I' && header[1] == (byte)'D' &&
               header[2] == (byte)'3';
    }

    /// <summary>Total size of the tag (header and body) that <paramref name="header" /> starts.</summary>
    public static int GetTagLength(ReadOnlySpan<byte> header)
    {
        return HeaderSize + ReadSynchsafe(header[6..HeaderSize]);
    }

    /// <summary>
    ///     Reads the tag at the current position of <paramref name="stream" />; empty when there is none.
    /// </summary>
    public static AudioTags Read(Stream stream)
    {
        Span<byte> header = stackalloc byte[HeaderSize];
        if (stream.ReadAtLeast(header, HeaderSize, false) < HeaderSize || !IsTagHeader(header)) return AudioTags.Empty;

        var version = header[3];
        var flags = header[5];
        var bodySize = ReadSynchsafe(header[6..HeaderSize]);
        if (version is < Version22 or > Version24 || bodySize > MaximumTagSize) return AudioTags.Empty;

        var body = new byte[bodySize];
        var bodyLength = stream.ReadAtLeast(body, bodySize, false);
        ReadOnlySpan<byte> frames = body.AsSpan(0, bodyLength);
        if ((flags & UnsynchronisationFlag) != 0 && version < Version24) frames = RemoveUnsynchronisation(frames);
        if ((flags & ExtendedHeaderFlag) != 0)
            frames = frames[Math.Min(ExtendedHeaderLength(frames, version), frames.Length)..];

        var collector = new Id3v2FrameCollector();
        ReadFrames(frames, version, collector);
        return collector.ToTags();
    }

    private static void ReadFrames(ReadOnlySpan<byte> frames, byte version, Id3v2FrameCollector collector)
    {
        var idLength = version == Version22 ? 3 : 4;
        var frameHeaderLength = version == Version22 ? 6 : 10;
        var offset = 0;
        while (offset + frameHeaderLength <= frames.Length && frames[offset] != 0) // a zero byte starts the padding
        {
            var frameHeader = frames.Slice(offset, frameHeaderLength);
            var size = ReadFrameSize(frameHeader[idLength..], version);
            if (size <= 0 || offset + frameHeaderLength + size > frames.Length) break;

            var identifier = Encoding.ASCII.GetString(frameHeader[..idLength]);
            var data = frames.Slice(offset + frameHeaderLength, size);
            if (TryPrepareFrameData(frameHeader, version, ref data)) collector.Add(identifier, data);
            offset += frameHeaderLength + size;
        }
    }

    private static int ReadFrameSize(ReadOnlySpan<byte> sizeBytes, byte version)
    {
        return version switch
        {
            Version22 => (sizeBytes[0] << 16) | (sizeBytes[1] << 8) | sizeBytes[2], // 24-bit big-endian
            Version23 => (int)Math.Min(BinaryPrimitives.ReadUInt32BigEndian(sizeBytes), int.MaxValue),
            _ => ReadSynchsafe(sizeBytes[..4])
        };
    }

    /// <summary>Applies per-frame flags; returns false for compressed or encrypted frames, which are skipped.</summary>
    private static bool TryPrepareFrameData(ReadOnlySpan<byte> frameHeader, byte version, ref ReadOnlySpan<byte> data)
    {
        if (version == Version22) return true;
        var formatFlags = frameHeader[9];
        if (version == Version23) return (formatFlags & (Version23CompressedFlag | Version23EncryptedFlag)) == 0;

        if ((formatFlags & (FrameCompressedFlag | FrameEncryptedFlag)) != 0) return false;
        if ((formatFlags & FrameDataLengthFlag) != 0) data = data[Math.Min(DataLengthIndicatorSize, data.Length)..];
        if ((formatFlags & FrameUnsynchronisedFlag) != 0) data = RemoveUnsynchronisation(data);
        return true;
    }

    /// <summary>
    ///     v2.3 stores the extended header size without its own 4 size bytes; v2.4 includes them (synchsafe).
    /// </summary>
    private static int ExtendedHeaderLength(ReadOnlySpan<byte> frames, byte version)
    {
        const int SizeFieldLength = 4;
        if (frames.Length < SizeFieldLength) return frames.Length;
        return version == Version24
            ? ReadSynchsafe(frames[..SizeFieldLength])
            : (int)Math.Min(BinaryPrimitives.ReadUInt32BigEndian(frames) + SizeFieldLength, int.MaxValue);
    }

    /// <summary>
    ///     Synchsafe integers use 7 bits per byte (the top bit is always 0, so no byte looks like an MPEG sync).
    /// </summary>
    private static int ReadSynchsafe(ReadOnlySpan<byte> bytes)
    {
        const int BitsPerByte = 7;
        const byte LowSevenBits = 0x7F;
        var value = 0;
        foreach (var part in bytes) value = (value << BitsPerByte) | (part & LowSevenBits);
        return value;
    }

    /// <summary>Undoes unsynchronisation: every 0xFF 0x00 pair was written for a plain 0xFF.</summary>
    private static byte[] RemoveUnsynchronisation(ReadOnlySpan<byte> data)
    {
        const byte Marker = 0xFF;
        var result = new List<byte>(data.Length);
        for (var index = 0; index < data.Length; index++)
        {
            result.Add(data[index]);
            if (data[index] == Marker && index + 1 < data.Length && data[index + 1] == 0) index++;
        }

        return [.. result];
    }
}
