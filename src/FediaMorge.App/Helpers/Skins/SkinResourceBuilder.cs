// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using Windows.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;

namespace FediaMorge.App.Helpers.Skins;

/// <summary>
///     Builds the resource dictionary that turns a skin into WinUI resources. It overrides the Windows theme keys used by
///     the controls (accent shades, card and layer fills, corner radii, the control font) and defines Fedia Morge's own
///     keys (heading and number fonts, transport button shapes) that the views reference.
/// </summary>
public static class SkinResourceBuilder
{
    /// <summary>Resource keys defined by Fedia Morge (defaults live in App.xaml).</summary>
    public const string CardCornerRadiusKey = "FediaCardCornerRadius";

    public const string HeadingFontKey = "FediaHeadingFontFamily";
    public const string NumberFontKey = "FediaNumberFontFamily";
    public const string TransportCornerRadiusKey = "FediaTransportCornerRadius";
    public const string PlayCornerRadiusKey = "FediaPlayCornerRadius";
    public const string MiniButtonCornerRadiusKey = "FediaMiniButtonCornerRadius";
    public const string MiniPlayCornerRadiusKey = "FediaMiniPlayCornerRadius";

    private const double TransportButtonSize = 44;
    private const double PlayButtonSize = 56;
    private const double MiniButtonSize = 34;
    private const double MiniPlayButtonSize = 38;
    private const double SoftCornerFraction = 0.28; // "soft" squares round about a quarter of their size
    private const double SecondaryAccentOpacity = 0.9;
    private const double TertiaryAccentOpacity = 0.8;
    private const string LightThemeName = "Light"; // "Default" holds the dark values, as in WinUI itself
    private static readonly string[] ThemeNames = ["Default", LightThemeName, "Dark"];
    private static readonly double[] LightShades = [0.18, 0.36, 0.54];
    private static readonly double[] DarkShades = [-0.18, -0.36, -0.54];

    /// <summary>Creates the resources for <paramref name="skin" />.</summary>
    public static ResourceDictionary Build(SkinDefinition skin)
    {
        var resources = new ResourceDictionary();
        foreach (var themeName in ThemeNames)
            resources.ThemeDictionaries[themeName] = BuildThemeColors(skin.Colors, themeName != LightThemeName);

        var controlRadius = new CornerRadius(skin.Shape.ControlCornerRadius);
        resources["ControlCornerRadius"] = controlRadius;
        resources["OverlayCornerRadius"] =
            new CornerRadius(skin.Shape.ControlCornerRadius * 2); // flyouts are rounder, as in Windows
        resources[CardCornerRadiusKey] = new CornerRadius(skin.Shape.CornerRadius);
        resources[TransportCornerRadiusKey] = ButtonRadius(skin.Shape.ButtonShape, TransportButtonSize);
        resources[PlayCornerRadiusKey] = ButtonRadius(skin.Shape.ButtonShape, PlayButtonSize);
        resources[MiniButtonCornerRadiusKey] = ButtonRadius(skin.Shape.ButtonShape, MiniButtonSize);
        resources[MiniPlayCornerRadiusKey] = ButtonRadius(skin.Shape.ButtonShape, MiniPlayButtonSize);

        if (SkinFontResolver.Resolve(skin.Fonts.Text, skin.Directory) is { } textFont)
            resources["ContentControlThemeFontFamily"] = textFont;
        if (SkinFontResolver.Resolve(skin.Fonts.Heading ?? skin.Fonts.Text, skin.Directory) is { } headingFont)
            resources[HeadingFontKey] = headingFont;
        if (SkinFontResolver.Resolve(skin.Fonts.Numbers, skin.Directory) is { } numberFont)
            resources[NumberFontKey] = numberFont;
        return resources;
    }

    private static CornerRadius ButtonRadius(ButtonShape shape, double size)
    {
        return new CornerRadius(shape switch
        {
            ButtonShape.Square => 0,
            ButtonShape.Soft => Math.Round(size * SoftCornerFraction),
            _ => size / 2
        });
    }

    private static ResourceDictionary BuildThemeColors(SkinColors colors, bool isDark)
    {
        var theme = new ResourceDictionary();
        if (SkinColorMath.Parse(colors.Accent) is { } accent)
        {
            AddAccent(theme, accent);
            SkinAccentAliases.Add(theme, accent, SkinColorMath.Parse(colors.OnAccent));
        }
        else
        {
            // No accent of its own: the Windows accent, set explicitly so no earlier skin's accent lingers.
            AddAccentFills(theme, SystemAccentPalette.Fill(isDark));
            SkinAccentAliases.Add(theme, SystemAccentPalette.Fill(isDark), SystemAccentPalette.OnFill(isDark));
        }

        AddAccentText(theme,
            SkinColorMath.Parse(colors.AccentText ?? colors.Accent) ?? SystemAccentPalette.Text(isDark));

        AddBrush(theme, "TextOnAccentFillColorPrimaryBrush", colors.OnAccent);
        AddBrush(theme, "CardBackgroundFillColorDefaultBrush", colors.Surface);
        AddBrush(theme, "CardStrokeColorDefaultBrush", colors.SurfaceBorder);
        AddBrush(theme, "LayerFillColorDefaultBrush", colors.Layer);
        AddBrush(theme, "TextFillColorSecondaryBrush", colors.TextSecondary);
        return theme;
    }

    /// <summary>The accent color and the six shades Windows derives from it; controls pick shades per theme and state.</summary>
    private static void AddAccent(ResourceDictionary theme, Color accent)
    {
        theme["SystemAccentColor"] = accent;
        for (var level = 0; level < LightShades.Length; level++)
        {
            theme[$"SystemAccentColorLight{level + 1}"] = SkinColorMath.Shade(accent, LightShades[level]);
            theme[$"SystemAccentColorDark{level + 1}"] = SkinColorMath.Shade(accent, DarkShades[level]);
        }

        AddAccentFills(theme, accent);
    }

    private static void AddAccentFills(ResourceDictionary theme, Color accent)
    {
        theme["AccentFillColorDefaultBrush"] = new SolidColorBrush(accent);
        theme["AccentFillColorSecondaryBrush"] =
            new SolidColorBrush(SkinColorMath.WithOpacity(accent, SecondaryAccentOpacity));
        theme["AccentFillColorTertiaryBrush"] =
            new SolidColorBrush(SkinColorMath.WithOpacity(accent, TertiaryAccentOpacity));
    }

    private static void AddAccentText(ResourceDictionary theme, Color accentText)
    {
        theme["AccentTextFillColorPrimaryBrush"] = new SolidColorBrush(accentText);
        theme["AccentTextFillColorSecondaryBrush"] = new SolidColorBrush(accentText);
        theme["AccentTextFillColorTertiaryBrush"] =
            new SolidColorBrush(SkinColorMath.WithOpacity(accentText, TertiaryAccentOpacity));
    }

    private static void AddBrush(ResourceDictionary theme, string key, string? color)
    {
        if (SkinColorMath.Parse(color) is { } value) theme[key] = new SolidColorBrush(value);
    }
}
