// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Numerics;
using Microsoft.UI.Composition;

namespace FediaMorge.App.Helpers.Skins;

/// <summary>
///     Gives each particle an endless compositor animation for its motion. This file holds the drifting motions (rise,
///     fall, twinkle, streak); the other part holds the roaming ones. Every
///     particle starts at a random point of its loop, so the field looks full and natural from the first frame.
/// </summary>
internal sealed partial class ParticleAnimator(Compositor compositor, Random random, Vector2 area, SkinEffect effect)
{
    private const float RisePixelsPerSecond = 26;
    private const float FallPixelsPerSecond = 34;
    private const float StreakPixelsPerSecond = 900;
    private const float SwayPixels = 28;
    private const float StreakFlightShare = 0.18f; // a shooting star flies during 18 % of its loop, then waits
    private const float MinimumTwinkleOpacity = 0.12f;
    private const double MinimumTwinkleSeconds = 1.8;
    private const double TwinkleSecondsRange = 4.5;
    private const double MinimumSpinSeconds = 6;
    private const double SpinSecondsRange = 9;
    private const float FullTurnDegrees = 360;

    private static readonly Vector2
        StreakDirection = Vector2.Normalize(new Vector2(-1f, 0.55f)); // down and to the left

    private readonly CompositionEasingFunction _linear = compositor.CreateLinearEasingFunction();

    /// <summary>Starts the animation of one particle.</summary>
    public void Animate(Visual particle, float particleSize)
    {
        switch (effect.Motion)
        {
            case ParticleMotion.Twinkle: Twinkle(particle); break;
            case ParticleMotion.Streak: Streak(particle, particleSize); break;
            case ParticleMotion.Fall: Drift(particle, particleSize, true); break;
            case ParticleMotion.Wander: Wander(particle); break;
            case ParticleMotion.Rain: Rain(particle, particleSize); break;
            case ParticleMotion.Float: Float(particle); break;
            case ParticleMotion.Wind: Wind(particle, particleSize); break;
            case ParticleMotion.Ember: Ember(particle, particleSize); break;
            default: Drift(particle, particleSize, false); break;
        }

        if (effect.Shape == ParticleShape.Bat) Flap(particle);
    }

    /// <summary>Rise from below the window to above it (or fall from above), swaying gently.</summary>
    private void Drift(Visual particle, float particleSize, bool falling)
    {
        var horizontal = NextFloat() * area.X;
        var top = -particleSize * 2;
        var bottom = area.Y + particleSize;
        var (startY, endY) = falling ? (top, bottom) : (bottom, top);
        var pixelsPerSecond = (falling ? FallPixelsPerSecond : RisePixelsPerSecond) * (float)effect.Speed *
                              (0.6f + NextFloat() * 0.8f);
        var sway = SwayPixels * (NextFloat() - 0.5f) * 2;

        var path = compositor.CreateVector3KeyFrameAnimation();
        path.InsertKeyFrame(0, new Vector3(horizontal, startY, 0), _linear);
        path.InsertKeyFrame(0.33f, new Vector3(horizontal + sway, startY + (endY - startY) / 3, 0), _linear);
        path.InsertKeyFrame(0.66f, new Vector3(horizontal - sway, startY + (endY - startY) * 2 / 3, 0), _linear);
        path.InsertKeyFrame(1, new Vector3(horizontal, endY, 0), _linear);
        path.Duration = TimeSpan.FromSeconds(Math.Abs(endY - startY) / pixelsPerSecond);
        Start(particle, "Offset", path);
        if (falling) Spin(particle);
    }

    /// <summary>Petals and leaves turn while they fall.</summary>
    private void Spin(Visual particle)
    {
        var direction = random.Next(2) == 0 ? -1 : 1;
        var spin = compositor.CreateScalarKeyFrameAnimation();
        spin.InsertKeyFrame(0, particle.RotationAngleInDegrees, _linear);
        spin.InsertKeyFrame(1, particle.RotationAngleInDegrees + direction * FullTurnDegrees, _linear);
        spin.Duration =
            TimeSpan.FromSeconds((MinimumSpinSeconds + random.NextDouble() * SpinSecondsRange) / effect.Speed);
        Start(particle, "RotationAngleInDegrees", spin);
    }

    /// <summary>Stay in place and slowly fade in and out, like a star.</summary>
    private void Twinkle(Visual particle)
    {
        particle.Offset = new Vector3(NextFloat() * area.X, NextFloat() * area.Y, 0);
        var brightness = compositor.CreateScalarKeyFrameAnimation();
        brightness.InsertKeyFrame(0, MinimumTwinkleOpacity);
        brightness.InsertKeyFrame(0.5f, 1);
        brightness.InsertKeyFrame(1, MinimumTwinkleOpacity);
        brightness.Duration =
            TimeSpan.FromSeconds((MinimumTwinkleSeconds + random.NextDouble() * TwinkleSecondsRange) / effect.Speed);
        Start(particle, "Opacity", brightness);
    }

    /// <summary>A shooting star: a quick diagonal flight, then a pause before the next one.</summary>
    private void Streak(Visual particle, float length)
    {
        var start = new Vector2(area.X * (0.3f + NextFloat()), area.Y * (NextFloat() * 0.6f - 0.2f));
        var end = start + StreakDirection * Math.Max(area.X, area.Y) * 0.8f;
        particle.RotationAngleInDegrees =
            MathF.Atan2(StreakDirection.Y, StreakDirection.X) * FullTurnDegrees / (2 * MathF.PI);
        particle.CenterPoint = new Vector3(length, 0, 0); // turn around the head, so the tail trails behind

        var flight = compositor.CreateVector3KeyFrameAnimation();
        flight.InsertKeyFrame(0, new Vector3(start - new Vector2(length, 0), 0), _linear);
        flight.InsertKeyFrame(StreakFlightShare, new Vector3(end - new Vector2(length, 0), 0), _linear);
        flight.InsertKeyFrame(1, new Vector3(end - new Vector2(length, 0), 0), _linear);
        var flightSeconds = Vector2.Distance(start, end) / (StreakPixelsPerSecond * (float)effect.Speed);
        flight.Duration = TimeSpan.FromSeconds(flightSeconds / StreakFlightShare * (1 + NextFloat()));

        var visibility = compositor.CreateScalarKeyFrameAnimation();
        visibility.InsertKeyFrame(0, 0);
        visibility.InsertKeyFrame(0.02f, 1);
        visibility.InsertKeyFrame(StreakFlightShare * 0.85f, 1);
        visibility.InsertKeyFrame(StreakFlightShare, 0);
        visibility.InsertKeyFrame(1, 0);
        visibility.Duration = flight.Duration;

        var progress = NextFloat();
        Start(particle, "Offset", flight, progress);
        Start(particle, "Opacity", visibility, progress);
    }

    private void Start(Visual particle, string property, KeyFrameAnimation animation, float? progress = null)
    {
        animation.IterationBehavior = AnimationIterationBehavior.Forever;
        particle.StartAnimation(property, animation);
        if (particle.TryGetAnimationController(property) is { } controller)
            controller.Progress = progress ?? NextFloat();
    }

    private float NextFloat()
    {
        return (float)random.NextDouble();
    }
}
