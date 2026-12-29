// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Imaging.Helpers;

/// <summary>
///     Byte layout of FediaMorge's in-memory pixels (BGRA, one byte per channel) and of packed 32-bit
///     ARGB words (alpha in the highest byte), plus helpers to read and build them.
/// </summary>
public static class PixelLayout
{
    /// <summary>Bytes used by one BGRA pixel.</summary>
    public const int BytesPerPixel = 4;

    /// <summary>Offset of the blue byte inside a BGRA pixel.</summary>
    public const int BlueOffset = 0;

    /// <summary>Offset of the green byte inside a BGRA pixel.</summary>
    public const int GreenOffset = 1;

    /// <summary>Offset of the red byte inside a BGRA pixel.</summary>
    public const int RedOffset = 2;

    /// <summary>Offset of the alpha byte inside a BGRA pixel.</summary>
    public const int AlphaOffset = 3;

    /// <summary>Alpha value of a fully opaque pixel.</summary>
    public const byte OpaqueAlpha = 255;

    /// <summary>Largest value a single 8-bit channel can hold.</summary>
    public const int ChannelMaximum = 255;

    /// <summary>Number of distinct values of an 8-bit channel.</summary>
    public const int ChannelValueCount = 256;

    /// <summary>Mask that keeps the lowest 8 bits (one channel) of a packed word.</summary>
    public const uint ChannelMask = 0xFF;

    /// <summary>Bit position of alpha in a packed ARGB word.</summary>
    public const int AlphaShift = 24;

    /// <summary>Bit position of red in a packed ARGB word.</summary>
    public const int RedShift = 16;

    /// <summary>Bit position of green in a packed ARGB word.</summary>
    public const int GreenShift = 8;

    /// <summary>Bit position of blue in a packed ARGB word.</summary>
    public const int BlueShift = 0;

    /// <summary>Bits per channel; also the distance between neighbouring channel shifts.</summary>
    public const int BitsPerChannel = 8;

    /// <summary>Extracts the alpha channel of a packed ARGB word.</summary>
    public static uint Alpha(uint argb)
    {
        return (argb >> AlphaShift) & ChannelMask;
    }

    /// <summary>Extracts the red channel of a packed ARGB word.</summary>
    public static uint Red(uint argb)
    {
        return (argb >> RedShift) & ChannelMask;
    }

    /// <summary>Extracts the green channel of a packed ARGB word.</summary>
    public static uint Green(uint argb)
    {
        return (argb >> GreenShift) & ChannelMask;
    }

    /// <summary>Extracts the blue channel of a packed ARGB word.</summary>
    public static uint Blue(uint argb)
    {
        return (argb >> BlueShift) & ChannelMask;
    }

    /// <summary>Packs four channel values (each 0–255) into one ARGB word.</summary>
    public static uint PackArgb(uint alpha, uint red, uint green, uint blue)
    {
        return ((alpha & ChannelMask) << AlphaShift) |
               ((red & ChannelMask) << RedShift) |
               ((green & ChannelMask) << GreenShift) |
               ((blue & ChannelMask) << BlueShift);
    }
}
