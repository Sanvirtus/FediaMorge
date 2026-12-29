// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Numerics;
using Microsoft.UI.Composition;

namespace FediaMorge.App.Helpers.Skins;

/// <summary>The roaming motions: wander, rain, float, wind and ember, plus the bats' wing beat.</summary>
internal sealed partial class ParticleAnimator
{
    private const int WanderStops = 5;
    private const float WanderPixelsPerSecond = 34;
    private const float MinimumGlowOpacity = 0.15f;
    private const float FloatDimmestOpacity = 0.45f;
    private const double MinimumPulseSeconds = 1.6;
    private const double PulseSecondsRange = 3.0;
    private const float RainPixelsPerSecond = 760;
    private const float RainSlant = 0.18f; // horizontal pixels per vertical pixel
    private const int FloatStops = 3;
    private const float FloatPixelsPerSecond = 9;
    private const float FloatSmallestScale = 0.8f;
    private const float FloatLargestScale = 1.2f;
    private const double MinimumBreathSeconds = 7;
    private const double BreathSecondsRange = 8;
    private const float WindPixelsPerSecond = 130;
    private const float WindLiftPixels = 60;
    private const float WindSinkShare = 0.25f; // leaves sink a quarter of the height while they cross
    private const float EmberPixelsPerSecond = 55;
    private const float EmberJitterPixels = 36;
    private const int EmberStops = 5;
    private const float EmberShortestClimb = 0.35f; // embers die out after 35–85 % of the height
    private const float EmberClimbRange = 0.5f;
    private const float FlapClosedWidth = 0.55f;
    private const float FlapClosedHeight = 0.7f;
    private const double MinimumFlapSeconds = 0.28;
    private const double FlapSecondsRange = 0.18;

    private CompositionEasingFunction? _gentle;

    /// <summary>Ease in and out of every stop, like something alive choosing where to go next.</summary>
    private CompositionEasingFunction Gentle =>
        _gentle ??= compositor.CreateCubicBezierEasingFunction(new Vector2(0.45f, 0), new Vector2(0.55f, 1));

    /// <summary>Roam between random points of the window and back to the first, glowing brighter and dimmer.</summary>
    private void Wander(Visual particle)
    {
        Start(particle, "Offset", Loop(WanderStops, WanderPixelsPerSecond, particle));
        if (effect.Shape != ParticleShape.Bat)
            Pulse(particle, MinimumGlowOpacity, MinimumPulseSeconds, PulseSecondsRange);
    }

    /// <summary>Fall fast and straight, slanted a little, with a streak pointing where it goes.</summary>
    private void Rain(Visual particle, float particleSize)
    {
        var climb = area.Y + particleSize * 2;
        var start = new Vector2(NextFloat() * (area.X + climb * RainSlant), -particleSize);
        var end = start + new Vector2(-climb * RainSlant, climb);
        if (effect.Shape == ParticleShape.Line)
        {
            var direction = Vector2.Normalize(end - start);
            particle.RotationAngleInDegrees = MathF.Atan2(direction.Y, direction.X) * FullTurnDegrees / (2 * MathF.PI);
            particle.CenterPoint = new Vector3(particleSize, 0, 0); // turn around the head, so the tail trails behind
            start -= new Vector2(particleSize, 0);
            end -= new Vector2(particleSize, 0);
        }

        var path = compositor.CreateVector3KeyFrameAnimation();
        path.InsertKeyFrame(0, new Vector3(start, 0), _linear);
        path.InsertKeyFrame(1, new Vector3(end, 0), _linear);
        var pixelsPerSecond = RainPixelsPerSecond * (float)effect.Speed * (0.75f + NextFloat() * 0.5f);
        path.Duration = TimeSpan.FromSeconds(Vector2.Distance(start, end) / pixelsPerSecond);
        Start(particle, "Offset", path);
    }

    /// <summary>Drift very slowly between a few points while growing, shrinking and breathing.</summary>
    private void Float(Visual particle)
    {
        Start(particle, "Offset", Loop(FloatStops, FloatPixelsPerSecond, particle));
        particle.CenterPoint = new Vector3(Half(particle), 0);
        var breath = compositor.CreateVector3KeyFrameAnimation();
        breath.InsertKeyFrame(0, new Vector3(FloatSmallestScale, FloatSmallestScale, 1), Gentle);
        breath.InsertKeyFrame(0.5f, new Vector3(FloatLargestScale, FloatLargestScale, 1), Gentle);
        breath.InsertKeyFrame(1, new Vector3(FloatSmallestScale, FloatSmallestScale, 1), Gentle);
        breath.Duration =
            TimeSpan.FromSeconds((MinimumBreathSeconds + random.NextDouble() * BreathSecondsRange) / effect.Speed);
        Start(particle, "Scale", breath);
        Pulse(particle, FloatDimmestOpacity, MinimumBreathSeconds, BreathSecondsRange);
    }

