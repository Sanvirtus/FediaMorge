// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using Avalonia;
using Avalonia.Media;

namespace FediaMorge.Desktop.Helpers.Particles;

/// <summary>
///     Creates the particles of an effect with their motion; this file holds the drifting motions, the other part the
///     roaming ones. Every particle starts somewhere inside its loop, so the field is full from the first moment.
/// </summary>
internal sealed partial class ParticleFactory(Random random, Size area, SkinEffect effect)
{
    private const double RisePixelsPerSecond = 26;
    private const double FallPixelsPerSecond = 34;
    private const double StreakPixelsPerSecond = 900;
    private const double SwayPixels = 28;
    private const double StreakFlightShare = 0.18; // a shooting star flies during 18 % of its loop, then waits
    private const double MinimumTwinkleOpacity = 0.12;
    private const double MinimumTwinkleSeconds = 1.8;
    private const double TwinkleSecondsRange = 4.5;
    private const double MinimumSpinSeconds = 6;
    private const double SpinSecondsRange = 9;
    private const double FullTurn = 360;
    private const double HeartTilt = 30;
    private const double Half = 0.5;
    private static readonly Vector StreakDirection = new Vector(-1, 0.55).Normalize(); // down and to the left

    private readonly List<Color> _colors = effect.Colors.Select(ColorMath.Parse).OfType<Color>().ToList();

    /// <summary>All particles of the effect.</summary>
    public IReadOnlyList<Particle> CreateAll()
    {
        return _colors.Count == 0 ? [] : Enumerable.Range(0, effect.Count).Select(_ => Create()).ToList();
    }

    private Particle Create()
    {
        var size = effect.MinSize + random.NextDouble() * (effect.MaxSize - effect.MinSize);
        var parts = ParticleShapes.Create(effect.Shape, size, _colors[random.Next(_colors.Count)]);
        var particle = effect.Motion switch
        {
            ParticleMotion.Twinkle => Twinkle(parts, size),
            ParticleMotion.Streak => Streak(parts, size),
            ParticleMotion.Fall => Drift(parts, size, true),
            ParticleMotion.Wander => Wander(parts, size),
            ParticleMotion.Rain => Rain(parts, size),
            ParticleMotion.Float => Float(parts, size),
            ParticleMotion.Wind => Wind(parts, size),
            ParticleMotion.Ember => Ember(parts, size),
            _ => Drift(parts, size, false)
        };
        if (effect.Shape == ParticleShape.Bat) particle.Scale = Flap();
        return particle;
    }

    /// <summary>Rise from below the window to above it (or fall from above), swaying gently.</summary>
    private Particle Drift(IReadOnlyList<ParticlePart> parts, double size, bool isFalling)
    {
        const double firstThird = 0.33;
        const double secondThird = 0.66;
        var horizontal = random.NextDouble() * area.Width;
        var (top, bottom) = (-size * 2, area.Height + size);
        var (start, end) = isFalling ? (top, bottom) : (bottom, top);
        var pixelsPerSecond = (isFalling ? FallPixelsPerSecond : RisePixelsPerSecond) * effect.Speed * Vary(0.6, 0.8);
        var sway = Swing(SwayPixels);
        var path = new AnimationTrack(Math.Abs(end - start) / pixelsPerSecond, random.NextDouble())
            .Add(0, new Vector(horizontal, start))
            .Add(firstThird, new Vector(horizontal + sway, start + (end - start) * firstThird))
            .Add(secondThird, new Vector(horizontal - sway, start + (end - start) * secondThird))
            .Add(1, new Vector(horizontal, end));
        return new Particle(parts, Middle(size))
            { Position = path, Angle = StartAngle(), Rotation = isFalling ? Spin() : null };
    }

    /// <summary>Petals and leaves turn while they fall.</summary>
    private AnimationTrack Spin()
    {
        var direction = random.Next(2) == 0 ? -1 : 1;
        return new AnimationTrack(Vary(MinimumSpinSeconds, SpinSecondsRange) / effect.Speed, random.NextDouble())
            .Add(0, 0).Add(1, direction * FullTurn);
    }

    /// <summary>Stay in place and slowly fade in and out, like a star.</summary>
    private Particle Twinkle(IReadOnlyList<ParticlePart> parts, double size)
    {
        var place = new Vector(random.NextDouble() * area.Width, random.NextDouble() * area.Height);
        return new Particle(parts, Middle(size))
        {
            Position = new AnimationTrack(1, 0).Add(0, place), Angle = StartAngle(),
            Opacity = Pulse(MinimumTwinkleOpacity, MinimumTwinkleSeconds, TwinkleSecondsRange)
        };
    }

    /// <summary>A shooting star: a quick diagonal flight, then a pause before the next one.</summary>
    private Particle Streak(IReadOnlyList<ParticlePart> parts, double length)
    {
        const double flightLength = 0.8; // of the longer side of the window
        const double appearShare = 0.02;
        const double fadeShare = 0.85; // of the flight
        var start = new Vector(area.Width * Vary(0.3, 1), area.Height * Vary(-0.2, 0.6));
        var flight = StreakDirection * Math.Max(area.Width, area.Height) * flightLength;
        var head = new Vector(length, 0); // it turns around the head, so the tail trails behind
        var seconds = flight.Length / (StreakPixelsPerSecond * effect.Speed) / StreakFlightShare * Vary(1, 1);
        var startShare = random.NextDouble();
        return new Particle(parts, new Point(length, 0))
        {
            Position = new AnimationTrack(seconds, startShare).Add(0, start - head)
                .Add(StreakFlightShare, start + flight - head).Add(1, start + flight - head),
            Opacity = new AnimationTrack(seconds, startShare).Add(0, 0).Add(appearShare, 1)
                .Add(StreakFlightShare * fadeShare, 1).Add(StreakFlightShare, 0).Add(1, 0),
            Angle = AngleOf(StreakDirection)
        };
    }

    /// <summary>Round shapes look the same from every side; hearts tilt a little, sparkles and flakes lie anyhow.</summary>
    private double StartAngle()
    {
        return effect.Shape switch
        {
            ParticleShape.Petal or ParticleShape.Star or ParticleShape.Snowflake => random.NextDouble() * FullTurn,
            ParticleShape.Heart => Swing(HeartTilt * Half),
            _ => 0
        };
    }

    private static double AngleOf(Vector direction)
    {
        return Math.Atan2(direction.Y, direction.X) * FullTurn / (2 * Math.PI);
    }

    private static Point Middle(double size)
    {
        return new Point(size * Half, size * Half);
    }

    /// <summary>A number from <paramref name="minimum" /> to that plus <paramref name="range" />.</summary>
    private double Vary(double minimum, double range)
    {
        return minimum + random.NextDouble() * range;
    }

    /// <summary>A number from minus <paramref name="largest" /> to plus.</summary>
    private double Swing(double largest)
    {
        return Vary(-largest, largest * 2);
    }
}
