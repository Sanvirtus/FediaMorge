// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using FediaMorge.Desktop.Enums;

namespace FediaMorge.Desktop.Views;

/// <summary>
///     A picture that the mouse wheel, a touch pad pinch or the buttons zoom, and dragging moves. It fits the window
///     until it is zoomed.
/// </summary>
public sealed class ZoomablePicture : Control
{
    private const double ZoomStep = 1.2;
    private const double SmallestScale = 0.02;
    private const double LargestScale = 40;
    private const double SharpPixelsScale = 2; // from here on single pixels show as squares instead of a blur
    private const double Half = 0.5;

    /// <summary>The picture.</summary>
    public static readonly StyledProperty<Bitmap?> SourceProperty =
        AvaloniaProperty.Register<ZoomablePicture, Bitmap?>(nameof(Source));

    private Vector _center; // of the picture, relative to the middle of the control
    private Point? _dragPoint;
    private bool _fits = true;
    private double _scale = 1;

    static ZoomablePicture()
    {
        AffectsRender<ZoomablePicture>(SourceProperty);
        ClipToBoundsProperty.OverrideDefaultValue<ZoomablePicture>(true);
    }

    /// <summary>Creates an empty picture.</summary>
    public ZoomablePicture()
    {
        PointerTouchPadGestureMagnify += (_, args) => ZoomAt(args.GetPosition(this), 1 + args.Delta.X);
    }

    /// <summary>The picture.</summary>
    public Bitmap? Source
    {
        get => GetValue(SourceProperty);
        set => SetValue(SourceProperty, value);
    }

    /// <summary>The scale at which one pixel of the picture covers one of the screen.</summary>
    private double PixelScale => 1 / (TopLevel.GetTopLevel(this)?.RenderScaling ?? 1);

    /// <summary>Raised with the new scale; 1 shows every pixel in its own size.</summary>
    public event EventHandler<double>? ScaleChanged;

    /// <summary>Zooms the way a button asks for.</summary>
    public void Zoom(ZoomAction action)
    {
        var middle = new Point(Bounds.Width * Half, Bounds.Height * Half);
        switch (action)
        {
            case ZoomAction.In: ZoomAt(middle, ZoomStep); break;
            case ZoomAction.Out: ZoomAt(middle, 1 / ZoomStep); break;
            case ZoomAction.ActualSize: ZoomAt(middle, PixelScale / _scale); break;
            default:
                _fits = true;
                Fit();
                break;
        }
    }

    /// <inheritdoc />
    public override void Render(DrawingContext context)
    {
        context.FillRectangle(Brushes.Transparent, new Rect(Bounds.Size)); // the whole area can be dragged
        if (Source is not { } source) return;
        var size = source.Size * _scale;
        var middle = new Point(Bounds.Width * Half, Bounds.Height * Half) + _center;
        var mode = _scale >= SharpPixelsScale ? BitmapInterpolationMode.None : BitmapInterpolationMode.HighQuality;
        using (context.PushRenderOptions(new RenderOptions { BitmapInterpolationMode = mode }))
        {
            context.DrawImage(source, new Rect(middle.X - size.Width * Half, middle.Y - size.Height * Half,
                size.Width, size.Height));
        }
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (_fits && (change.Property == BoundsProperty || change.Property == SourceProperty)) Fit();
    }

    /// <inheritdoc />
    protected override void OnPointerWheelChanged(PointerWheelEventArgs args)
    {
        base.OnPointerWheelChanged(args);
        ZoomAt(args.GetPosition(this), Math.Pow(ZoomStep, args.Delta.Y));
        args.Handled = true;
    }

    /// <inheritdoc />
    protected override void OnPointerPressed(PointerPressedEventArgs args)
    {
        base.OnPointerPressed(args);
        _dragPoint = args.GetPosition(this);
    }

    /// <inheritdoc />
    protected override void OnPointerMoved(PointerEventArgs args)
    {
        base.OnPointerMoved(args);
        if (_dragPoint is not { } previous) return;
        var point = args.GetPosition(this);
        Move(_center + (point - previous));
        _dragPoint = point;
    }

    /// <inheritdoc />
    protected override void OnPointerReleased(PointerReleasedEventArgs args)
    {
        base.OnPointerReleased(args);
        _dragPoint = null;
    }

    /// <summary>A small picture is not enlarged.</summary>
    private void Fit()
    {
        if (Source is not { } source || Bounds.Width <= 0 || Bounds.Height <= 0) return;
        _center = default;
        SetScale(Math.Min(PixelScale,
            Math.Min(Bounds.Width / source.Size.Width, Bounds.Height / source.Size.Height)));
    }

    /// <summary>Zooms while the place under <paramref name="point" /> stays where it is.</summary>
    private void ZoomAt(Point point, double factor)
    {
        if (Source is null) return;
        _fits = false;
        var scale = Math.Clamp(_scale * factor, SmallestScale, LargestScale);
        var fromMiddle = new Vector(point.X - Bounds.Width * Half, point.Y - Bounds.Height * Half);
        var center = fromMiddle + (_center - fromMiddle) * (scale / _scale);
        SetScale(scale);
        Move(center);
    }

    /// <summary>Moves the picture, but never completely out of sight.</summary>
    private void Move(Vector center)
    {
        if (Source is not { } source) return;
        var limitX = source.Size.Width * _scale * Half;
        var limitY = source.Size.Height * _scale * Half;
        _center = new Vector(Math.Clamp(center.X, -limitX, limitX), Math.Clamp(center.Y, -limitY, limitY));
        InvalidateVisual();
    }

    private void SetScale(double scale)
    {
        _scale = scale;
        InvalidateVisual();
        ScaleChanged?.Invoke(this, scale / PixelScale);
    }
}
