// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Buffers.Binary;
using System.Text;

namespace FediaMorge.Music.Helpers.Tagging;

/// <summary>
///     Reads a Vorbis comment block (used by FLAC, Ogg Vorbis and Opus): a vendor string, then "KEY=value" pairs,
///     every string preceded by its little-endian 32-bit length.
/// </summary>
internal static class VorbisCommentReader
{
    private const int LengthSize = sizeof(uint);

    /// <summary>Parses <paramref name="block" />; malformed data yields whatever was read up to that point.</summary>
    public static AudioTags Read(ReadOnlySpan<byte> block)
    {
        var fields = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var offset = 0;
        if (!TrySkipString(block, ref offset) || !TryReadLength(block, ref offset, out var count))
            return AudioTags.Empty;

        for (var commentIndex = 0;
             commentIndex < count && TryReadLength(block, ref offset, out var length);
             commentIndex++)
        {
            if (length > block.Length - offset) break;
            var comment = Encoding.UTF8.GetString(block.Slice(offset, length));
            offset += length;
            var equalsIndex = comment.IndexOf('=');
            if (equalsIndex > 0) fields.TryAdd(comment[..equalsIndex], comment[(equalsIndex + 1)..].Trim());
        }

        return new AudioTags
        {
            Title = fields.GetValueOrDefault("TITLE"),
            Artist = fields.GetValueOrDefault("ARTIST") ?? fields.GetValueOrDefault("ALBUMARTIST"),
            Album = fields.GetValueOrDefault("ALBUM"),
            Year = fields.GetValueOrDefault("DATE") ?? fields.GetValueOrDefault("YEAR"),
            Genre = fields.GetValueOrDefault("GENRE"),
            TrackNumber = fields.GetValueOrDefault("TRACKNUMBER")
        };
    }

    private static bool TrySkipString(ReadOnlySpan<byte> block, ref int offset)
    {
        if (!TryReadLength(block, ref offset, out var length) || length > block.Length - offset) return false;
        offset += length;
        return true;
    }

    private static bool TryReadLength(ReadOnlySpan<byte> block, ref int offset, out int length)
    {
        length = 0;
        if (offset + LengthSize > block.Length) return false;
        length = (int)Math.Min(BinaryPrimitives.ReadUInt32LittleEndian(block[offset..]), int.MaxValue);
        offset += LengthSize;
        return true;
    }
}
