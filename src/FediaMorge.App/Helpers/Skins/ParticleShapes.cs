// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Numerics;
using Windows.UI;
using Microsoft.UI.Composition;

namespace FediaMorge.App.Helpers.Skins;

/// <summary>
///     Builds one particle visual per <see cref="ParticleShape" /> from compositor primitives (ellipses, rounded
///     rectangles and gradients), since free-form paths would need a third-party geometry library.
///     Every shape is drawn in a square of the particle size, with its center as the pivot.
/// </summary>
internal static class ParticleShapes
{
    private const float FullTurnDegrees = 360;
    private const float PetalAspect = 0.55f; // petals and leaves are ovals about half as wide as long
    private const float StreakThickness = 1.6f;
    private const float StarArmThickness = 0.14f;
    private const float StarCoreRadius = 0.12f;
    private const float SnowflakeArmThickness = 0.09f;
    private const float SnowflakeMinimumArm = 1.2f;
    private const float SnowflakeArmStep = 60;
    private const int SnowflakeArms = 3;
    private const float RingStroke = 0.07f;
    private const byte RingFillAlphaDivisor = 6;
    private const float RingHighlightRadius = 0.12f;
    private const float GlowMiddleStop = 0.4f;
    private const float GlowMiddleOpacity = 0.35f;
    private const float HeartTiltDegrees = 30;
    private const float DiamondAspect = 0.7f;

    /// <summary>A new visual of <paramref name="shape" />, <paramref name="size" /> pixels across.</summary>
    public static Visual Create(Compositor compositor, ParticleShape shape, float size, Color color, Random random)
    {
        return shape switch
        {
            ParticleShape.Square => CreateSquare(compositor, size, color),
            ParticleShape.Line => CreateStreak(compositor, size, color),
            ParticleShape.Glow => CreateGlow(compositor, size, color),
            ParticleShape.Petal => Turned(CreateOval(compositor, new Vector2(size, size * PetalAspect), color), random,
                FullTurnDegrees),
            ParticleShape.Star => Turned(CreateStar(compositor, size, color), random, FullTurnDegrees),
            ParticleShape.Snowflake => Turned(CreateSnowflake(compositor, size, color), random, FullTurnDegrees),
            ParticleShape.Heart => Tilted(ParticleShapeParts.Heart(compositor, size, color), random, HeartTiltDegrees),
            ParticleShape.Bat => ParticleShapeParts.Bat(compositor, size, color),
            ParticleShape.Ring => CreateRing(compositor, size, color),
            ParticleShape.Diamond => CreateDiamond(compositor, size, color),
            _ => CreateOval(compositor, new Vector2(size, size), color)
        };
    }

    private static SpriteVisual CreateSquare(Compositor compositor, float size, Color color)
    {
        var square = compositor.CreateSpriteVisual();
        square.Size = new Vector2(size);
        square.Brush = compositor.CreateColorBrush(color);
        return square;
    }

    /// <summary>A thin line that fades from transparent (tail) to the color (head).</summary>
    private static SpriteVisual CreateStreak(Compositor compositor, float length, Color color)
    {
        var gradient = compositor.CreateLinearGradientBrush();
        gradient.ColorStops.Add(compositor.CreateColorGradientStop(0, Color.FromArgb(0, color.R, color.G, color.B)));
        gradient.ColorStops.Add(compositor.CreateColorGradientStop(1, color));
        var streak = compositor.CreateSpriteVisual();
        streak.Size = new Vector2(length, StreakThickness);
        streak.Brush = gradient;
        return streak;
    }

    /// <summary>Light that is brightest in the middle and fades to nothing at the edge.</summary>
    private static SpriteVisual CreateGlow(Compositor compositor, float size, Color color)
    {
        var gradient = compositor.CreateRadialGradientBrush();
        gradient.ColorStops.Add(compositor.CreateColorGradientStop(0, color));
        gradient.ColorStops.Add(compositor.CreateColorGradientStop(GlowMiddleStop,
            Color.FromArgb((byte)(color.A * GlowMiddleOpacity), color.R, color.G, color.B)));
        gradient.ColorStops.Add(compositor.CreateColorGradientStop(1, Color.FromArgb(0, color.R, color.G, color.B)));
        var glow = compositor.CreateSpriteVisual();
        glow.Size = new Vector2(size);
        glow.Brush = gradient;
        glow.CenterPoint = new Vector3(size / 2, size / 2, 0);
        return glow;
    }

