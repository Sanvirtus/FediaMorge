// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using Avalonia;
using Avalonia.Media;
using Avalonia.Media.Immutable;

namespace FediaMorge.Desktop.Helpers.Particles;

/// <summary>Builds the look of every <see cref="ParticleShape" />, inside a square of the particle size.</summary>
internal static class ParticleShapes
{
    private const double PetalAspect = 0.55; // petals and leaves are ovals about half as wide as long
    private const double StreakThickness = 1.6;
    private const double StarArmThickness = 0.14;
    private const double StarCoreRadius = 0.12;
    private const double SnowflakeArmThickness = 0.09;
    private const double SnowflakeMinimumArm = 1.2;
    private const double SnowflakeArmStep = 60;
    private const int SnowflakeArms = 3;
    private const double RingStroke = 0.07;
    private const int RingFillAlphaDivisor = 6;
    private const double RingHighlightRadius = 0.12;
    private const double RingHighlightPlace = 0.275;
    private const double GlowMiddleStop = 0.4;
    private const double GlowMiddleOpacity = 0.35;
    private const double DiamondAspect = 0.7;
    private const double DiamondTurn = 45;
    private const double Half = 0.5;

    /// <summary>The parts of a <paramref name="shape" />, <paramref name="size" /> pixels across.</summary>
    public static IReadOnlyList<ParticlePart> Create(ParticleShape shape, double size, Color color)
    {
        var fill = new ImmutableSolidColorBrush(color);
        return shape switch
        {
            ParticleShape.Square => [new ParticlePart(new RectangleGeometry(new Rect(0, 0, size, size)), fill)],
            ParticleShape.Line => [CreateStreak(size, color)],
            ParticleShape.Glow => [CreateGlow(size, color)],
            ParticleShape.Petal => [new ParticlePart(CreateOval(size, size * PetalAspect), fill)],
            ParticleShape.Star => [new ParticlePart(CreateStar(size), fill)],
            ParticleShape.Snowflake => [new ParticlePart(CreateSnowflake(size), fill)],
            ParticleShape.Heart => [new ParticlePart(ParticleShapeParts.Heart(size), fill)],
            ParticleShape.Bat => [new ParticlePart(ParticleShapeParts.Bat(size), fill)],
            ParticleShape.Ring => CreateRing(size, color),
            ParticleShape.Diamond => [new ParticlePart(CreateDiamond(size), fill)],
            _ => [new ParticlePart(CreateOval(size, size), fill)]
        };
    }

    /// <summary>A thin line that fades from transparent (tail) to the color (head).</summary>
    private static ParticlePart CreateStreak(double length, Color color)
    {
        var gradient = new ImmutableLinearGradientBrush(
            [new ImmutableGradientStop(0, WithAlpha(color, 0)), new ImmutableGradientStop(1, color)],
            startPoint: RelativePoint.TopLeft, endPoint: new RelativePoint(1, 0, RelativeUnit.Relative));
        return new ParticlePart(new RectangleGeometry(new Rect(0, 0, length, StreakThickness)), gradient);
    }

    /// <summary>Light that is brightest in the middle and fades to nothing at the edge.</summary>
    private static ParticlePart CreateGlow(double size, Color color)
    {
        var gradient = new ImmutableRadialGradientBrush(
            new ImmutableGradientStop[]
            {
                new(0, color), new(GlowMiddleStop, WithAlpha(color, (byte)(color.A * GlowMiddleOpacity))),
                new(1, WithAlpha(color, 0))
            }, radiusX: RelativeScalar.Middle, radiusY: RelativeScalar.Middle);
        return new ParticlePart(CreateOval(size, size), gradient);
    }

    /// <summary>A sparkle: a bright core with a long horizontal and vertical ray.</summary>
    private static Geometry CreateStar(double size)
    {
        var center = new Point(size * Half, size * Half);
        var thickness = Math.Max(1, size * StarArmThickness);
        var core = new Size(size * StarCoreRadius, size * StarCoreRadius);
        return ParticleShapeParts.Join(ParticleShapeParts.Bar(center, new Size(size, thickness), 0),
            ParticleShapeParts.Bar(center, new Size(thickness, size), 0), ParticleShapeParts.Ellipse(center, core));
    }

    /// <summary>Three bars crossing at 60° make six arms.</summary>
    private static Geometry CreateSnowflake(double size)
    {
        var arm = new Size(size, Math.Max(SnowflakeMinimumArm, size * SnowflakeArmThickness));
        return ParticleShapeParts.Join(Enumerable.Range(0, SnowflakeArms).Select(index =>
            ParticleShapeParts.Bar(new Point(size * Half, size * Half), arm, index * SnowflakeArmStep)).ToArray());
    }

    /// <summary>A bubble: a thin outline, a faint fill and a small highlight.</summary>
    private static ParticlePart[] CreateRing(double size, Color color)
    {
        var outline = new ImmutablePen(new ImmutableSolidColorBrush(color), Math.Max(1, size * RingStroke));
        var highlight = new Size(size * RingHighlightRadius, size * RingHighlightRadius);
        var highlightCenter = new Point(size * RingHighlightPlace, size * RingHighlightPlace);
        return
        [
            new ParticlePart(CreateOval(size, size),
                new ImmutableSolidColorBrush(WithAlpha(color, (byte)(color.A / RingFillAlphaDivisor))), outline),
            new ParticlePart(ParticleShapeParts.Ellipse(highlightCenter, highlight),
                new ImmutableSolidColorBrush(color))
        ];
    }

    /// <summary>A square turned 45° and narrowed into a gem.</summary>
    private static Geometry CreateDiamond(double size)
    {
        var side = size / Math.Sqrt(2);
        var gem = ParticleShapeParts.Bar(new Point(0, 0), new Size(side, side), DiamondTurn);
        gem.Transform = new MatrixTransform(gem.Transform!.Value * Matrix.CreateScale(DiamondAspect, 1) *
                                            Matrix.CreateTranslation(size * Half, size * Half));
        return gem;
    }

    private static EllipseGeometry CreateOval(double width, double height)
    {
        return new EllipseGeometry(new Rect(0, 0, width, height));
    }

    private static Color WithAlpha(Color color, byte alpha)
    {
        return Color.FromArgb(alpha, color.R, color.G, color.B);
    }
}
