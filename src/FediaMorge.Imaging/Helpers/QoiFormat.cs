// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Imaging.Helpers;

/// <summary>Constants and helpers of the "Quite OK Image" format (https://qoiformat.org/qoi-specification.pdf).</summary>
internal static class QoiFormat
{
    /// <summary>Chunk tag: 6-bit index into the running color array.</summary>
    public const byte IndexTag = 0x00;

    /// <summary>Chunk tag: small per-channel difference (2 bits each).</summary>
    public const byte DifferenceTag = 0x40;

    /// <summary>Chunk tag: green difference plus red/blue differences relative to green.</summary>
    public const byte LumaTag = 0x80;

    /// <summary>Chunk tag: run of the previous pixel.</summary>
    public const byte RunTag = 0xC0;

    /// <summary>Chunk tag: full RGB value follows.</summary>
    public const byte RgbTag = 0xFE;

    /// <summary>Chunk tag: full RGBA value follows.</summary>
    public const byte RgbaTag = 0xFF;

    /// <summary>The two high bits that identify a 2-bit chunk tag.</summary>
    public const byte TwoBitTagMask = 0xC0;

    /// <summary>The six low bits that carry the payload of a 2-bit-tag chunk.</summary>
    public const byte SixBitPayloadMask = 0x3F;

    /// <summary>Mask for a 2-bit field.</summary>
    public const int TwoBitMask = 0x03;

    /// <summary>Mask for a 4-bit field.</summary>
    public const int FourBitMask = 0x0F;

    /// <summary>Bias added to small differences (−2..1) so they are stored as 0..3.</summary>
    public const int SmallDifferenceBias = 2;

    /// <summary>Bias added to the luma green difference (−32..31) so it is stored as 0..63.</summary>
    public const int LumaGreenBias = 32;

    /// <summary>Bias added to the luma red/blue differences (−8..7) so they are stored as 0..15.</summary>
    public const int LumaRedBlueBias = 8;

    /// <summary>Header size: magic, width, height, channels, colorspace.</summary>
    public const int HeaderSize = 14;

    /// <summary>Longest run a single run chunk can encode (62, because 63/64 collide with the RGB/RGBA tags).</summary>
    public const int MaxRunLength = 62;

    /// <summary>Number of entries in the running color array.</summary>
    public const int IndexSize = 64;

    /// <summary>Header channel value meaning "RGBA".</summary>
    public const byte RgbaChannels = 4;

    /// <summary>Header colorspace value meaning "sRGB with linear alpha".</summary>
    public const byte SrgbColorSpace = 0;

    /// <summary>Byte offset of the width field in the header.</summary>
    public const int WidthOffset = 4;

    /// <summary>Byte offset of the height field in the header.</summary>
    public const int HeightOffset = 8;

    /// <summary>Byte offset of the channel-count field in the header.</summary>
    public const int ChannelsOffset = 12;

    /// <summary>Byte offset of the colorspace field in the header.</summary>
    public const int ColorSpaceOffset = 13;

    // QOI packs pixels as 0xRRGGBBAA (unlike the ARGB words used elsewhere).
    private const int RedShift = 24;
    private const int GreenShift = 16;
    private const int BlueShift = 8;
    private const uint ByteMask = 0xFF;

    // Multipliers of the spec's index hash: (r*3 + g*5 + b*7 + a*11) % 64.
    private const int RedHashFactor = 3;
    private const int GreenHashFactor = 5;
    private const int BlueHashFactor = 7;
    private const int AlphaHashFactor = 11;

    /// <summary>File signature "qoif".</summary>
    public static ReadOnlySpan<byte> Magic => "qoif"u8;

    /// <summary>Seven zero bytes followed by 0x01 terminate the stream.</summary>
    public static ReadOnlySpan<byte> EndMarker => [0, 0, 0, 0, 0, 0, 0, 1];

    /// <summary>True when <paramref name="header" /> starts with the QOI magic bytes.</summary>
    public static bool IsQoi(ReadOnlySpan<byte> header)
    {
        return header.Length >= Magic.Length && header[..Magic.Length].SequenceEqual(Magic);
    }

    /// <summary>Packs a pixel as 0xRRGGBBAA.</summary>
    public static uint Pack(byte red, byte green, byte blue, byte alpha)
    {
        return (uint)((red << RedShift) | (green << GreenShift) | (blue << BlueShift) | alpha);
    }

    /// <summary>Red channel of a packed pixel.</summary>
    public static byte Red(uint pixel)
    {
        return (byte)((pixel >> RedShift) & ByteMask);
    }

    /// <summary>Green channel of a packed pixel.</summary>
    public static byte Green(uint pixel)
    {
        return (byte)((pixel >> GreenShift) & ByteMask);
    }

    /// <summary>Blue channel of a packed pixel.</summary>
    public static byte Blue(uint pixel)
    {
        return (byte)((pixel >> BlueShift) & ByteMask);
    }

    /// <summary>Alpha channel of a packed pixel.</summary>
    public static byte Alpha(uint pixel)
    {
        return (byte)(pixel & ByteMask);
    }

    /// <summary>Position of a color in the running color array.</summary>
    public static int Hash(uint pixel)
    {
        return (Red(pixel) * RedHashFactor + Green(pixel) * GreenHashFactor + Blue(pixel) * BlueHashFactor +
                Alpha(pixel) * AlphaHashFactor) % IndexSize;
    }
}
