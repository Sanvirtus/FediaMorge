// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using Avalonia;

namespace FediaMorge.Desktop.Helpers.Particles;

/// <summary>The roaming motions: wander, rain, float, wind and ember, and the wing beat of the bats.</summary>
internal sealed partial class ParticleFactory
{
    private const int WanderStops = 5;
    private const double WanderPixelsPerSecond = 34;
    private const double MinimumGlowOpacity = 0.15;
    private const double FloatDimmestOpacity = 0.45;
    private const double MinimumPulseSeconds = 1.6;
    private const double PulseSecondsRange = 3.0;
    private const double RainPixelsPerSecond = 760;
    private const double RainSlant = 0.18; // horizontal pixels per vertical pixel
    private const int FloatStops = 3;
    private const double FloatPixelsPerSecond = 9;
    private const double FloatSmallestScale = 0.8;
    private const double FloatLargestScale = 1.2;
    private const double MinimumBreathSeconds = 7;
    private const double BreathSecondsRange = 8;
    private const double WindPixelsPerSecond = 130;
    private const double WindLiftPixels = 60;
    private const double WindSinkShare = 0.25; // leaves sink a quarter of the height while they cross
    private const double EmberPixelsPerSecond = 55;
    private const double EmberJitterPixels = 36;
    private const int EmberStops = 5;
    private const double EmberShortestClimb = 0.35; // embers die out after 35 to 85 % of the height
    private const double EmberClimbRange = 0.5;
    private const double FlapClosedWidth = 0.55;
    private const double FlapClosedHeight = 0.7;
    private const double MinimumFlapSeconds = 0.28;
    private const double FlapSecondsRange = 0.18;

    /// <summary>Roam between random points of the window, glowing brighter and dimmer.</summary>
    private Particle Wander(IReadOnlyList<ParticlePart> parts, double size)
    {
        return new Particle(parts, Middle(size))
        {
            Position = Loop(WanderStops, WanderPixelsPerSecond, size), Angle = StartAngle(),
            Opacity = effect.Shape == ParticleShape.Bat
                ? null
                : Pulse(MinimumGlowOpacity, MinimumPulseSeconds, PulseSecondsRange)
        };
    }

    /// <summary>Fall fast and straight, slanted a little, with a streak pointing where it goes.</summary>
    private Particle Rain(IReadOnlyList<ParticlePart> parts, double size)
    {
        var fall = area.Height + size * 2;
        var way = new Vector(-fall * RainSlant, fall);
        var start = new Vector(random.NextDouble() * (area.Width - way.X), -size);
        var isLine = effect.Shape == ParticleShape.Line;
        if (isLine) start -= new Vector(size, 0);
        var seconds = way.Length / (RainPixelsPerSecond * effect.Speed * Vary(0.75, 0.5));
        return new Particle(parts, isLine ? new Point(size, 0) : Middle(size))
        {
            Position = new AnimationTrack(seconds, random.NextDouble()).Add(0, start).Add(1, start + way),
            Angle = isLine ? AngleOf(way) : StartAngle()
        };
    }

    /// <summary>Drift very slowly between a few points while growing, shrinking and breathing.</summary>
    private Particle Float(IReadOnlyList<ParticlePart> parts, double size)
    {
        var breathSeconds = Vary(MinimumBreathSeconds, BreathSecondsRange) / effect.Speed;
        return new Particle(parts, Middle(size))
        {
            Position = Loop(FloatStops, FloatPixelsPerSecond, size), Angle = StartAngle(),
            Scale = new AnimationTrack(breathSeconds, random.NextDouble()).Add(0, FloatSmallestScale)
                .Add(Half, FloatLargestScale, true).Add(1, FloatSmallestScale, true),
            Opacity = Pulse(FloatDimmestOpacity, MinimumBreathSeconds, BreathSecondsRange)
        };
    }

    /// <summary>Blow from the left edge to the right, rising and sinking with the gusts and tumbling.</summary>
    private Particle Wind(IReadOnlyList<ParticlePart> parts, double size)
    {
        const double firstThird = 0.33;
        const double secondThird = 0.66;
        var start = new Vector(-size * 2, random.NextDouble() * area.Height * (1 - WindSinkShare));
        var way = new Vector(area.Width + size * 3, area.Height * WindSinkShare);
        var seconds = way.X / (WindPixelsPerSecond * effect.Speed * Vary(0.6, 0.8));
        var path = new AnimationTrack(seconds, random.NextDouble()).Add(0, start)
            .Add(firstThird, start + way * firstThird - Lift(), true)
            .Add(secondThird, start + way * secondThird + Lift(), true)
            .Add(1, start + way);
        return new Particle(parts, Middle(size))
        {
            Position = path, Angle = StartAngle(), Rotation = effect.Shape == ParticleShape.Line ? null : Spin()
        };

        Vector Lift()
        {
            return new Vector(0, random.NextDouble() * WindLiftPixels);
        }
    }

    /// <summary>Rise from the bottom with a nervous sideways flicker and burn out on the way up.</summary>
    private Particle Ember(IReadOnlyList<ParticlePart> parts, double size)
    {
        var start = new Vector(random.NextDouble() * area.Width, area.Height + size);
        var climb = area.Height * Vary(EmberShortestClimb, EmberClimbRange);
        var seconds = climb / (EmberPixelsPerSecond * effect.Speed * Vary(0.7, 0.6));
        var startShare = random.NextDouble();
        var path = new AnimationTrack(seconds, startShare).Add(0, start);
        for (var stop = 1; stop <= EmberStops; stop++)
        {
            var share = stop / (double)EmberStops;
            path.Add(share, start + new Vector(Swing(EmberJitterPixels), -climb * share));
        }

        return new Particle(parts, Middle(size))
        {
            Position = path, Angle = StartAngle(),
            Opacity = new AnimationTrack(seconds, startShare).Add(0, 0).Add(0.1, 1).Add(0.3, 0.55).Add(0.45, 0.95)
                .Add(0.7, 0.5).Add(1, 0)
        };
    }

    /// <summary>A closed path through random points of the window, slowing down at each.</summary>
    private AnimationTrack Loop(int stops, double pixelsPerSecond, double size)
    {
        var points = Enumerable.Range(0, stops).Select(_ => new Vector(random.NextDouble() * area.Width - size * Half,
            random.NextDouble() * area.Height - size * Half)).ToList();
        points.Add(points[0]);
        var length = points.Zip(points.Skip(1), (from, to) => (to - from).Length).Sum();
        var path = new AnimationTrack(length / (pixelsPerSecond * effect.Speed), random.NextDouble());
        for (var index = 0; index <= stops; index++) path.Add(index / (double)stops, points[index], true);
        return path;
    }

    /// <summary>Fade between <paramref name="dimmest" /> and full opacity at a random pace.</summary>
    private AnimationTrack Pulse(double dimmest, double minimumSeconds, double secondsRange)
    {
        return new AnimationTrack(Vary(minimumSeconds, secondsRange) / effect.Speed, random.NextDouble())
            .Add(0, dimmest).Add(Half, 1, true).Add(1, dimmest, true);
    }

    /// <summary>The wing beat: the bat squeezes narrower and shorter and spreads again, a few times a second.</summary>
    private AnimationTrack Flap()
    {
        return new AnimationTrack(Vary(MinimumFlapSeconds, FlapSecondsRange), random.NextDouble()).Add(0, 1)
            .Add(Half, new Vector(FlapClosedWidth, FlapClosedHeight), true).Add(1, 1, true);
    }
}
