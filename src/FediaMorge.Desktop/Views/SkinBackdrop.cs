// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using FediaMorge.Common.Helpers;
using FediaMorge.Desktop.Helpers;

namespace FediaMorge.Desktop.Views;

/// <summary>Draws the background of a skin: gradient, glows, picture and grid lines.</summary>
public sealed class SkinBackdrop : Control
{
    private const double DegreesPerHalfTurn = 180;
    private const double Half = 0.5;
    private Bitmap? _picture;
    private SkinBackground _skin = new();

    /// <summary>Creates an empty backdrop.</summary>
    public SkinBackdrop()
    {
        IsHitTestVisible = false;
    }

    /// <summary>Shows the background of <paramref name="skin" />; Mica and Acrylic, which only Windows has, stay plain.</summary>
    public void Show(SkinDefinition skin)
    {
        _skin = skin.Background;
        _picture?.Dispose();
        _picture = LoadPicture(skin);
        InvalidateVisual();
    }

    /// <inheritdoc />
    public override void Render(DrawingContext context)
    {
        var area = new Rect(Bounds.Size);
        if (_skin.Kind is SkinBackgroundKind.Gradient or SkinBackgroundKind.Solid or SkinBackgroundKind.Image)
            context.FillRectangle(CreateGradient(), area);
        foreach (var glow in _skin.Glows) DrawGlow(context, area, glow);
        if (_picture is not null) DrawPicture(context, area, _picture);
        if (ColorMath.Parse(_skin.GridColor) is { } gridColor) DrawGrid(context, area, gridColor);
    }

    private LinearGradientBrush CreateGradient()
    {
        var angle = _skin.GradientAngle * Math.PI / DegreesPerHalfTurn;
        var direction = new Vector(Math.Cos(angle), Math.Sin(angle)) * Half;
        var brush = new LinearGradientBrush
        {
            StartPoint = new RelativePoint(Half - direction.X, Half - direction.Y, RelativeUnit.Relative),
            EndPoint = new RelativePoint(Half + direction.X, Half + direction.Y, RelativeUnit.Relative)
        };
        var colors = _skin.GradientStops.Select(ColorMath.Parse).OfType<Color>().ToList();
        for (var index = 0; index < colors.Count; index++)
            brush.GradientStops.Add(new GradientStop(colors[index], index / Math.Max(1.0, colors.Count - 1)));
        return brush;
    }

    /// <summary>A soft spot of light: the color in the middle fading to transparent at the edge.</summary>
    private static void DrawGlow(DrawingContext context, Rect area, SkinGlow glow)
    {
        if (ColorMath.Parse(glow.Color) is not { } color) return;
        var radius = glow.Radius * Math.Max(area.Width, area.Height);
        var brush = new RadialGradientBrush
        {
            GradientStops =
            {
                new GradientStop(color, 0), new GradientStop(Color.FromArgb(0, color.R, color.G, color.B), 1)
            }
        };
        context.DrawEllipse(brush, null, new Point(glow.CenterX * area.Width, glow.CenterY * area.Height), radius,
            radius);
    }

    private void DrawPicture(DrawingContext context, Rect area, Bitmap picture)
    {
        var scale = Math.Max(area.Width / picture.Size.Width, area.Height / picture.Size.Height);
        using (context.PushClip(area))
        using (context.PushOpacity(_skin.ImageOpacity))
            context.DrawImage(picture, area.CenterRect(new Rect(picture.Size * scale)));
    }

    private void DrawGrid(DrawingContext context, Rect area, Color color)
    {
        var pen = new Pen(new SolidColorBrush(color));
        for (var x = _skin.GridSpacing; x < area.Width; x += _skin.GridSpacing)
            context.DrawLine(pen, new Point(x, 0), new Point(x, area.Height));
        for (var y = _skin.GridSpacing; y < area.Height; y += _skin.GridSpacing)
            context.DrawLine(pen, new Point(0, y), new Point(area.Width, y));
    }

    /// <summary>The picture of a skin of the user; only files inside the folder of the skin are read.</summary>
    private static Bitmap? LoadPicture(SkinDefinition skin)
    {
        if (skin.Background.Kind != SkinBackgroundKind.Image || skin.Directory is null ||
            string.IsNullOrWhiteSpace(skin.Background.Image)) return null;
        var path = Path.GetFullPath(Path.Combine(skin.Directory, skin.Background.Image));
        var folder = Path.TrimEndingDirectorySeparator(Path.GetFullPath(skin.Directory)) + Path.DirectorySeparatorChar;
        if (!path.StartsWith(folder, FileNameComparison.Comparison) || !File.Exists(path)) return null;
        try
        {
            return new Bitmap(path);
        }
        catch (Exception exception) when (exception is IOException or ArgumentException or UnauthorizedAccessException)
        {
            DesktopLog.Write(exception);
            return null;
        }
    }
}
