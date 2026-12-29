// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Text;

namespace FediaMorge.Music.Helpers.Streaming;

/// <summary>
///     Parses Shoutcast/Icecast in-band metadata: a text block such as
///     <c>
///         StreamTitle='Artist -
///         Title';StreamUrl='';
///     </c>
///     padded with zero bytes, sent every "icy-metaint" bytes of audio.
/// </summary>
internal static class IcyMetadataParser
{
    /// <summary>The length byte counts units of 16 bytes.</summary>
    public const int LengthUnit = 16;

    private const string StreamTitleKey = "StreamTitle='";
    private const string FieldTerminator = "';";

    /// <summary>
    ///     Returns the StreamTitle value from <paramref name="block" />, or null when the block has none.
    ///     Stations disagree on the text encoding: valid UTF-8 is used as such, anything else is read as Latin-1.
    /// </summary>
    public static string? ReadStreamTitle(ReadOnlySpan<byte> block)
    {
        var zeroIndex = block.IndexOf((byte)0);
        var text = Decode(zeroIndex < 0 ? block : block[..zeroIndex]);
        var start = text.IndexOf(StreamTitleKey, StringComparison.OrdinalIgnoreCase);
        if (start < 0) return null;

        start += StreamTitleKey.Length;
        var end = text.IndexOf(FieldTerminator, start, StringComparison.Ordinal);
        if (end < 0)
        {
            var lastQuote = text.LastIndexOf('\'');
            end = lastQuote >= start ? lastQuote : text.Length;
        }

        var title = text[start..end].Trim();
        return title.Length == 0 ? null : title;
    }

    private static string Decode(ReadOnlySpan<byte> bytes)
    {
        try
        {
            return new UTF8Encoding(false, true).GetString(bytes);
        }
        catch (DecoderFallbackException)
        {
            return Encoding.Latin1.GetString(bytes);
        }
    }
}
