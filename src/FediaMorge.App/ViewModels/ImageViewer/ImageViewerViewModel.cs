// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Graphics.Imaging;
using FediaMorge.App.Enums;
using Microsoft.UI.Xaml.Media.Imaging;

namespace FediaMorge.App.ViewModels.ImageViewer;

/// <summary>The image viewer: decoded bitmap, file details and zoom commands.</summary>
public sealed class ImageViewerViewModel : ObservableObject
{
    private readonly IImageConversionService _images;
    private SoftwareBitmapSource? _bitmap;
    private string _details = string.Empty;
    private int _pixelHeight;
    private int _pixelWidth;
    private string _zoomText = "100 %";

    /// <summary>Creates the view model.</summary>
    public ImageViewerViewModel(IImageConversionService images)
    {
        _images = images;
        ZoomInCommand = new RelayCommand(() => RequestZoom(ZoomAction.In));
        ZoomOutCommand = new RelayCommand(() => RequestZoom(ZoomAction.Out));
        FitCommand = new RelayCommand(() => RequestZoom(ZoomAction.Fit));
        ActualSizeCommand = new RelayCommand(() => RequestZoom(ZoomAction.ActualSize));
    }

    public RelayCommand ZoomInCommand { get; }

    public RelayCommand ZoomOutCommand { get; }

    public RelayCommand FitCommand { get; }

    public RelayCommand ActualSizeCommand { get; }

    public SoftwareBitmapSource? Bitmap
    {
        get => _bitmap;
        private set => SetProperty(ref _bitmap, value);
    }

    public int PixelWidth
    {
        get => _pixelWidth;
        private set => SetProperty(ref _pixelWidth, value);
    }

    public int PixelHeight
    {
        get => _pixelHeight;
        private set => SetProperty(ref _pixelHeight, value);
    }

    /// <summary>"4032 × 3024 · 3.1 MB".</summary>
    public string Details
    {
        get => _details;
        private set => SetProperty(ref _details, value);
    }

    /// <summary>Current zoom, updated by the view.</summary>
    public string ZoomText
    {
        get => _zoomText;
        set => SetProperty(ref _zoomText, value);
    }

    /// <summary>The view performs the zoom (it owns the scroll viewer).</summary>
    public event EventHandler<ZoomAction>? ZoomRequested;

    /// <summary>Decodes <paramref name="path" /> (any supported format) and shows it.</summary>
    public async Task LoadAsync(string path)
    {
        var image = await _images.DecodeAsync(path);

        // SoftwareBitmapSource requires premultiplied BGRA.
        using var straight = SoftwareBitmap.CreateCopyFromBuffer(image.Pixels.AsBuffer(), BitmapPixelFormat.Bgra8,
            image.Width, image.Height, BitmapAlphaMode.Straight);
        var premultiplied = SoftwareBitmap.Convert(straight, BitmapPixelFormat.Bgra8, BitmapAlphaMode.Premultiplied);
        var source = new SoftwareBitmapSource();
        await source.SetBitmapAsync(premultiplied);

        Bitmap?.Dispose();
        Bitmap = source;
        PixelWidth = image.Width;
        PixelHeight = image.Height;
        Details = $"{image.Width} × {image.Height} · {DisplayFormatter.FileSize(new FileInfo(path).Length)}";
        RequestZoom(ZoomAction.Fit);
    }

    /// <summary>Releases the bitmap.</summary>
    public void Clear()
    {
        Bitmap?.Dispose();
        Bitmap = null;
    }

    private void RequestZoom(ZoomAction action)
    {
        ZoomRequested?.Invoke(this, action);
    }
}
