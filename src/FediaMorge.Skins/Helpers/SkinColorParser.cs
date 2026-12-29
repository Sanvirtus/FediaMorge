// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Globalization;

namespace FediaMorge.Skins.Helpers;

/// <summary>Parses skin colors written as "#RRGGBB" or "#AARRGGBB".</summary>
public static class SkinColorParser
{
    private const int RgbLength = 6;
    private const int ArgbLength = 8;
    private const uint OpaqueAlpha = 0xFF000000; // alpha byte for colors written without one

    /// <summary>Returns the color as 0xAARRGGBB, or false when <paramref name="text" /> is not a valid color.</summary>
    public static bool TryParse(string? text, out uint argb)
    {
        argb = 0;
        if (string.IsNullOrWhiteSpace(text)) return false;

        var digits = text.Trim().TrimStart('#');
        if (digits.Length is not (RgbLength or ArgbLength)) return false;
        if (!uint.TryParse(digits, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var value)) return false;

        argb = digits.Length == RgbLength ? OpaqueAlpha | value : value;
        return true;
    }

    /// <summary>True for a valid color string.</summary>
    public static bool IsValid(string? text)
    {
        return TryParse(text, out _);
    }
}