    private static ShapeVisual CreateOval(Compositor compositor, Vector2 size, Color color)
    {
        var visual = NewShapeVisual(compositor, size);
        visual.Shapes.Add(ParticleShapeParts.Ellipse(compositor, size / 2, size / 2, color));
        return visual;
    }

    /// <summary>A sparkle: a bright core with a long horizontal and vertical ray.</summary>
    private static ShapeVisual CreateStar(Compositor compositor, float size, Color color)
    {
        var visual = NewShapeVisual(compositor, new Vector2(size));
        var center = new Vector2(size / 2);
        var thickness = Math.Max(1, size * StarArmThickness);
        visual.Shapes.Add(ParticleShapeParts.Bar(compositor, center, new Vector2(size, thickness), 0, color));
        visual.Shapes.Add(ParticleShapeParts.Bar(compositor, center, new Vector2(thickness, size), 0, color));
        visual.Shapes.Add(ParticleShapeParts.Ellipse(compositor, center, new Vector2(size * StarCoreRadius), color));
        return visual;
    }

    /// <summary>Three bars crossing at 60° make six arms.</summary>
    private static ShapeVisual CreateSnowflake(Compositor compositor, float size, Color color)
    {
        var visual = NewShapeVisual(compositor, new Vector2(size));
        var center = new Vector2(size / 2);
        var arm = new Vector2(size, Math.Max(SnowflakeMinimumArm, size * SnowflakeArmThickness));
        for (var index = 0; index < SnowflakeArms; index++)
            visual.Shapes.Add(ParticleShapeParts.Bar(compositor, center, arm, index * SnowflakeArmStep, color));

        return visual;
    }

    /// <summary>A bubble: a thin outline, a faint fill and a small highlight.</summary>
    private static ShapeVisual CreateRing(Compositor compositor, float size, Color color)
    {
        var visual = NewShapeVisual(compositor, new Vector2(size));
        var radius = new Vector2(size / 2);
        var ring = ParticleShapeParts.Ellipse(compositor, radius, radius,
            Color.FromArgb((byte)(color.A / RingFillAlphaDivisor), color.R, color.G, color.B));
        ring.StrokeBrush = compositor.CreateColorBrush(color);
        ring.StrokeThickness = Math.Max(1, size * RingStroke);
        visual.Shapes.Add(ring);
        var highlight = new Vector2(size * RingHighlightRadius);
        visual.Shapes.Add(ParticleShapeParts.Ellipse(compositor, radius * 0.55f, highlight, color));
        return visual;
    }

    /// <summary>A square turned 45° and narrowed into a gem.</summary>
    private static ShapeVisual CreateDiamond(Compositor compositor, float size, Color color)
    {
        var visual = NewShapeVisual(compositor, new Vector2(size));
        var side = size / MathF.Sqrt(2);
        var gem = ParticleShapeParts.Bar(compositor, new Vector2(size / 2), new Vector2(side), FullTurnDegrees / 8,
            color);
        visual.Shapes.Add(gem);
        visual.Scale = new Vector3(DiamondAspect, 1, 1);
        return visual;
    }

    /// <summary>An empty shape visual of <paramref name="size" /> that turns around its center.</summary>
    internal static ShapeVisual NewShapeVisual(Compositor compositor, Vector2 size)
    {
        var visual = compositor.CreateShapeVisual();
        visual.Size = size;
        visual.CenterPoint = new Vector3(size / 2, 0);
        return visual;
    }

    private static Visual Turned(Visual visual, Random random, float range)
    {
        visual.RotationAngleInDegrees = random.NextSingle() * range;
        return visual;
    }

    private static Visual Tilted(Visual visual, Random random, float range)
    {
        visual.RotationAngleInDegrees = (random.NextSingle() - 0.5f) * range;
        return visual;
    }
}
