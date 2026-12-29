// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using Avalonia.Controls;
using FediaMorge.Desktop.Enums;
using FediaMorge.Desktop.ViewModels;
using FediaMorge.Presentation.Helpers;

namespace FediaMorge.Desktop.Views;

/// <summary>Shows a picture with its zoom buttons.</summary>
public sealed partial class ImageView : UserControl
{
    private ImageViewModel? _image;

    /// <summary>Creates the view.</summary>
    public ImageView()
    {
        InitializeComponent();
        Picture.ScaleChanged += (_, scale) =>
        {
            if (_image is not null) _image.ZoomText = DisplayFormatter.Percent(scale);
        };
    }

    /// <inheritdoc />
    protected override void OnDataContextChanged(EventArgs args)
    {
        base.OnDataContextChanged(args);
        if (_image is not null) _image.ZoomRequested -= OnZoomRequested;
        _image = DataContext as ImageViewModel;
        if (_image is not null) _image.ZoomRequested += OnZoomRequested;
    }

    private void OnZoomRequested(object? sender, ZoomAction action)
    {
        Picture.Zoom(action);
    }
}
