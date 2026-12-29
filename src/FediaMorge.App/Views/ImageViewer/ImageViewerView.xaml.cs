// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.ComponentModel;
using Windows.Foundation;
using FediaMorge.App.Enums;
using FediaMorge.App.Helpers.ImageViewer;
using FediaMorge.App.ViewModels.ImageViewer;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;

namespace FediaMorge.App.Views.ImageViewer;

/// <summary>Displays an image with smooth zooming and panning.</summary>
public sealed partial class ImageViewerView : UserControl
{
    // One mouse-wheel notch (120 units) zooms by about 20 %: 1.0015^120 ≈ 1.2.
    private const double WheelZoomBase = 1.0015;

    private readonly ZoomPanController _zoom;

    /// <summary>Creates the view.</summary>
    public ImageViewerView(ImageViewerViewModel viewModel)
    {
        ViewModel = viewModel;
        InitializeComponent();
        _zoom = new ZoomPanController(Viewport, Picture);
        _zoom.ScaleChanged += (_, scale) =>
            ViewModel.ZoomText = DisplayFormatter.Percent(scale * (XamlRoot?.RasterizationScale ?? 1));
        viewModel.ZoomRequested += OnZoomRequested;
        viewModel.PropertyChanged += OnViewModelPropertyChanged;
        Unloaded += (_, _) =>
        {
            viewModel.ZoomRequested -= OnZoomRequested;
            viewModel.PropertyChanged -= OnViewModelPropertyChanged;
        };
    }

    public ImageViewerViewModel ViewModel { get; }

    private void OnViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(ImageViewerViewModel.PixelWidth) or nameof(ImageViewerViewModel.PixelHeight))
            _zoom.SetContentSize(ViewModel.PixelWidth, ViewModel.PixelHeight);
    }

    private void OnZoomRequested(object? sender, ZoomAction action)
    {
        _zoom.SetContentSize(ViewModel.PixelWidth, ViewModel.PixelHeight);
        switch (action)
        {
            case ZoomAction.In: _zoom.ZoomStepAroundCenter(true); break;
            case ZoomAction.Out: _zoom.ZoomStepAroundCenter(false); break;
            case ZoomAction.ActualSize: _zoom.ActualSize(); break;
            default: _zoom.Fit(); break;
        }
    }

    /// <summary>
    ///     Clips the image to the viewport and, in fit mode, re-fits it. This also covers the first layout pass, when a
    ///     newly opened image arrives before the viewer has its final size.
    /// </summary>
    private void OnViewportSizeChanged(object sender, SizeChangedEventArgs e)
    {
        Viewport.Clip = new RectangleGeometry { Rect = new Rect(0, 0, e.NewSize.Width, e.NewSize.Height) };
        if (_zoom.IsFitMode) _zoom.Fit(false);
    }

    private void OnPointerWheelChanged(object sender, PointerRoutedEventArgs e)
    {
        var point = e.GetCurrentPoint(Viewport);
        _zoom.ZoomAt(point.Position, Math.Pow(WheelZoomBase, point.Properties.MouseWheelDelta), true);
        e.Handled = true;
    }

    private void OnManipulationDelta(object sender, ManipulationDeltaRoutedEventArgs e)
    {
        _zoom.PanBy(e.Delta.Translation.X, e.Delta.Translation.Y);
        if (Math.Abs(e.Delta.Scale - 1) > double.Epsilon) _zoom.ZoomAt(e.Position, e.Delta.Scale, false);
        e.Handled = true;
    }

    private void OnDoubleTapped(object sender, DoubleTappedRoutedEventArgs e)
    {
        _zoom.Fit();
    }
}
