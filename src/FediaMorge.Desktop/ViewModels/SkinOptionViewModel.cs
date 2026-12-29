// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using Avalonia;
using Avalonia.Media;
using FediaMorge.Desktop.Helpers;

namespace FediaMorge.Desktop.ViewModels;

/// <summary>A skin in the settings, with a small preview of its colors.</summary>
public sealed class SkinOptionViewModel(SkinDefinition skin)
{
    private static readonly Color DefaultColor = Color.FromRgb(0x50, 0x58, 0x68);

    public string Id => skin.Id;

    public string Name => skin.Name;

    /// <summary>The background of the skin, small.</summary>
    public IBrush Preview { get; } = CreatePreview(skin);

    public IBrush Accent { get; } = new SolidColorBrush(ColorMath.Parse(skin.Colors.Accent) ?? Colors.White);

    private static LinearGradientBrush CreatePreview(SkinDefinition skin)
    {
        var colors = skin.Background.GradientStops.Select(ColorMath.Parse).OfType<Color>().ToList();
        if (colors.Count == 0) colors.Add(DefaultColor);
        var brush = new LinearGradientBrush { EndPoint = new RelativePoint(1, 1, RelativeUnit.Relative) };
        for (var index = 0; index < colors.Count; index++)
            brush.GradientStops.Add(new GradientStop(colors[index], index / Math.Max(1.0, colors.Count - 1)));
        return brush;
    }
}
