// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using Windows.Foundation;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Animation;

namespace FediaMorge.App.Helpers.ImageViewer;

/// <summary>
///     Smooth zoom and pan for an element inside a viewport, using a <see cref="CompositeTransform" />:
///     screen = content · scale + offset. Zooming keeps the point under the cursor fixed and is animated.
/// </summary>
public sealed class ZoomPanController
{
    private const double MinimumScale = 0.02;
    private const double MaximumScale = 32;
    private const double ZoomStep = 1.25;
    private static readonly Duration AnimationDuration = new(TimeSpan.FromMilliseconds(160));
    private readonly CompositeTransform _transform;

    private readonly FrameworkElement _viewport;
    private Storyboard? _animation;
    private Size _contentSize;
    private double _offsetX;
    private double _offsetY;

    /// <summary>Attaches to <paramref name="content" /> inside <paramref name="viewport" />.</summary>
    public ZoomPanController(FrameworkElement viewport, FrameworkElement content)
    {
        _viewport = viewport;
        _transform = new CompositeTransform();
        content.RenderTransform = _transform;
    }

    /// <summary>Current target scale (1 = one image pixel per device-independent pixel).</summary>
    public double Scale { get; private set; } = 1;

    /// <summary>
    ///     True while the image should keep fitting the window (after "fit", until the user zooms or pans),
    ///     so resizing the window re-fits it.
    /// </summary>
    public bool IsFitMode { get; private set; } = true;

    /// <summary>Raised with the new scale whenever the zoom changes.</summary>
    public event EventHandler<double>? ScaleChanged;

    /// <summary>Sets the size of the content in device-independent pixels.</summary>
    public void SetContentSize(double width, double height)
    {
        _contentSize = new Size(width, height);
    }

    /// <summary>Scales the content to fit the viewport (never enlarging small images) and centers it.</summary>
    public void Fit(bool animate = true)
    {
        IsFitMode = true;
        if (_contentSize.Width <= 0 || _viewport.ActualWidth <= 0 || _viewport.ActualHeight <= 0) return;
        var fitScale = Math.Min(1,
            Math.Min(_viewport.ActualWidth / _contentSize.Width, _viewport.ActualHeight / _contentSize.Height));
        SetScaleCentered(fitScale, animate);
    }

    /// <summary>Shows one image pixel per physical screen pixel.</summary>
    public void ActualSize()
    {
        IsFitMode = false;
        SetScaleCentered(1 / (_viewport.XamlRoot?.RasterizationScale ?? 1), true);
    }

    /// <summary>Zooms in or out one step around the viewport center.</summary>
    public void ZoomStepAroundCenter(bool zoomIn)
    {
        ZoomAt(new Point(_viewport.ActualWidth / 2, _viewport.ActualHeight / 2), zoomIn ? ZoomStep : 1 / ZoomStep,
            true);
    }

    /// <summary>
    ///     Multiplies the scale by <paramref name="factor" /> keeping <paramref name="anchor" /> (viewport coordinates)
    ///     fixed.
    /// </summary>
    public void ZoomAt(Point anchor, double factor, bool animate)
    {
        IsFitMode = false;
        var newScale = Math.Clamp(Scale * factor, MinimumScale, MaximumScale);
        var appliedFactor = newScale / Scale;

        // The content point under the anchor must stay under the anchor: anchor = point · scale + offset.
        _offsetX = anchor.X - (anchor.X - _offsetX) * appliedFactor;
        _offsetY = anchor.Y - (anchor.Y - _offsetY) * appliedFactor;
        Scale = newScale;
        Apply(animate);
    }

    /// <summary>Moves the content by a screen-space delta (drag).</summary>
    public void PanBy(double deltaX, double deltaY)
    {
        if (deltaX == 0 && deltaY == 0) return;
        IsFitMode = false;
        _offsetX += deltaX;
        _offsetY += deltaY;
        Apply(false);
    }

    private void SetScaleCentered(double scale, bool animate)
    {
        Scale = Math.Clamp(scale, MinimumScale, MaximumScale);
        _offsetX = (_viewport.ActualWidth - _contentSize.Width * Scale) / 2;
        _offsetY = (_viewport.ActualHeight - _contentSize.Height * Scale) / 2;
        Apply(animate);
    }

    private void Apply(bool animate)
    {
        _animation?.Stop();
        if (animate) Animate();
        else SetImmediately();
        ScaleChanged?.Invoke(this, Scale);
    }

    private void SetImmediately()
    {
        _transform.ScaleX = _transform.ScaleY = Scale;
        _transform.TranslateX = _offsetX;
        _transform.TranslateY = _offsetY;
    }

    /// <summary>Animates all four transform values together so the zoom anchor stays visually stable.</summary>
    private void Animate()
    {
        // Start from the values currently on screen (an earlier animation may have been interrupted).
        var current = (_transform.ScaleX, _transform.TranslateX, _transform.TranslateY);
        SetImmediately();
        _animation = new Storyboard();
        AddAnimation(nameof(CompositeTransform.ScaleX), current.ScaleX, Scale);
        AddAnimation(nameof(CompositeTransform.ScaleY), current.ScaleX, Scale);
        AddAnimation(nameof(CompositeTransform.TranslateX), current.TranslateX, _offsetX);
        AddAnimation(nameof(CompositeTransform.TranslateY), current.TranslateY, _offsetY);
        _animation.Begin();
    }

    private void AddAnimation(string property, double from, double to)
    {
        var animation = new DoubleAnimation
        {
            From = from, To = to, Duration = AnimationDuration,
            EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
        };
        Storyboard.SetTarget(animation, _transform);
        Storyboard.SetTargetProperty(animation, property);
        _animation!.Children.Add(animation);
    }
}
