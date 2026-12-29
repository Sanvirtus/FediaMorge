// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using Windows.UI;
using Windows.UI.ViewManagement;
using Microsoft.UI;

namespace FediaMorge.App.Helpers.Skins;

/// <summary>
///     The Windows accent color in the shades Windows itself uses per theme, for skins without an accent of their own
///     (Classic). They are set explicitly: after another skin was active, controls would otherwise keep its accent.
/// </summary>
public static class SystemAccentPalette
{
    private static readonly UISettings Settings = new();

    /// <summary>Buttons, sliders and switches: a lighter shade on dark backgrounds, a darker one on light backgrounds.</summary>
    public static Color Fill(bool isDark)
    {
        return Settings.GetColorValue(isDark ? UIColorType.AccentLight2 : UIColorType.AccentDark1);
    }

    /// <summary>Accent-colored text and icons, one step further from the background than <see cref="Fill" />.</summary>
    public static Color Text(bool isDark)
    {
        return Settings.GetColorValue(isDark ? UIColorType.AccentLight3 : UIColorType.AccentDark2);
    }

    /// <summary>Text drawn on the accent fill.</summary>
    public static Color OnFill(bool isDark)
    {
        return isDark ? Colors.Black : Colors.White;
    }
}