    /// <summary>Blow from the left edge to the right, rising and sinking with the gusts and tumbling.</summary>
    private void Wind(Visual particle, float particleSize)
    {
        var height = NextFloat() * area.Y * (1 - WindSinkShare);
        var left = -particleSize * 2;
        var right = area.X + particleSize;
        var sink = area.Y * WindSinkShare;
        var path = compositor.CreateVector3KeyFrameAnimation();
        path.InsertKeyFrame(0, new Vector3(left, height, 0), _linear);
        path.InsertKeyFrame(0.33f,
            new Vector3(left + (right - left) / 3, height + sink / 3 - WindLiftPixels * NextFloat(), 0), Gentle);
        path.InsertKeyFrame(0.66f,
            new Vector3(left + (right - left) * 2 / 3, height + sink * 2 / 3 + WindLiftPixels * NextFloat(), 0),
            Gentle);
        path.InsertKeyFrame(1, new Vector3(right, height + sink, 0), _linear);
        var pixelsPerSecond = WindPixelsPerSecond * (float)effect.Speed * (0.6f + NextFloat() * 0.8f);
        path.Duration = TimeSpan.FromSeconds((right - left) / pixelsPerSecond);
        Start(particle, "Offset", path);
        if (effect.Shape != ParticleShape.Line) Spin(particle);
    }

    /// <summary>Rise from the bottom with a nervous sideways flicker and burn out on the way up.</summary>
    private void Ember(Visual particle, float particleSize)
    {
        var horizontal = NextFloat() * area.X;
        var bottom = area.Y + particleSize;
        var climb = area.Y * (EmberShortestClimb + NextFloat() * EmberClimbRange);
        var path = compositor.CreateVector3KeyFrameAnimation();
        for (var index = 0; index <= EmberStops; index++)
        {
            var share = index / (float)EmberStops;
            var jitter = index == 0 ? 0 : (NextFloat() - 0.5f) * 2 * EmberJitterPixels;
            path.InsertKeyFrame(share, new Vector3(horizontal + jitter, bottom - climb * share, 0), _linear);
        }

        path.Duration =
            TimeSpan.FromSeconds(climb / (EmberPixelsPerSecond * (float)effect.Speed * (0.7f + NextFloat() * 0.6f)));
        var burn = compositor.CreateScalarKeyFrameAnimation();
        burn.InsertKeyFrame(0, 0);
        burn.InsertKeyFrame(0.1f, 1);
        burn.InsertKeyFrame(0.3f, 0.55f);
        burn.InsertKeyFrame(0.45f, 0.95f);
        burn.InsertKeyFrame(0.7f, 0.5f);
        burn.InsertKeyFrame(1, 0);
        burn.Duration = path.Duration;
        var progress = NextFloat();
        Start(particle, "Offset", path, progress);
        Start(particle, "Opacity", burn, progress);
    }

    /// <summary>A closed path through <paramref name="stops" /> random points of the window, easing at each.</summary>
    private Vector3KeyFrameAnimation Loop(int stops, float pixelsPerSecond, Visual particle)
    {
        var points = Enumerable.Range(0, stops)
            .Select(_ => new Vector2(NextFloat() * area.X, NextFloat() * area.Y) - Half(particle)).ToList();
        var path = compositor.CreateVector3KeyFrameAnimation();
        var distance = 0f;
        for (var index = 0; index <= stops; index++)
        {
            var point = points[index % stops];
            if (index > 0) distance += Vector2.Distance(points[index - 1], point);
            path.InsertKeyFrame(index / (float)stops, new Vector3(point, 0), Gentle);
        }

        path.Duration = TimeSpan.FromSeconds(distance / (pixelsPerSecond * (float)effect.Speed));
        return path;
    }

    /// <summary>Fade between <paramref name="dimmest" /> and full opacity at a random pace.</summary>
    private void Pulse(Visual particle, float dimmest, double minimumSeconds, double secondsRange)
    {
        var glow = compositor.CreateScalarKeyFrameAnimation();
        glow.InsertKeyFrame(0, dimmest, Gentle);
        glow.InsertKeyFrame(0.5f, 1, Gentle);
        glow.InsertKeyFrame(1, dimmest, Gentle);
        glow.Duration = TimeSpan.FromSeconds((minimumSeconds + random.NextDouble() * secondsRange) / effect.Speed);
        Start(particle, "Opacity", glow);
    }

    /// <summary>The wing beat: the bat squeezes narrower and shorter and spreads again, a few times a second.</summary>
    private void Flap(Visual particle)
    {
        particle.CenterPoint = new Vector3(Half(particle), 0);
        var beat = compositor.CreateVector3KeyFrameAnimation();
        beat.InsertKeyFrame(0, Vector3.One);
        beat.InsertKeyFrame(0.5f, new Vector3(FlapClosedWidth, FlapClosedHeight, 1));
        beat.InsertKeyFrame(1, Vector3.One);
        beat.Duration = TimeSpan.FromSeconds(MinimumFlapSeconds + random.NextDouble() * FlapSecondsRange);
        Start(particle, "Scale", beat);
    }

    private static Vector2 Half(Visual particle)
    {
        return particle.Size / 2;
    }
}
