// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Media.Helpers;

/// <summary>Friendly codec names for Media Foundation subtypes ("H264", "AAC", …).</summary>
internal static class MediaCodecNames
{
    private const char FirstPrintableCharacter = ' ';
    private const char LastPrintableCharacter = '~';
    private const int FourCharacterCodeLength = 4;

    private static readonly Dictionary<int, string> KnownTags = new()
    {
        [MediaSubtypeFactory.WaveFormatPcm] = "PCM",
        [MediaSubtypeFactory.WaveFormatIeeeFloat] = "PCM float",
        [MediaSubtypeFactory.WaveFormatMp3] = "MP3",
        [MediaSubtypeFactory.WaveFormatMpegAudio] = "MPEG audio",
        [MediaSubtypeFactory.WaveFormatAac] = "AAC",
        [MediaSubtypeFactory.WaveFormatAacLatm] = "AAC (LATM)",
        [MediaSubtypeFactory.WaveFormatWma2] = "WMA",
        [MediaSubtypeFactory.WaveFormatWmaPro] = "WMA Pro",
        [MediaSubtypeFactory.WaveFormatWmaLossless] = "WMA Lossless",
        [MediaSubtypeFactory.WaveFormatDolbyAc3] = "AC-3",
        [MediaSubtypeFactory.WaveFormatFlac] = "FLAC",
        [MediaSubtypeFactory.WaveFormatOpus] = "Opus",
        [MediaSubtypeFactory.WaveFormatAlac] = "ALAC",
        [MediaSubtypeFactory.Direct3DFormatX8R8G8B8] = "RGB32"
    };

    /// <summary>Returns a readable codec name; printable FOURCCs (H264, HEVC, VP90, AV01) are shown as-is.</summary>
    public static string Describe(Guid subtype)
    {
        if (MediaSubtypeFactory.TryGetFormatTag(subtype) is not { } tag) return "other";
        if (KnownTags.TryGetValue(tag, out var name)) return name;

        var characters = subtype.ToByteArray().Take(FourCharacterCodeLength).Select(value => (char)value).ToArray();
        var isPrintable =
            characters.All(character => character is >= FirstPrintableCharacter and <= LastPrintableCharacter);
        return isPrintable ? new string(characters).Trim() : $"0x{tag:X}";
    }
}
