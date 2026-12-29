// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Text;

namespace FediaMorge.Subtitles.Helpers;

/// <summary>
///     Decodes subtitle file bytes: honors byte-order marks, prefers UTF-8 and falls back to Latin-1 for legacy
///     files.
/// </summary>
public static class SubtitleTextDecoder
{
    private static readonly Encoding[] EncodingsWithByteOrderMarks =
        [Encoding.UTF8, Encoding.Unicode, Encoding.BigEndianUnicode];

    /// <summary>Decodes <paramref name="bytes" /> to text.</summary>
    public static string Decode(byte[] bytes)
    {
        foreach (var encoding in EncodingsWithByteOrderMarks)
        {
            var byteOrderMark = encoding.Preamble;
            if (bytes.AsSpan().StartsWith(byteOrderMark))
                return encoding.GetString(bytes, byteOrderMark.Length, bytes.Length - byteOrderMark.Length);
        }

        try
        {
            return new UTF8Encoding(false, true).GetString(bytes);
        }
        catch (DecoderFallbackException)
        {
            return Encoding.Latin1.GetString(bytes);
        }
    }

    /// <summary>Splits text into lines, normalizing CRLF/CR and removing a leading byte-order mark.</summary>
    public static string[] SplitLines(string content)
    {
        return content.TrimStart('﻿').Replace("\r\n", "\n", StringComparison.Ordinal).Replace('\r', '\n').Split('\n');
    }
}
