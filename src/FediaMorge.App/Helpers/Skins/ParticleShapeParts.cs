// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Numerics;
using Windows.UI;
using Microsoft.UI.Composition;

namespace FediaMorge.App.Helpers.Skins;

/// <summary>
///     Primitive pieces for <see cref="ParticleShapes" /> (ellipses and bars that can be turned) and the particles put
///     together from several of them: the heart and the bat. Sizes are fractions of the particle size.
/// </summary>
internal static class ParticleShapeParts
{
    private const float HeartLobeRadius = 0.2f;
    private const float HeartLobeX = 0.16f; // each lobe's distance from the middle
    private const float HeartLobeY = 0.38f;
    private const float HeartPointY = 0.58f; // the turned square's center; its lower corner is the heart's tip
    private const float HeartPointHalfDiagonal = 0.32f;
    private const float SquareTurnDegrees = 45;

    private const float BatBodyRadiusX = 0.08f;
    private const float BatBodyRadiusY = 0.15f;
    private const float BatHeadY = 0.34f;
    private const float BatHeadRadius = 0.07f;
    private const float BatWingX = 0.23f; // each wing's distance from the middle
    private const float BatWingY = 0.44f;
    private const float BatWingRadiusX = 0.24f;
    private const float BatWingRadiusY = 0.085f;
    private const float BatWingTilt = 18;
    private const float BatLowerWingX = 0.2f;
    private const float BatLowerWingY = 0.53f;
    private const float BatLowerWingRadiusX = 0.17f;
    private const float BatLowerWingRadiusY = 0.07f;
    private const float BatLowerWingTilt = -14;
    private const float BatEarOffsetX = 0.035f;
    private const float BatEarY = 0.27f;
    private const float BatEarRadius = 0.03f;

    /// <summary>A filled ellipse around <paramref name="center" />, optionally turned by <paramref name="degrees" />.</summary>
    public static CompositionSpriteShape Ellipse(Compositor compositor, Vector2 center, Vector2 radius, Color color,
        float degrees = 0)
    {
        var geometry = compositor.CreateEllipseGeometry();
        geometry.Radius = radius;
        var shape = compositor.CreateSpriteShape(geometry);
        shape.FillBrush = compositor.CreateColorBrush(color);
        shape.Offset = center;
        shape.RotationAngleInDegrees = degrees;
        return shape;
    }

    /// <summary>
    ///     A rounded bar of <paramref name="size" /> centered on <paramref name="center" />, turned by
    ///     <paramref name="degrees" />.
    /// </summary>
    public static CompositionSpriteShape Bar(Compositor compositor, Vector2 center, Vector2 size, float degrees,
        Color color)
    {
        var geometry = compositor.CreateRoundedRectangleGeometry();
        geometry.Size = size;
        geometry.Offset = -size / 2;
        geometry.CornerRadius = new Vector2(Math.Min(size.X, size.Y) / 2);
        var shape = compositor.CreateSpriteShape(geometry);
        shape.FillBrush = compositor.CreateColorBrush(color);
        shape.Offset = center;
        shape.RotationAngleInDegrees = degrees;
        return shape;
    }

    /// <summary>Two round lobes on top of a square turned on its corner.</summary>
    public static ShapeVisual Heart(Compositor compositor, float size, Color color)
    {
        var visual = ParticleShapes.NewShapeVisual(compositor, new Vector2(size));
        var middle = size / 2;
        var lobe = new Vector2(size * HeartLobeRadius);
        var side = size * HeartPointHalfDiagonal * MathF.Sqrt(2);
        var point = compositor.CreateRectangleGeometry();
        point.Size = new Vector2(side);
        point.Offset = -point.Size / 2;
        var tip = compositor.CreateSpriteShape(point);
        tip.FillBrush = compositor.CreateColorBrush(color);
        tip.Offset = new Vector2(middle, size * HeartPointY);
        tip.RotationAngleInDegrees = SquareTurnDegrees;
        visual.Shapes.Add(tip);
        visual.Shapes.Add(Ellipse(compositor, new Vector2(middle - size * HeartLobeX, size * HeartLobeY), lobe, color));
        visual.Shapes.Add(Ellipse(compositor, new Vector2(middle + size * HeartLobeX, size * HeartLobeY), lobe, color));
        return visual;
    }

    /// <summary>A bat seen from the front: body, head, ears and two scalloped wings.</summary>
    public static ShapeVisual Bat(Compositor compositor, float size, Color color)
    {
        var visual = ParticleShapes.NewShapeVisual(compositor, new Vector2(size));
        var middle = size / 2;
        foreach (var side in new[] { -1f, 1f })
        {
            visual.Shapes.Add(Ellipse(compositor, new Vector2(middle + side * size * BatWingX, size * BatWingY),
                new Vector2(size * BatWingRadiusX, size * BatWingRadiusY), color, -side * BatWingTilt));
            visual.Shapes.Add(Ellipse(compositor,
                new Vector2(middle + side * size * BatLowerWingX, size * BatLowerWingY),
                new Vector2(size * BatLowerWingRadiusX, size * BatLowerWingRadiusY), color, -side * BatLowerWingTilt));
            visual.Shapes.Add(Ellipse(compositor, new Vector2(middle + side * size * BatEarOffsetX, size * BatEarY),
                new Vector2(size * BatEarRadius), color));
        }

        visual.Shapes.Add(Ellipse(compositor, new Vector2(middle, size / 2),
            new Vector2(size * BatBodyRadiusX, size * BatBodyRadiusY), color));
        visual.Shapes.Add(Ellipse(compositor, new Vector2(middle, size * BatHeadY), new Vector2(size * BatHeadRadius),
            color));
        return visual;
    }
}
