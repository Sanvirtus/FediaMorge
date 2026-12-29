// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using Windows.Foundation;
using Windows.UI;
using Windows.UI.ViewManagement;
using FediaMorge.App.Helpers.Skins;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using Microsoft.UI.Xaml.Shapes;
using Path = System.IO.Path;
using ShapePath = Microsoft.UI.Xaml.Shapes.Path;

namespace FediaMorge.App.Views.Skins;

/// <summary>
///     The painted window background of a skin, layered from back to front: gradient, radial glows, picture, line grid
///     and animated particle effects. It ignores the mouse; the window content sits on top of it.
/// </summary>
public sealed partial class SkinBackdrop : Grid
{
    private const double GridLineThickness = 1;

    private readonly List<ParticleField> _effects = [];
    private readonly List<(RadialGradientBrush Brush, SkinGlow Glow)> _glows = [];
    private ShapePath? _gridLines;
    private double _gridSpacing;

    /// <summary>Creates an empty backdrop.</summary>
    public SkinBackdrop()
    {
        IsHitTestVisible = false;
        SizeChanged += (_, _) => UpdateSizeDependentLayers();
        Unloaded += (_, _) => ClearEffects();
    }

    /// <summary>Shows <paramref name="skin" />'s background; Mica and Acrylic skins leave it transparent for the material.</summary>
    public void Show(SkinDefinition skin)
    {
        ClearEffects();
        Children.Clear();
        _glows.Clear();
        _gridLines = null;

        var background = skin.Background;
        if (background.Kind is SkinBackgroundKind.Gradient or SkinBackgroundKind.Image or SkinBackgroundKind.Solid)
            Children.Add(new Rectangle { Fill = SkinBrushes.CreateBackground(background) });
        foreach (var glow in background.Glows) AddGlow(glow);
        if (background.Kind == SkinBackgroundKind.Image) AddImage(skin);
        if (SkinColorMath.Parse(background.GridColor) is { } gridColor) AddGridLines(gridColor, background.GridSpacing);
        if (new UISettings().AnimationsEnabled) AddEffects(skin.Effects);
        UpdateSizeDependentLayers();
    }

    /// <summary>Stops and frees the animated layers when the window closes, while its compositor still exists.</summary>
    public void Release()
    {
        ClearEffects();
        Children.Clear();
    }

    /// <summary>A soft spot of light: the color in the middle fading to transparent at the edge.</summary>
    private void AddGlow(SkinGlow glow)
    {
        if (SkinColorMath.Parse(glow.Color) is not { } color) return;
        var brush = new RadialGradientBrush { MappingMode = BrushMappingMode.Absolute };
        brush.GradientStops.Add(new GradientStop { Color = color, Offset = 0 });
        brush.GradientStops.Add(new GradientStop { Color = SkinColorMath.WithOpacity(color, 0), Offset = 1 });
        _glows.Add((brush, glow));
        Children.Add(new Rectangle { Fill = brush });
    }

    private void AddImage(SkinDefinition skin)
    {
        if (skin.Directory is null || string.IsNullOrWhiteSpace(skin.Background.Image)) return;
        var path = Path.GetFullPath(Path.Combine(skin.Directory, skin.Background.Image));
        if (!path.StartsWith(skin.Directory, StringComparison.OrdinalIgnoreCase) || !File.Exists(path)) return;
        Children.Add(new Image
        {
            Source = new BitmapImage(new Uri(path)),
            Stretch = Stretch.UniformToFill,
            Opacity = skin.Background.ImageOpacity
        });
    }

    private void AddGridLines(Color color, double spacing)
    {
        _gridSpacing = spacing;
        _gridLines = new ShapePath { Stroke = new SolidColorBrush(color), StrokeThickness = GridLineThickness };
        Children.Add(_gridLines);
    }

    private void AddEffects(IEnumerable<SkinEffect> effects)
    {
        foreach (var effect in effects.Where(effect => effect.Kind == AmbientEffectKind.Particles && effect.Count > 0))
        {
            var layer = new Grid();
            Children.Add(layer);
            _effects.Add(new ParticleField(layer, effect));
        }
    }

    /// <summary>Glows stay circular and the grid fills the window whatever its size.</summary>
    private void UpdateSizeDependentLayers()
    {
        var width = ActualWidth;
        var height = ActualHeight;
        if (width < 1 || height < 1) return;

        foreach (var (brush, glow) in _glows)
        {
            brush.Center = new Point(glow.CenterX * width, glow.CenterY * height);
            brush.GradientOrigin = brush.Center;
            brush.RadiusX = brush.RadiusY = glow.Radius * Math.Max(width, height);
        }

        if (_gridLines is not null) _gridLines.Data = CreateGrid(width, height, _gridSpacing);
    }

    private static GeometryGroup CreateGrid(double width, double height, double spacing)
    {
        var lines = new GeometryGroup();
        for (var horizontal = spacing; horizontal < width; horizontal += spacing)
        {
            lines.Children.Add(new LineGeometry
                { StartPoint = new Point(horizontal, 0), EndPoint = new Point(horizontal, height) });
        }

        for (var vertical = spacing; vertical < height; vertical += spacing)
        {
            lines.Children.Add(new LineGeometry
                { StartPoint = new Point(0, vertical), EndPoint = new Point(width, vertical) });
        }

        return lines;
    }

    private void ClearEffects()
    {
        foreach (var effect in _effects) effect.Dispose();
        _effects.Clear();
    }
}
