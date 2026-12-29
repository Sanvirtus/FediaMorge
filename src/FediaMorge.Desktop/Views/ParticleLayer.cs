// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Diagnostics;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Threading;
using FediaMorge.Desktop.Helpers.Particles;

namespace FediaMorge.Desktop.Views;

/// <summary>The moving particles of a skin: stars, snow, petals, rain and so on. It rests in a minimized window.</summary>
public sealed class ParticleLayer : Control
{
    private static readonly TimeSpan FrameInterval = TimeSpan.FromMilliseconds(33); // smooth enough for a background
    private readonly Stopwatch _clock = Stopwatch.StartNew();
    private readonly DispatcherTimer _timer;
    private List<(double Opacity, IReadOnlyList<Particle> Particles)> _effects = [];
    private IReadOnlyList<SkinEffect> _skinEffects = [];

    /// <summary>Creates an empty layer.</summary>
    public ParticleLayer()
    {
        IsHitTestVisible = false;
        ClipToBounds = true;
        _timer = new DispatcherTimer(FrameInterval, DispatcherPriority.Background, (_, _) => ShowNextFrame());
        _timer.Stop();
    }

    /// <summary>Shows the particles of <paramref name="skin" />.</summary>
    public void Show(SkinDefinition skin)
    {
        _skinEffects = skin.Effects;
        Build();
    }

    /// <inheritdoc />
    public override void Render(DrawingContext context)
    {
        var time = _clock.Elapsed.TotalSeconds;
        foreach (var (opacity, particles) in _effects)
        {
            using (context.PushOpacity(opacity))
            {
                foreach (var particle in particles)
                    particle.Draw(context, time);
            }
        }
    }

    /// <inheritdoc />
    protected override void OnSizeChanged(SizeChangedEventArgs args)
    {
        base.OnSizeChanged(args);
        Build();
    }

    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs args)
    {
        base.OnAttachedToVisualTree(args);
        _timer.IsEnabled = _effects.Count > 0;
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs args)
    {
        _timer.Stop();
        base.OnDetachedFromVisualTree(args);
    }

    /// <summary>The paths of the particles depend on the size of the window.</summary>
    private void Build()
    {
        var hasSize = Bounds is { Width: >= 1, Height: >= 1 };
        _effects = hasSize
            ? _skinEffects.Select(effect =>
                (effect.Opacity, new ParticleFactory(Random.Shared, Bounds.Size, effect).CreateAll())).ToList()
            : [];
        _timer.IsEnabled = _effects.Count > 0 && TopLevel.GetTopLevel(this) is not null;
        InvalidateVisual();
    }

    private void ShowNextFrame()
    {
        if (IsEffectivelyVisible && TopLevel.GetTopLevel(this) is not Window { WindowState: WindowState.Minimized })
            InvalidateVisual();
    }
}
