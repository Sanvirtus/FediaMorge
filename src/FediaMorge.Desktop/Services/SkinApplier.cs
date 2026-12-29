// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using Avalonia;
using Avalonia.Media;
using Avalonia.Platform;
using Avalonia.Styling;
using FediaMorge.Desktop.Helpers;

namespace FediaMorge.Desktop.Services;

/// <summary>Turns the active skin into the resources the styles and views use.</summary>
public sealed class SkinApplier(Application application, DesktopServices services)
{
    private const double TransportButtonSize = 40;
    private const double PlayButtonSize = 52;
    private const double SoftCornerFraction = 0.28; // "soft" squares round about a quarter of their size
    private const double DarkThemeAccentShade = 0.36;
    private static readonly double[] ShadeSteps = [0.18, 0.36, 0.54];
    private static readonly Color DefaultAccent = Color.FromRgb(0x4C, 0x8D, 0xF6);

    /// <summary>Applies the saved skin and follows changes.</summary>
    public void Start()
    {
        Apply();
        services.AppearanceChanged += (_, _) => Apply();
        if (application.PlatformSettings is { } platform) platform.ColorValuesChanged += (_, _) => Apply();
    }

    private void Apply()
    {
        var skin = services.Skins.Find(services.Settings.Current.SkinId);
        var theme = skin.BaseTheme == AppTheme.System ? services.Settings.Current.Theme : skin.BaseTheme;
        application.RequestedThemeVariant = theme switch
        {
            AppTheme.Light => ThemeVariant.Light,
            AppTheme.Dark => ThemeVariant.Dark,
            _ => ThemeVariant.Default
        };
        var isDark = theme == AppTheme.Dark || (theme == AppTheme.System &&
                                                application.PlatformSettings?.GetColorValues().ThemeVariant ==
                                                PlatformThemeVariant.Dark);
        ApplyAccent(skin.Colors, isDark);
        ApplySurfaces(skin.Colors, isDark);
        ApplyShapes(skin.Shape);
    }

    private void ApplyAccent(SkinColors colors, bool isDark)
    {
        var accent = ColorMath.Parse(colors.Accent) ?? SystemAccent(isDark);
        var onAccent = new SolidColorBrush(ColorMath.Parse(colors.OnAccent) ?? ColorMath.TextOn(accent));
        var resources = application.Resources;
        resources["SystemAccentColor"] = accent;
        for (var step = 0; step < ShadeSteps.Length; step++)
        {
            resources[$"SystemAccentColorLight{step + 1}"] = ColorMath.Shade(accent, ShadeSteps[step]);
            resources[$"SystemAccentColorDark{step + 1}"] = ColorMath.Shade(accent, -ShadeSteps[step]);
        }

        foreach (var state in new[] { string.Empty, "PointerOver", "Pressed" })
            resources["AccentButtonForeground" + state] = onAccent;
        resources["SkinAccentBrush"] = new SolidColorBrush(accent);
        resources["SkinOnAccentBrush"] = onAccent;
        resources["SkinAccentTextBrush"] =
            new SolidColorBrush(ColorMath.Parse(colors.AccentText ?? colors.Accent) ?? accent);
    }

    /// <summary>The accent color of the system, lighter on a dark window, where it would be hard to see.</summary>
    private Color SystemAccent(bool isDark)
    {
        var accent = application.PlatformSettings?.GetColorValues().AccentColor1 ?? DefaultAccent;
        return isDark ? ColorMath.Shade(accent, DarkThemeAccentShade) : accent;
    }

    private void ApplySurfaces(SkinColors colors, bool isDark)
    {
        SetBrush("SkinSurfaceBrush", colors.Surface, isDark ? "#14FFFFFF" : "#B3FFFFFF");
        SetBrush("SkinSurfaceBorderBrush", colors.SurfaceBorder, isDark ? "#20FFFFFF" : "#18000000");
        SetBrush("SkinLayerBrush", colors.Layer, isDark ? "#0AFFFFFF" : "#80FFFFFF");
        SetBrush("SkinSecondaryTextBrush", colors.TextSecondary, isDark ? "#C5FFFFFF" : "#9E000000");
        SetBrush("SkinWindowBrush", null, isDark ? "#FF1F2026" : "#FFF3F3F6");
    }

    private void ApplyShapes(SkinShape shape)
    {
        var resources = application.Resources;
        resources["ControlCornerRadius"] = new CornerRadius(shape.ControlCornerRadius);
        resources["OverlayCornerRadius"] = new CornerRadius(shape.ControlCornerRadius * 2);
        resources["SkinCardCornerRadius"] = new CornerRadius(shape.CornerRadius);
        resources["SkinTransportCornerRadius"] = ButtonRadius(shape.ButtonShape, TransportButtonSize);
        resources["SkinPlayCornerRadius"] = ButtonRadius(shape.ButtonShape, PlayButtonSize);
    }

    private void SetBrush(string key, string? color, string fallback)
    {
        application.Resources[key] = new SolidColorBrush(ColorMath.Parse(color) ?? Color.Parse(fallback));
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
}
