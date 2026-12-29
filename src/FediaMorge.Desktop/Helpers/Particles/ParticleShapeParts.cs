// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using Avalonia;
using Avalonia.Media;

namespace FediaMorge.Desktop.Helpers.Particles;

/// <summary>
///     Ellipses and bars for <see cref="ParticleShapes" />, and the two particles put together from many of them: the
///     heart and the bat. Sizes are fractions of the particle size.
/// </summary>
internal static class ParticleShapeParts
{
    private const double DegreesPerHalfTurn = 180;
    private const double Half = 0.5;
    private const double HeartLobeRadius = 0.2;
    private const double HeartLobeX = 0.16; // each lobe's distance from the middle
    private const double HeartLobeY = 0.38;
    private const double HeartPointY = 0.58; // the turned square's center; its lower corner is the heart's tip
    private const double HeartPointHalfDiagonal = 0.32;
    private const double SquareTurnDegrees = 45;

    private const double BatBodyRadiusX = 0.08;
    private const double BatBodyRadiusY = 0.15;
    private const double BatHeadY = 0.34;
    private const double BatHeadRadius = 0.07;
    private const double BatWingX = 0.23; // each wing's distance from the middle
    private const double BatWingY = 0.44;
    private const double BatWingRadiusX = 0.24;
    private const double BatWingRadiusY = 0.085;
    private const double BatWingTilt = 18;
    private const double BatLowerWingX = 0.2;
    private const double BatLowerWingY = 0.53;
    private const double BatLowerWingRadiusX = 0.17;
    private const double BatLowerWingRadiusY = 0.07;
    private const double BatLowerWingTilt = -14;
    private const double BatEarOffsetX = 0.035;
    private const double BatEarY = 0.27;
    private const double BatEarRadius = 0.03;

    /// <summary>An ellipse around <paramref name="center" />, turned by <paramref name="degrees" />.</summary>
    public static Geometry Ellipse(Point center, Size radius, double degrees = 0)
    {
        return new EllipseGeometry(new Rect(-radius.Width, -radius.Height, radius.Width * 2, radius.Height * 2))
            { Transform = Place(center, degrees) };
    }

    /// <summary>A bar around <paramref name="center" />, turned by <paramref name="degrees" />.</summary>
    public static Geometry Bar(Point center, Size size, double degrees)
    {
        return new RectangleGeometry(new Rect(-size.Width * Half, -size.Height * Half, size.Width, size.Height))
            { Transform = Place(center, degrees) };
    }

    /// <summary>One shape out of several that overlap.</summary>
    public static Geometry Join(params Geometry[] parts)
    {
        return new GeometryGroup { FillRule = FillRule.NonZero, Children = [.. parts] };
    }

    /// <summary>Two round lobes on top of a square turned on its corner.</summary>
    public static Geometry Heart(double size)
    {
        var lobe = new Size(size * HeartLobeRadius, size * HeartLobeRadius);
        var side = size * HeartPointHalfDiagonal * Math.Sqrt(2);
        return Join(Bar(new Point(size * Half, size * HeartPointY), new Size(side, side), SquareTurnDegrees),
            Ellipse(new Point(size * (Half - HeartLobeX), size * HeartLobeY), lobe),
            Ellipse(new Point(size * (Half + HeartLobeX), size * HeartLobeY), lobe));
    }

    /// <summary>A bat seen from the front: body, head, ears and two scalloped wings.</summary>
    public static Geometry Bat(double size)
    {
        List<Geometry> parts =
        [
            At(0, Half, BatBodyRadiusX, BatBodyRadiusY),
            At(0, BatHeadY, BatHeadRadius, BatHeadRadius)
        ];
        foreach (var side in new[] { -1, 1 })
        {
            parts.Add(At(side * BatWingX, BatWingY, BatWingRadiusX, BatWingRadiusY, -side * BatWingTilt));
            parts.Add(At(side * BatLowerWingX, BatLowerWingY, BatLowerWingRadiusX, BatLowerWingRadiusY,
                -side * BatLowerWingTilt));
            parts.Add(At(side * BatEarOffsetX, BatEarY, BatEarRadius, BatEarRadius));
        }

        return Join([.. parts]);

        Geometry At(double fromMiddle, double top, double radiusX, double radiusY, double degrees = 0)
        {
            return Ellipse(new Point(size * (Half + fromMiddle), size * top), new Size(size * radiusX, size * radiusY),
                degrees);
        }
    }

    private static MatrixTransform Place(Point center, double degrees)
    {
        return new MatrixTransform(Matrix.CreateRotation(degrees * Math.PI / DegreesPerHalfTurn) *
                                   Matrix.CreateTranslation(center.X, center.Y));
    }
}
