// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Text;

namespace FediaMorge.Music.Helpers.Tagging;

/// <summary>Decodes the text encodings used inside ID3v2 frames.</summary>
internal static class Id3TextDecoder
{
    /// <summary>Encoding byte values defined by ID3v2.</summary>
    public const byte Latin1 = 0;

    public const byte Utf16WithByteOrderMark = 1;
    public const byte Utf16BigEndian = 2;
    public const byte Utf8 = 3;

    private static readonly Encoding Latin1Encoding = Encoding.Latin1;

    /// <summary>True for the two-byte encodings, whose terminator is two zero bytes.</summary>
    public static bool IsWide(byte encoding)
    {
        return encoding is Utf16WithByteOrderMark or Utf16BigEndian;
    }

    /// <summary>
    ///     Decodes <paramref name="data" />; multiple values separated by terminators (ID3v2.4) yield only the first,
    ///     which is what a player shows.
    /// </summary>
    public static string Decode(ReadOnlySpan<byte> data, byte encoding)
    {
        var length = FindTerminator(data, encoding);
        var text = data[..length];
        var decoded = encoding switch
        {
            Utf16WithByteOrderMark => DecodeUtf16WithByteOrderMark(text),
            Utf16BigEndian => Encoding.BigEndianUnicode.GetString(text),
            Utf8 => Encoding.UTF8.GetString(text),
            _ => Latin1Encoding.GetString(text)
        };
        return decoded.Trim();
    }

    /// <summary>Index of the first terminator (one zero byte, or an aligned pair for UTF-16), or the length.</summary>
    public static int FindTerminator(ReadOnlySpan<byte> data, byte encoding)
    {
        if (!IsWide(encoding))
        {
            var zeroIndex = data.IndexOf((byte)0);
            return zeroIndex < 0 ? data.Length : zeroIndex;
        }

        const int CharacterSize = 2;
        for (var index = 0; index + 1 < data.Length; index += CharacterSize)
        {
            if (data[index] == 0 && data[index + 1] == 0)
                return index;
        }

        return data.Length - data.Length % CharacterSize;
    }

    /// <summary>Length of the terminator after a string in <paramref name="encoding" />.</summary>
    public static int TerminatorLength(byte encoding)
    {
        return IsWide(encoding) ? 2 : 1;
    }

    private static string DecodeUtf16WithByteOrderMark(ReadOnlySpan<byte> text)
    {
        const byte LittleEndianFirstByte = 0xFF; // FF FE = little-endian byte-order mark
        const byte BigEndianFirstByte = 0xFE; // FE FF = big-endian byte-order mark
        const int ByteOrderMarkLength = 2;
        if (text.Length >= ByteOrderMarkLength && text[0] == BigEndianFirstByte && text[1] == LittleEndianFirstByte)
            return Encoding.BigEndianUnicode.GetString(text[ByteOrderMarkLength..]);
        if (text.Length >= ByteOrderMarkLength && text[0] == LittleEndianFirstByte && text[1] == BigEndianFirstByte)
            return Encoding.Unicode.GetString(text[ByteOrderMarkLength..]);
        return Encoding.Unicode.GetString(text); // no mark: little-endian is by far the most common
    }
}
