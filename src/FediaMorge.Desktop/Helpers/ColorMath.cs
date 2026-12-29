// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using Avalonia.Media;
using FediaMorge.Skins.Helpers;

namespace FediaMorge.Desktop.Helpers;

/// <summary>Colors for skins and genre cards.</summary>
public static class ColorMath
{
    private const double RedWeight = 0.299; // perceived brightness (ITU-R BT.601)
    private const double GreenWeight = 0.587;
    private const double BlueWeight = 0.114;
    private const double DarkTextThreshold = 160;
    private const uint OpaqueAlpha = 0xFF000000;
    private static readonly Color DarkText = Color.FromRgb(0x1A, 0x1A, 0x1A);

    /// <summary>The color, or null when <paramref name="text" /> is empty or invalid.</summary>
    public static Color? Parse(string? text)
    {
        return SkinColorParser.TryParse(text, out var argb) ? Color.FromUInt32(argb) : null;
    }

    /// <summary>An opaque color from 0xRRGGBB.</summary>
    public static Color FromRgb(uint rgb)
    {
        return Color.FromUInt32(OpaqueAlpha | rgb);
    }

    /// <summary>Black or white, whichever reads better on <paramref name="background" />.</summary>
    public static Color TextOn(Color background)
    {
        var brightness = RedWeight * background.R + GreenWeight * background.G + BlueWeight * background.B;
        return brightness > DarkTextThreshold ? DarkText : Colors.White;
    }

    /// <summary>Mixes towards white (<paramref name="amount" /> &gt; 0) or black (&lt; 0).</summary>
    public static Color Shade(Color color, double amount)
    {
        var target = amount > 0 ? byte.MaxValue : byte.MinValue;
        var weight = Math.Abs(amount);
        return Color.FromArgb(color.A, Mix(color.R), Mix(color.G), Mix(color.B));

        byte Mix(byte channel)
        {
            return (byte)Math.Round(channel + (target - channel) * weight);
        }
    }
}
