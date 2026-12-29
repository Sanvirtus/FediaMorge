// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using Avalonia.Media.Imaging;
using Avalonia.Threading;
using FediaMorge.Common.Helpers;
using FediaMorge.Desktop.Enums;
using FediaMorge.Desktop.Helpers;
using FediaMorge.Desktop.Models;
using FediaMorge.Desktop.Services;
using FediaMorge.Presentation.Helpers;

namespace FediaMorge.Desktop.ViewModels;

/// <summary>The picture viewer: the picture, moving ones too, and the way through the pictures of its folder.</summary>
public sealed class ImageViewModel : ObservableObject
{
    private readonly DesktopServices _services;
    private readonly DispatcherTimer _timer = new();
    private Bitmap? _bitmap;
    private string _details = string.Empty;
    private int _frameIndex;
    private IReadOnlyList<AnimationFrame> _frames = [];
    private int _request;
    private string _zoomText = string.Empty;

    /// <summary>Creates an empty viewer.</summary>
    public ImageViewModel(DesktopServices services)
    {
        _services = services;
        ZoomInCommand = new RelayCommand(() => ZoomRequested?.Invoke(this, ZoomAction.In));
        ZoomOutCommand = new RelayCommand(() => ZoomRequested?.Invoke(this, ZoomAction.Out));
        FitCommand = new RelayCommand(() => ZoomRequested?.Invoke(this, ZoomAction.Fit));
        ActualSizeCommand = new RelayCommand(() => ZoomRequested?.Invoke(this, ZoomAction.ActualSize));
        NextCommand = new RelayCommand(() => ShowNeighbour(1));
        PreviousCommand = new RelayCommand(() => ShowNeighbour(-1));
        _timer.Tick += (_, _) => ShowNextFrame();
    }

    public RelayCommand ZoomInCommand { get; }

    public RelayCommand ZoomOutCommand { get; }

    public RelayCommand FitCommand { get; }

    public RelayCommand ActualSizeCommand { get; }

    public RelayCommand NextCommand { get; }

    public RelayCommand PreviousCommand { get; }

    /// <summary>The open file, or null.</summary>
    public string? FilePath { get; private set; }

    public string FileName => Path.GetFileName(FilePath) ?? string.Empty;

    public Bitmap? Bitmap
    {
        get => _bitmap;
        private set
        {
            var previous = _bitmap;
            if (SetProperty(ref _bitmap, value)) previous?.Dispose();
        }
    }

    /// <summary>"4032 × 3024 · 3.1 MB".</summary>
    public string Details
    {
        get => _details;
        private set => SetProperty(ref _details, value);
    }

    /// <summary>"75 %", set by the view.</summary>
    public string ZoomText
    {
        get => _zoomText;
        set => SetProperty(ref _zoomText, value);
    }

    /// <summary>Raised by the zoom buttons; the view does the zooming.</summary>
    public event EventHandler<ZoomAction>? ZoomRequested;

    /// <summary>Opens a picture.</summary>
    public async Task OpenAsync(string path)
    {
        var request = ++_request;
        var image = await _services.Images.DecodeAsync(path);
        if (request != _request) return; // another picture was opened meanwhile
        _timer.Stop();
        _frames = [];
        FilePath = path;
        Bitmap = BitmapFactory.Create(image);
        Details = $"{image.Width} × {image.Height} · {DisplayFormatter.FileSize(new FileInfo(path).Length)}";
        OnPropertyChanged(nameof(FileName));
        ZoomRequested?.Invoke(this, ZoomAction.Fit);
        await StartAnimationAsync(path, request);
    }

    /// <summary>Releases the picture.</summary>
    public void Close()
    {
        _request++;
        _timer.Stop();
        _frames = [];
        FilePath = null;
        Bitmap = null;
        OnPropertyChanged(nameof(FileName));
    }

    private async Task StartAnimationAsync(string path, int request)
    {
        if (Path.GetExtension(path).ToLowerInvariant() is not (".gif" or ".webp")) return;
        var frames = await Task.Run(() => SkiaImageCodec.DecodeAnimation(File.ReadAllBytes(path)));
        if (request != _request || frames.Count == 0) return;
        _frames = frames;
        _frameIndex = 0;
        _timer.Interval = frames[0].Duration;
        _timer.Start();
    }

    private void ShowNextFrame()
    {
        _frameIndex = (_frameIndex + 1) % _frames.Count;
        Bitmap = BitmapFactory.Create(_frames[_frameIndex].Image);
        _timer.Interval = _frames[_frameIndex].Duration;
    }

    private void ShowNeighbour(int offset)
    {
        if (FilePath is null || Path.GetDirectoryName(FilePath) is not { } folder) return;
        var pictures = Directory.EnumerateFiles(folder).Where(file => MediaFormats.DetectKind(file) == MediaKind.Image)
            .Order(StringComparer.CurrentCultureIgnoreCase).ToList();
        if (pictures.Count < 2) return;
        var index = pictures.IndexOf(FilePath) + offset;
        _services.ReportFailure(OpenAsync(pictures[(index + pictures.Count) % pictures.Count]));
    }
}
