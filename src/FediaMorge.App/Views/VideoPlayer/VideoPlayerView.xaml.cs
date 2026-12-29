// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using Windows.Foundation;
using FediaMorge.App.Helpers.Chrome;
using FediaMorge.App.Services;
using FediaMorge.App.ViewModels.VideoPlayer;
using FediaMorge.Common.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;

namespace FediaMorge.App.Views.VideoPlayer;

/// <summary>Video playback surface plus transport, track and translation controls.</summary>
public sealed partial class VideoPlayerView : UserControl
{
    private const string SubtitleExtension = ".srt";

    private const string WindowedState = "Windowed"; // visual state names declared in VideoPlayerView.xaml
    private const string FullScreenState = "FullScreen";
    private const double HiddenOpacity = 0;
    private const double ShownOpacity = 1;

    private readonly Window _owner;
    private bool _isFullScreen;

    /// <summary>Creates the view.</summary>
    public VideoPlayerView(VideoPlayerViewModel viewModel, Window owner, AppServices services)
    {
        ViewModel = viewModel;
        _owner = owner;
        InitializeComponent();

        PlayerElement.SetMediaPlayer(viewModel.Player);
        viewModel.Translation.PickSavePathAsync = suggestedPath => services.FilePicker.PickSaveFileAsync(
            WindowHelper.GetHandle(owner), suggestedPath, SubtitleExtension,
            LocalizationService.Instance.Get("FileType_Subtitles"));
        Unloaded += (_, _) => PlayerElement.SetMediaPlayer(null);

        // handledEventsToo: the media element consumes pointer input itself.
        VideoSurface.AddHandler(PointerPressedEvent, new PointerEventHandler(OnVideoPointerPressed), true);
    }

    public VideoPlayerViewModel ViewModel { get; }

    /// <summary>x:Bind helper: visible only when there is text to show.</summary>
    public Visibility VisibleWhenText(string? text)
    {
        return string.IsNullOrEmpty(text) ? Visibility.Collapsed : Visibility.Visible;
    }

    /// <summary>
    ///     Switches between the windowed layout (controls under the video) and full screen, where only the picture is
    ///     visible and the controls appear while the mouse is near the bottom edge.
    /// </summary>
    public void SetFullScreen(bool isFullScreen)
    {
        _isFullScreen = isFullScreen;
        VisualStateManager.GoToState(this, isFullScreen ? FullScreenState : WindowedState, false);
        var tooltipKey = isFullScreen ? "Player_ExitFullScreen" : "Player_FullScreen";
        ToolTipService.SetToolTip(FullScreenButton, LocalizationService.Instance.Get(tooltipKey));
        RevealControls(!isFullScreen);
    }

    private void RevealControls(bool isRevealed)
    {
        ControlsHost.Opacity = isRevealed ? ShownOpacity : HiddenOpacity;
        ControlsHost.IsHitTestVisible = isRevealed;
    }

    /// <summary>
    ///     Full screen: shows the controls while the mouse (at <paramref name="position" />, relative to this view) is over
    ///     the bottom strip they occupy, and keeps them while one of their drop-down lists is open.
    /// </summary>
    public void UpdateFullScreenHover(Point position)
    {
        if (!_isFullScreen) return;
        var isOverControls = position.X >= 0 && position.X <= PlayerRoot.ActualWidth
                                             && position.Y >= PlayerRoot.ActualHeight - ControlsHost.ActualHeight &&
                                             position.Y <= PlayerRoot.ActualHeight;
        var isListOpen = VisualTreeHelper.GetOpenPopupsForXamlRoot(XamlRoot).Count > 0;
        RevealControls(isOverControls || (isListOpen && ControlsHost.IsHitTestVisible));
    }

    /// <summary>Pressing the mouse wheel toggles full screen, as in most desktop players.</summary>
    private void OnVideoPointerPressed(object sender, PointerRoutedEventArgs e)
    {
        if (!e.GetCurrentPoint(VideoSurface).Properties.IsMiddleButtonPressed) return;
        e.Handled = true;
        WindowHelper.ToggleFullScreen(_owner);
    }

    /// <summary>Enter toggles full screen, unless a text box, list or keyboard-focused button should get it.</summary>
    private void OnFullScreenAccelerator(KeyboardAccelerator sender, KeyboardAcceleratorInvokedEventArgs args)
    {
        var focused = FocusManager.GetFocusedElement(XamlRoot);
        var focusedControlWantsEnter =
            focused is TextBox or ComboBox || focused is ButtonBase { FocusState: FocusState.Keyboard };
        if (focusedControlWantsEnter || ActualWidth <= 0 || !IsLoaded) return;
        args.Handled = true;
        WindowHelper.ToggleFullScreen(_owner);
    }

    private void OnFullScreenClick(object sender, RoutedEventArgs e)
    {
        WindowHelper.ToggleFullScreen(_owner);
    }

    private void OnVideoDoubleTapped(object sender, DoubleTappedRoutedEventArgs e)
    {
        WindowHelper.ToggleFullScreen(_owner);
    }

    private void OnPlayPauseAccelerator(KeyboardAccelerator sender, KeyboardAcceleratorInvokedEventArgs args)
    {
        Invoke(ViewModel.PlayPauseCommand, args);
    }

    private void OnSkipBackAccelerator(KeyboardAccelerator sender, KeyboardAcceleratorInvokedEventArgs args)
    {
        Invoke(ViewModel.SkipBackCommand, args);
    }

    private void OnSkipForwardAccelerator(KeyboardAccelerator sender, KeyboardAcceleratorInvokedEventArgs args)
    {
        Invoke(ViewModel.SkipForwardCommand, args);
    }

    /// <summary>Keyboard shortcuts only apply while the player is on screen (a collapsed host gives it zero size).</summary>
    private void Invoke(RelayCommand command, KeyboardAcceleratorInvokedEventArgs args)
    {
        if (ActualWidth <= 0 || !IsLoaded) return;
        args.Handled = true;
        command.Execute(null);
    }
}
