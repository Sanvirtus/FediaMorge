// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using Avalonia;
using Avalonia.Media;

namespace FediaMorge.Desktop.Helpers.Particles;

/// <summary>A particle: what it looks like and how it moves.</summary>
/// <param name="parts">Its shapes, around a corner at 0, 0.</param>
/// <param name="pivot">The point it turns and grows around.</param>
internal sealed class Particle(IReadOnlyList<ParticlePart> parts, Point pivot)
{
    private const double DegreesPerHalfTurn = 180;

    /// <summary>The place of its corner.</summary>
    public required AnimationTrack Position { get; init; }

    /// <summary>The angle in degrees; null for one that does not turn.</summary>
    public AnimationTrack? Rotation { get; set; }

    /// <summary>The size, 1 for normal; null for one that keeps it.</summary>
    public AnimationTrack? Scale { get; set; }

    /// <summary>0 to 1; null for one that does not fade.</summary>
    public AnimationTrack? Opacity { get; set; }

    /// <summary>The angle in degrees at the start.</summary>
    public double Angle { get; init; }

    /// <summary>Draws the particle as it is after <paramref name="time" /> seconds.</summary>
    public void Draw(DrawingContext context, double time)
    {
        var opacity = Opacity?.At(time).X ?? 1;
        if (opacity <= 0) return;
        var scale = Scale?.At(time) ?? new Vector(1, 1);
        var angle = Angle + (Rotation?.At(time).X ?? 0);
        var transform = Matrix.CreateTranslation(-pivot.X, -pivot.Y) * Matrix.CreateScale(scale) *
                        Matrix.CreateRotation(angle * Math.PI / DegreesPerHalfTurn) *
                        Matrix.CreateTranslation(new Vector(pivot.X, pivot.Y) + Position.At(time));
        using (context.PushTransform(transform))
        using (context.PushOpacity(opacity))
        {
            foreach (var part in parts)
                context.DrawGeometry(part.Fill, part.Outline, part.Geometry);
        }
    }
}
