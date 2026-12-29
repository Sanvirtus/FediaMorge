// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Buffers.Binary;
using System.Text;

namespace FediaMorge.SelfTest.Helpers;

/// <summary>
///     Builds small ID3v2 and FLAC files byte by byte, so the tag readers can be tested without sample files.
/// </summary>
internal static class AudioTagTestWriter
{
    private const byte Utf16Encoding = 1;
    private const byte Utf8Encoding = 3;
    private const byte FrontCover = 3;

    /// <summary>
    ///     An ID3v2.3 tag (UTF-16 text, 32-bit frame sizes) with a front cover, followed by fake MPEG data.
    /// </summary>
    public static byte[] Id3v23(string title, string artist, byte[] cover)
    {
        var frames = new List<byte>();
        AddFrame23(frames, "TIT2",
            [Utf16Encoding, .. Encoding.Unicode.GetPreamble(), .. Encoding.Unicode.GetBytes(title)]);
        AddFrame23(frames, "TPE1",
            [Utf16Encoding, .. Encoding.Unicode.GetPreamble(), .. Encoding.Unicode.GetBytes(artist)]);
        AddFrame23(frames, "TCON", [0, .. Encoding.Latin1.GetBytes("(17)")]);
        AddFrame23(frames, "APIC",
        [
            Utf16Encoding, .. Encoding.Latin1.GetBytes("image/png"), 0, FrontCover, 0xFF, 0xFE, (byte)'x', 0, 0, 0,
            .. cover
        ]); // UTF-16 description "x"
        return [.. Header(3, frames.Count), .. frames, 0xFF, 0xFB, 0x90, 0x00];
    }

    /// <summary>An ID3v2.4 tag (UTF-8 text, synchsafe frame sizes).</summary>
    public static byte[] Id3v24(string title, string album, string year)
    {
        var frames = new List<byte>();
        AddFrame24(frames, "TIT2", [Utf8Encoding, .. Encoding.UTF8.GetBytes(title)]);
        AddFrame24(frames, "TALB", [Utf8Encoding, .. Encoding.UTF8.GetBytes(album)]);
        AddFrame24(frames, "TDRC", [Utf8Encoding, .. Encoding.UTF8.GetBytes(year)]);
        return [.. Header(4, frames.Count), .. frames, .. new byte[16]]; // trailing padding
    }

    /// <summary>A FLAC header with STREAMINFO (44.1 kHz, 10 s), Vorbis comments and a picture.</summary>
    public static byte[] Flac(string title, string artist, byte[] cover)
    {
        var streamInfo = new byte[34];
        const ulong SampleRate = 44100;
        const ulong TotalSamples = 441000;
        BinaryPrimitives.WriteUInt64BigEndian(streamInfo.AsSpan(10), (SampleRate << 44) | TotalSamples);

        var comments = new List<byte>();
        AddLittleEndianString(comments, "test vendor");
        comments.AddRange(BitConverter.GetBytes(2u));
        AddLittleEndianString(comments, "TITLE=" + title);
        AddLittleEndianString(comments, "artist=" + artist);

        var picture = new List<byte>();
        foreach (var value in new uint[] { FrontCover, 9 }) picture.AddRange(BigEndian(value));
        picture.AddRange(Encoding.ASCII.GetBytes("image/png"));
        foreach (var value in new uint[] { 0, 1, 1, 24, 0, (uint)cover.Length }) picture.AddRange(BigEndian(value));
        picture.AddRange(cover);

        return
        [
            .. "fLaC"u8, .. Block(0, streamInfo, false), .. Block(4, [.. comments], false),
            .. Block(6, [.. picture], true)
        ];
    }

    private static byte[] Header(byte majorVersion, int bodySize)
    {
        return [(byte)'I', (byte)'D', (byte)'3', majorVersion, 0, 0, .. Synchsafe(bodySize)];
    }

    private static void AddFrame23(List<byte> frames, string identifier, byte[] data)
    {
        frames.AddRange(Encoding.ASCII.GetBytes(identifier));
        frames.AddRange(BigEndian((uint)data.Length));
        frames.AddRange([0, 0]);
        frames.AddRange(data);
    }

    private static void AddFrame24(List<byte> frames, string identifier, byte[] data)
    {
        frames.AddRange(Encoding.ASCII.GetBytes(identifier));
        frames.AddRange(Synchsafe(data.Length));
        frames.AddRange([0, 0]);
        frames.AddRange(data);
    }

    private static byte[] Synchsafe(int value)
    {
        return
        [
            (byte)((value >> 21) & 0x7F), (byte)((value >> 14) & 0x7F), (byte)((value >> 7) & 0x7F),
            (byte)(value & 0x7F)
        ];
    }

    private static byte[] BigEndian(uint value)
    {
        var bytes = new byte[sizeof(uint)];
        BinaryPrimitives.WriteUInt32BigEndian(bytes, value);
        return bytes;
    }

    private static void AddLittleEndianString(List<byte> target, string text)
    {
        var bytes = Encoding.UTF8.GetBytes(text);
        target.AddRange(BitConverter.GetBytes((uint)bytes.Length));
        target.AddRange(bytes);
    }

    private static byte[] Block(byte type, byte[] data, bool isLast)
    {
        return
        [
            (byte)(type | (isLast ? 0x80 : 0)), (byte)(data.Length >> 16), (byte)(data.Length >> 8), (byte)data.Length,
            .. data
        ];
    }
}
