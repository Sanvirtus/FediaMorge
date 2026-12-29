// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Buffers.Binary;
using System.Text;

namespace FediaMorge.Subtitles.Helpers.Containers;

/// <summary>Decodes the text of MP4 timed-text samples.</summary>
internal static class Mp4SampleDecoder
{
    private const int TextLengthPrefixSize = 2;
    private const byte Utf16BomFirstByte = 0xFE;
    private const byte Utf16BomSecondByte = 0xFF;

    /// <summary>Returns the plain text of a sample (empty for gap samples).</summary>
    public static string Decode(byte[] sample, string sampleFormat)
    {
        return sampleFormat == "wvtt" ? DecodeWebVtt(sample) : DecodeTx3g(sample);
    }

    /// <summary>3GPP timed text: 16-bit text length, then UTF-8 (or BOM-marked UTF-16) text, then optional style boxes.</summary>
    private static string DecodeTx3g(byte[] sample)
    {
        if (sample.Length < TextLengthPrefixSize) return string.Empty;
        var textLength = Math.Min(BinaryPrimitives.ReadUInt16BigEndian(sample), sample.Length - TextLengthPrefixSize);

        var hasUtf16Bom = textLength >= 2 && sample[TextLengthPrefixSize] == Utf16BomFirstByte &&
                          sample[TextLengthPrefixSize + 1] == Utf16BomSecondByte;
        if (hasUtf16Bom) return Encoding.BigEndianUnicode.GetString(sample, TextLengthPrefixSize + 2, textLength - 2);

        return Encoding.UTF8.GetString(sample, TextLengthPrefixSize, textLength)
            .Replace("\r\n", "\n", StringComparison.Ordinal);
    }

    /// <summary>ISO WebVTT samples: 'vttc' cue boxes each containing a 'payl' box with the cue text.</summary>
    private static string DecodeWebVtt(byte[] sample)
    {
        var lines = new List<string>();
        foreach (var cueBox in Mp4BoxReader.ReadBoxes(sample, 0, sample.Length).Where(box => box.Type == "vttc"))
        {
            var children = Mp4BoxReader.ReadBoxes(sample, (int)cueBox.PayloadStart, (int)cueBox.PayloadSize);
            foreach (var payloadBox in children.Where(box => box.Type == "payl"))
            {
                lines.Add(VttParser.CleanMarkup(Encoding.UTF8.GetString(sample, (int)payloadBox.PayloadStart,
                    (int)payloadBox.PayloadSize)));
            }
        }

        return string.Join('\n', lines);
    }
}
