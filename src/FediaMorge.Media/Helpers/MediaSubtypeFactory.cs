// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Media.Helpers;

/// <summary>
///     Builds Media Foundation subtype GUIDs. Most subtypes are "{tag}-0000-0010-8000-00AA00389B71" where the first
///     field is a FOURCC (video) or a WAVE_FORMAT tag (audio).
/// </summary>
internal static class MediaSubtypeFactory
{
    public const int WaveFormatPcm = 0x0001;
    public const int WaveFormatIeeeFloat = 0x0003;
    public const int WaveFormatMpegAudio = 0x0050;
    public const int WaveFormatMp3 = 0x0055;
    public const int WaveFormatWma2 = 0x0161;
    public const int WaveFormatWmaPro = 0x0162;
    public const int WaveFormatWmaLossless = 0x0163;
    public const int WaveFormatAacLatm = 0x1602;
    public const int WaveFormatAac = 0x1610;
    public const int WaveFormatDolbyAc3 = 0x2000;
    public const int WaveFormatOpus = 0x704F;
    public const int WaveFormatAlac = 0x6C61;
    public const int WaveFormatFlac = 0xF1AC;
    public const int Direct3DFormatX8R8G8B8 = 22;

    private const int BitsPerByte = 8;
    private const int GuidByteCount = 16;

    /// <summary>The Media Foundation / DirectShow base GUID that FOURCC and WAVE_FORMAT subtypes are derived from.</summary>
    private static readonly Guid BaseGuid = new("00000000-0000-0010-8000-00AA00389B71");

    /// <summary>"H264" → {34363248-0000-0010-8000-00AA00389B71}; characters are packed little-endian.</summary>
    public static Guid FromFourCharacterCode(string code)
    {
        var tag = 0;
        for (var characterIndex = 0; characterIndex < code.Length; characterIndex++)
            tag |= code[characterIndex] << (characterIndex * BitsPerByte);
        return FromFormatTag(tag);
    }

    /// <summary>Builds the base-GUID subtype for a FOURCC or WAVE_FORMAT tag (the tag replaces the first GUID field).</summary>
    public static Guid FromFormatTag(int tag)
    {
        Span<byte> bytes = stackalloc byte[GuidByteCount];
        BaseGuid.TryWriteBytes(bytes);
        BitConverter.TryWriteBytes(bytes, tag); // the first field is stored little-endian
        return new Guid(bytes);
    }

    /// <summary>The tag (first GUID field) of a subtype, or null when it is not a base-GUID subtype.</summary>
    public static int? TryGetFormatTag(Guid subtype)
    {
        var tag = BitConverter.ToInt32(subtype.ToByteArray(), 0);
        return subtype == FromFormatTag(tag) ? tag : null;
    }
}
