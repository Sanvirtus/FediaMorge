// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using Windows.Foundation;
using Windows.UI;
using Windows.UI.ViewManagement;
using Microsoft.UI.Xaml.Media;

namespace FediaMorge.App.Helpers.Skins;

/// <summary>Brushes painted from skin definitions (window backgrounds and gallery previews).</summary>
public static class SkinBrushes
{
    private const double DegreesToRadians = Math.PI / 180;
    private static readonly Color MaterialPreviewTop = Color.FromArgb(255, 0x2C, 0x2C, 0x34);
    private static readonly Color MaterialPreviewBottom = Color.FromArgb(255, 0x1C, 0x1C, 0x22);

    /// <summary>The skin's background gradient or color; Mica and Acrylic skins get a neutral dark preview.</summary>
    public static Brush CreateBackground(SkinBackground background)
    {
        var colors = background.GradientStops.Select(SkinColorMath.Parse).OfType<Color>().ToList();
        if (background.Kind is SkinBackgroundKind.Mica or SkinBackgroundKind.Acrylic || colors.Count == 0)
            colors = [MaterialPreviewTop, MaterialPreviewBottom];
        if (colors.Count == 1 || background.Kind == SkinBackgroundKind.Solid) return new SolidColorBrush(colors[0]);

        var angle = background.GradientAngle * DegreesToRadians;
        var direction = new Point(Math.Cos(angle) / 2, Math.Sin(angle) / 2);
        var brush = new LinearGradientBrush
        {
            StartPoint = new Point(0.5 - direction.X, 0.5 - direction.Y),
            EndPoint = new Point(0.5 + direction.X, 0.5 + direction.Y)
        };
        for (var index = 0; index < colors.Count; index++)
        {
            brush.GradientStops.Add(new GradientStop
                { Color = colors[index], Offset = (double)index / (colors.Count - 1) });
        }

        return brush;
    }

    /// <summary>The skin's accent, or the Windows accent color for skins that keep it.</summary>
    public static Color AccentColor(SkinDefinition skin)
    {
        return SkinColorMath.Parse(skin.Colors.Accent) ?? new UISettings().GetColorValue(UIColorType.Accent);
    }

    /// <summary>A solid brush for <paramref name="color" />, or <paramref name="fallback" /> when it is empty.</summary>
    public static SolidColorBrush Solid(string? color, Color fallback)
    {
        return new SolidColorBrush(SkinColorMath.Parse(color) ?? fallback);
    }
}
