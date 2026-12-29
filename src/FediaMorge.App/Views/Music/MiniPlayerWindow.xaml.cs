// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using Windows.Graphics;
using FediaMorge.App.Helpers.Chrome;
using FediaMorge.App.Helpers.Skins;
using FediaMorge.App.Services;
using FediaMorge.App.ViewModels.Music;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Input;

namespace FediaMorge.App.Views.Music;

/// <summary>
///     A compact, always-on-top player: cover, title, transport buttons and volume. It shares the main player's
///     view model, so playback simply continues when switching between the two.
/// </summary>
public sealed partial class MiniPlayerWindow : Window
{
    private const int InitialWidth = 400;
    private const int InitialHeight = 164;
    private const int ScreenEdgeMargin = 24;

    private MiniPlayerView _body = null!;

    /// <summary>Creates the window; it opens in the bottom-right corner the first time, then where the user left it.</summary>
    public MiniPlayerWindow(MusicPlayerViewModel viewModel, AppServices services)
    {
        ViewModel = viewModel;
        InitializeComponent();

        var isFirstOpen = !services.Settings.Current.WindowPlacements.ContainsKey(nameof(MiniPlayerWindow));
        WindowHelper.ConfigureChrome(this, TitleBarArea, InitialWidth, InitialHeight, nameof(MiniPlayerWindow),
            services.Settings);
        BuildBody(services);
        var skin = SkinWindowDecorator.Attach(this, services.Skins, services.Settings);
        skin.Applied += (_, _) => _body.ApplySkin(services.Skins.Current);
        _body.ApplySkin(services.Skins.Current);
        if (AppWindow.Presenter is OverlappedPresenter presenter)
        {
            presenter.IsAlwaysOnTop = true;
            presenter.IsMaximizable = false;
            presenter.IsMinimizable = false;
            presenter.IsResizable = false;
        }

        if (isFirstOpen) MoveToBottomRightCorner();
    }

    public MusicPlayerViewModel ViewModel { get; }

    /// <summary>Raised when the user asks for the full player window.</summary>
    public event EventHandler? FullPlayerRequested;

    private void MoveToBottomRightCorner()
    {
        var workArea = DisplayArea.GetFromWindowId(AppWindow.Id, DisplayAreaFallback.Primary).WorkArea;
        var size = AppWindow.Size;
        AppWindow.Move(new PointInt32(
            workArea.X + workArea.Width - size.Width - ScreenEdgeMargin,
            workArea.Y + workArea.Height - size.Height - ScreenEdgeMargin));
    }

    /// <summary>Creates the content (cover, title, transport); the skin decides the cover shape.</summary>
    private void BuildBody(AppServices services)
    {
        _body = new MiniPlayerView(ViewModel);
        _body.FullPlayerRequested += (_, _) => FullPlayerRequested?.Invoke(this, EventArgs.Empty);
        BodyHost.Content = _body;
    }

    private void OnPlayPauseAccelerator(KeyboardAccelerator sender, KeyboardAcceleratorInvokedEventArgs args)
    {
        Invoke(ViewModel.PlayPauseCommand, args);
    }

    private void OnNextAccelerator(KeyboardAccelerator sender, KeyboardAcceleratorInvokedEventArgs args)
    {
        Invoke(ViewModel.NextCommand, args);
    }

    private void OnPreviousAccelerator(KeyboardAccelerator sender, KeyboardAcceleratorInvokedEventArgs args)
    {
        Invoke(ViewModel.PreviousCommand, args);
    }

    private static void Invoke(RelayCommand command, KeyboardAcceleratorInvokedEventArgs args)
    {
        args.Handled = true;
        command.Execute(null);
    }
}
