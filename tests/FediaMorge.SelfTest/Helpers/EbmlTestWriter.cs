// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Buffers.Binary;
using System.Text;

namespace FediaMorge.SelfTest.Helpers;

/// <summary>Builds EBML/Matroska bytes for tests (every size is written as an 8-byte VINT for simplicity).</summary>
internal static class EbmlTestWriter
{
    private const byte EightByteSizeMarker = 0x01;
    private const int SizeFieldLength = 8;

    /// <summary>"Unknown size" (all value bits set), as used by live-streamed clusters.</summary>
    public static readonly byte[] UnknownSize = [0x01, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF];

    /// <summary>An element with a binary payload.</summary>
    public static byte[] Element(uint id, params byte[][] children)
    {
        var payload = children.SelectMany(child => child).ToArray();
        return [.. IdBytes(id), .. SizeBytes(payload.Length), .. payload];
    }

    /// <summary>An element whose size is "unknown" (it extends until the next sibling).</summary>
    public static byte[] UnknownSizeElement(uint id, params byte[][] children)
    {
        return [.. IdBytes(id), .. UnknownSize, .. children.SelectMany(child => child)];
    }

    /// <summary>An unsigned-integer element.</summary>
    public static byte[] Unsigned(uint id, ulong value)
    {
        var bytes = new byte[sizeof(ulong)];
        BinaryPrimitives.WriteUInt64BigEndian(bytes, value);
        return Element(id, bytes);
    }

    /// <summary>A UTF-8 string element.</summary>
    public static byte[] Text(uint id, string value)
    {
        return Element(id, Encoding.UTF8.GetBytes(value));
    }

    /// <summary>A (Simple)Block payload: track number, relative timestamp, flags, data.</summary>
    public static byte[] BlockPayload(int trackNumber, short relativeTimestamp, string text)
    {
        var timestamp = new byte[sizeof(short)];
        BinaryPrimitives.WriteInt16BigEndian(timestamp, relativeTimestamp);
        return [(byte)(0x80 | trackNumber), .. timestamp, 0x00, .. Encoding.UTF8.GetBytes(text)];
    }

    private static byte[] IdBytes(uint id)
    {
        var bytes = new byte[sizeof(uint)];
        BinaryPrimitives.WriteUInt32BigEndian(bytes, id);
        return bytes.SkipWhile(value => value == 0).ToArray();
    }

    private static byte[] SizeBytes(long size)
    {
        var bytes = new byte[SizeFieldLength];
        BinaryPrimitives.WriteInt64BigEndian(bytes, size);
        bytes[0] = EightByteSizeMarker;
        return bytes;
    }
}
