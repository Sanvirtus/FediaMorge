// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using Windows.ApplicationModel.DataTransfer;
using Windows.Foundation;
using FediaMorge.App.Helpers.Chrome;
using FediaMorge.App.ViewModels.Main;
using FediaMorge.App.Views.Archives;
using FediaMorge.App.Views.ImageViewer;
using FediaMorge.App.Views.Music;
using FediaMorge.App.Views.VideoPlayer;
using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;

namespace FediaMorge.App.Views.Main;

/// <summary>Everything inside the main window: title bar, toolbar, viewers, drop zone and error bar.</summary>
public sealed partial class MainShellView : UserControl
{
    private const double CaptionRevealWidth = 240; // how close (in DIPs) to the top-right corner the mouse must be
    private const double CaptionRevealHeight = 72;
    private const double HiddenOpacity = 0;
    private const double ShownOpacity = 1;

    private const int TopToolbarRow = 1;
    private const int BottomToolbarRow = 3;

    private static readonly Brush FullScreenBackground = new SolidColorBrush(Colors.Black);
    private readonly CursorHoverTracker _hoverTracker;
    private readonly MusicPlayerView _musicView;

    private readonly Window _owner;
    private readonly VideoPlayerView _videoView;
    private readonly Thickness _windowedContentMargin;
    private readonly GridLength _windowedTitleHeight;
    private bool _isFullScreen;
    private NavigationPlacement _navigation = NavigationPlacement.Top;

    /// <summary>Creates the shell for <paramref name="viewModel" />.</summary>
    public MainShellView(MainViewModel viewModel, Window owner)
    {
        ViewModel = viewModel;
        _owner = owner;
        InitializeComponent();
        ImageHost.Content = new ImageViewerView(viewModel.ImageViewer);
        _videoView = new VideoPlayerView(viewModel.VideoPlayer, owner, viewModel.Services);
        VideoHost.Content = _videoView;
        _musicView = new MusicPlayerView(viewModel.Music, owner, viewModel.Services);
        MusicHost.Content = _musicView;
        ArchiveHost.Content = new ArchiveViewerView(viewModel.ArchiveViewer, owner, viewModel.Services);

        CaptionOverlay.Owner = owner;
        _windowedTitleHeight = TitleRow.Height;
        _windowedContentMargin = ContentArea.Margin;
        _hoverTracker = new CursorHoverTracker(owner, ShellRoot);
        _hoverTracker.Moved += OnCursorMoved;
        Unloaded += (_, _) => _hoverTracker.Stop();
    }

    public MainViewModel ViewModel { get; }

    /// <summary>The element Windows uses as the window's drag region.</summary>
    public FrameworkElement TitleBarElement => AppTitleBar;

    /// <summary>
    ///     Arranges the shell for <paramref name="skin" />: where the navigation sits and how the music player is laid
    ///     out.
    /// </summary>
    public void ApplySkin(SkinDefinition skin)
    {
        _navigation = skin.Layout.Navigation;
        ApplyNavigation();
        _musicView.ApplySkin(skin);
    }

    /// <summary>Full screen shows nothing but the picture; title bar and toolbar return when the window does.</summary>
    public void SetFullScreen(bool isFullScreen)
    {
        _isFullScreen = isFullScreen;
        var windowedOnly = isFullScreen ? Visibility.Collapsed : Visibility.Visible;
        AppTitleBar.Visibility = windowedOnly;
        ApplyNavigation();
        TitleRow.Height = isFullScreen ? new GridLength(0) : _windowedTitleHeight;
        ContentArea.Margin = isFullScreen ? new Thickness(0) : _windowedContentMargin;
        if (isFullScreen)
        {
            ContentArea.CornerRadius = new CornerRadius(0);
            ContentArea.Background = FullScreenBackground;
        }
        else
        {
            ContentArea.ClearValue(Grid.CornerRadiusProperty);
            ContentArea.ClearValue(Panel.BackgroundProperty);
        }

        CaptionOverlay.Visibility = isFullScreen ? Visibility.Visible : Visibility.Collapsed;
        RevealCaptionButtons(false);
        _videoView.SetFullScreen(isFullScreen);
        if (isFullScreen) _hoverTracker.Start();
        else _hoverTracker.Stop();
    }

    /// <summary>Toolbar on top or at the bottom, or the vertical rail on the left; nothing in full screen.</summary>
    private void ApplyNavigation()
    {
        var showsToolbar = !_isFullScreen && _navigation != NavigationPlacement.Left;
        Toolbar.Visibility = showsToolbar ? Visibility.Visible : Visibility.Collapsed;
        Grid.SetRow(Toolbar, _navigation == NavigationPlacement.Bottom ? BottomToolbarRow : TopToolbarRow);
        NavigationRail.Visibility = !_isFullScreen && _navigation == NavigationPlacement.Left
            ? Visibility.Visible
            : Visibility.Collapsed;
    }

    private void RevealCaptionButtons(bool isRevealed)
    {
        CaptionOverlay.Opacity = isRevealed ? ShownOpacity : HiddenOpacity;
        CaptionOverlay.IsHitTestVisible = isRevealed;
    }

    /// <summary>
    ///     Full screen: the corner buttons follow the mouse into the top-right corner; the player handles the bottom
    ///     edge.
    /// </summary>
    private void OnCursorMoved(object? sender, Point position)
    {
        if (!_isFullScreen) return;
        RevealCaptionButtons(position.Y >= 0 && position.Y <= CaptionRevealHeight
                                             && position.X >= ShellRoot.ActualWidth - CaptionRevealWidth &&
                                             position.X <= ShellRoot.ActualWidth);
        _videoView.UpdateFullScreenHover(ShellRoot.TransformToVisual(_videoView).TransformPoint(position));
    }

    private void OnEscapeAccelerator(KeyboardAccelerator sender, KeyboardAcceleratorInvokedEventArgs args)
    {
        if (!_isFullScreen) return;
        args.Handled = true;
        WindowHelper.ExitFullScreen(_owner);
    }

    /// <summary>x:Bind helper.</summary>
    public bool HasText(string? text)
    {
        return !string.IsNullOrEmpty(text);
    }

    /// <summary>x:Bind helper: a closed error bar takes no space (its margin would otherwise remain).</summary>
    public Visibility VisibleWhenText(string? text)
    {
        return HasText(text) ? Visibility.Visible : Visibility.Collapsed;
    }

    private void OnDragOver(object sender, DragEventArgs e)
    {
        if (e.DataView.Contains(StandardDataFormats.StorageItems)) e.AcceptedOperation = DataPackageOperation.Copy;
    }

    private async void OnDrop(object sender, DragEventArgs e)
    {
        if (!e.DataView.Contains(StandardDataFormats.StorageItems)) return;
        var items = await e.DataView.GetStorageItemsAsync();
        await ViewModel.OpenFilesAsync(items.Select(item => item.Path).Where(path => !string.IsNullOrEmpty(path))
            .ToList());
    }

    private void OnOpenAccelerator(KeyboardAccelerator sender, KeyboardAcceleratorInvokedEventArgs args)
    {
        args.Handled = true;
        ViewModel.RequestOpenFile();
    }

    private void OnConvertAccelerator(KeyboardAccelerator sender, KeyboardAcceleratorInvokedEventArgs args)
    {
        args.Handled = true;
        ViewModel.RequestConvert();
    }

    private void OnFullScreenAccelerator(KeyboardAccelerator sender, KeyboardAcceleratorInvokedEventArgs args)
    {
        args.Handled = true;
        WindowHelper.ToggleFullScreen(_owner);
    }
}
