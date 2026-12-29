// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Numerics;
using Windows.UI;
using Microsoft.UI.Composition;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Hosting;

namespace FediaMorge.App.Helpers.Skins;

/// <summary>
///     Animated particles (stars, pixels, petals, snow, bats, fireflies, rain…) drawn with the Windows compositor.
///     The animations run on the compositor thread, so they stay smooth and cost the UI thread nothing.
/// </summary>
public sealed class ParticleField : IDisposable
{
    private readonly IReadOnlyList<Color> _colors;
    private readonly SkinEffect _effect;
    private readonly FrameworkElement _host;
    private readonly Random _random = new();
    private ContainerVisual? _container;

    /// <summary>Draws <paramref name="effect" /> inside <paramref name="host" />, which must have a size.</summary>
    public ParticleField(FrameworkElement host, SkinEffect effect)
    {
        _host = host;
        _effect = effect;
        _colors = effect.Colors.Select(SkinColorMath.Parse).OfType<Color>().ToList();
        host.SizeChanged += OnHostSizeChanged;
        Build();
    }

    /// <inheritdoc />
    public void Dispose()
    {
        _host.SizeChanged -= OnHostSizeChanged;
        ElementCompositionPreview.SetElementChildVisual(_host, null);
        _container?.Dispose();
        _container = null;
    }

    private void OnHostSizeChanged(object sender, SizeChangedEventArgs args)
    {
        Build();
    }

    /// <summary>(Re)creates the particles for the current size; particle paths depend on the area they cross.</summary>
    private void Build()
    {
        var size = new Vector2((float)_host.ActualWidth, (float)_host.ActualHeight);
        if (size.X < 1 || size.Y < 1 || _colors.Count == 0) return;

        _container?.Dispose();
        var compositor = ElementCompositionPreview.GetElementVisual(_host).Compositor;
        _container = compositor.CreateContainerVisual();
        _container.Opacity = (float)_effect.Opacity;
        var animator = new ParticleAnimator(compositor, _random, size, _effect);
        for (var index = 0; index < _effect.Count; index++)
        {
            var particleSize = (float)(_effect.MinSize + _random.NextDouble() * (_effect.MaxSize - _effect.MinSize));
            var particle = ParticleShapes.Create(compositor, _effect.Shape, particleSize,
                _colors[_random.Next(_colors.Count)], _random);
            _container.Children.InsertAtTop(particle);
            animator.Animate(particle, particleSize);
        }

        ElementCompositionPreview.SetElementChildVisual(_host, _container);
    }
}
