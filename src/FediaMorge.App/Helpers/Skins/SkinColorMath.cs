// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using Windows.UI;
using FediaMorge.Skins.Helpers;

namespace FediaMorge.App.Helpers.Skins;

/// <summary>Turns skin color strings into WinUI colors and derives lighter/darker accent shades.</summary>
public static class SkinColorMath
{
    private const int AlphaShift = 24; // 0xAARRGGBB: alpha in bits 24–31
    private const int RedShift = 16; // red in bits 16–23
    private const int GreenShift = 8; // green in bits 8–15
    private const uint ByteMask = 0xFF;

    /// <summary>The parsed color, or null when <paramref name="text" /> is empty or invalid.</summary>
    public static Color? Parse(string? text)
    {
        return SkinColorParser.TryParse(text, out var argb)
            ? Color.FromArgb((byte)((argb >> AlphaShift) & ByteMask), (byte)((argb >> RedShift) & ByteMask),
                (byte)((argb >> GreenShift) & ByteMask), (byte)(argb & ByteMask))
            : null;
    }

    /// <summary>
    ///     Mixes <paramref name="color" /> towards white (<paramref name="amount" /> &gt; 0) or black (&lt; 0), like the
    ///     Light1–3 / Dark1–3 accent shades Windows derives from the accent color.
    /// </summary>
    public static Color Shade(Color color, double amount)
    {
        var target = amount > 0 ? byte.MaxValue : byte.MinValue;
        var weight = Math.Abs(amount);

        byte Mix(byte channel)
        {
            return (byte)Math.Round(channel + (target - channel) * weight);
        }

        return Color.FromArgb(color.A, Mix(color.R), Mix(color.G), Mix(color.B));
    }

    /// <summary>The same color with a different opacity (0–1).</summary>
    public static Color WithOpacity(Color color, double opacity)
    {
        return Color.FromArgb((byte)Math.Round(byte.MaxValue * Math.Clamp(opacity, 0, 1)), color.R, color.G, color.B);
    }
}
