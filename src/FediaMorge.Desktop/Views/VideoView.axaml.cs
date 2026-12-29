// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using FediaMorge.Desktop.Helpers;
using FediaMorge.Desktop.ViewModels;

namespace FediaMorge.Desktop.Views;

/// <summary>The video with its controls, which hide in full screen while the pointer rests.</summary>
public sealed partial class VideoView : UserControl
{
    private const double SubtitleShareOfHeight = 0.04;
    private const double SmallestSubtitle = 16;
    private const double SubtitleGap = 12;
    private static readonly TimeSpan HideDelay = TimeSpan.FromSeconds(3);
    private readonly DispatcherTimer _hideTimer = new() { Interval = HideDelay };
    private Point _pointer;
    private VideoViewModel? _video;

    /// <summary>Creates the view.</summary>
    public VideoView()
    {
        InitializeComponent();
        _hideTimer.Tick += (_, _) => HideControls();
        Controls.SizeChanged += (_, _) => PlaceSubtitles();
        Screen.SizeChanged += (_, _) => PlaceSubtitles();
    }

    private bool IsFullScreen => TopLevel.GetTopLevel(this) is Window { WindowState: WindowState.FullScreen };

    /// <summary>Raised when the user wants to enter or leave full screen.</summary>
    public event EventHandler? FullScreenToggled;

    /// <inheritdoc />
    protected override void OnDataContextChanged(EventArgs args)
    {
        base.OnDataContextChanged(args);
        if (_video is not null) _video.PictureChanged -= OnPictureChanged;
        _video = DataContext as VideoViewModel;
        if (_video is null) return;
        _video.PictureChanged += OnPictureChanged;
        _video.Translation.PickSavePathAsync = name => FileDialogs.SaveAsync(this, name, "SubRip", ".srt");
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs args)
    {
        _hideTimer.Stop();
        if (_video is not null) _video.PictureChanged -= OnPictureChanged;
        _video = null;
        base.OnDetachedFromVisualTree(args);
    }

    /// <inheritdoc />
    protected override void OnPointerMoved(PointerEventArgs args)
    {
        base.OnPointerMoved(args);
        var position = args.GetPosition(this);
        if (position == _pointer) return; // a changing layout reports a pointer that did not move
        _pointer = position;
        ShowControls();
    }

    private void OnPictureChanged(object? sender, EventArgs args)
    {
        Picture.InvalidateVisual();
    }

    private void OnScreenTapped(object? sender, TappedEventArgs args)
    {
        ShowControls();
    }

    private void OnScreenDoubleTapped(object? sender, TappedEventArgs args)
    {
        FullScreenToggled?.Invoke(this, EventArgs.Empty);
    }

    private void OnFullScreenClick(object? sender, RoutedEventArgs args)
    {
        FullScreenToggled?.Invoke(this, EventArgs.Empty);
    }

    private void ShowControls()
    {
        Controls.IsVisible = true;
        Cursor = Cursor.Default;
        _hideTimer.Stop();
        _hideTimer.Start();
        PlaceSubtitles();
    }

    private void HideControls()
    {
        if (!IsFullScreen || _video is not { IsPlaying: true } || Controls.IsPointerOver) return;
        _hideTimer.Stop();
        Controls.IsVisible = false;
        Cursor = new Cursor(StandardCursorType.None);
        PlaceSubtitles();
    }

    private void PlaceSubtitles()
    {
        var covered = Controls.IsVisible ? Controls.Bounds.Height : 0;
        SubtitlePlate.Margin = new Thickness(SubtitleGap, 0, SubtitleGap, covered + SubtitleGap);
        SubtitleText.FontSize = Math.Max(SmallestSubtitle, Screen.Bounds.Height * SubtitleShareOfHeight);
    }
}
