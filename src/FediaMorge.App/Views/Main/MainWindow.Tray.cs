// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.App.Helpers.Chrome;
using FediaMorge.App.Services;
using Microsoft.UI.Windowing;

namespace FediaMorge.App.Views.Main;

/// <summary>Minimize to the notification area: the window hides, music keeps playing, and the tray menu controls it.</summary>
public sealed partial class MainWindow
{
    private TrayIconService? _tray;

    /// <summary>"Fedia Morge — Artist – Title", or just "Fedia Morge" when nothing has played yet.</summary>
    private string TrayTooltip
    {
        get
        {
            var nowPlaying = _viewModel.Music.NowPlayingSummary;
            return string.IsNullOrWhiteSpace(nowPlaying) ? Title : $"{Title} — {nowPlaying}";
        }
    }

    private void InitializeTray()
    {
        var music = _viewModel.Music;
        _tray = new TrayIconService(WindowHelper.GetHandle(this), () => music.IsPlaying);
        _tray.OpenRequested += (_, _) => OpenFullPlayer();
        _tray.MiniPlayerRequested += (_, _) => ShowMiniPlayer();
        _tray.PlayPauseRequested += (_, _) => music.PlayPauseCommand.Execute(null);
        _tray.NextRequested += (_, _) => music.NextCommand.Execute(null);
        _tray.PreviousRequested += (_, _) => music.PreviousCommand.Execute(null);
        _tray.ExitRequested += (_, _) => Close();
        music.NowPlayingChanged += OnNowPlayingChanged;

        AppWindow.Changed += (_, _) => HideToTrayWhenMinimized();
        Closed += (_, _) =>
        {
            music.NowPlayingChanged -= OnNowPlayingChanged;
            music.FlushPendingPlaylistSave();
            _tray.Dispose();
        };
    }

    private void OnNowPlayingChanged(object? sender, EventArgs args)
    {
        _tray?.UpdateTooltip(TrayTooltip);
    }

    private void HideToTrayWhenMinimized()
    {
        var isMinimized = AppWindow.Presenter is OverlappedPresenter { State: OverlappedPresenterState.Minimized };
        if (!isMinimized || !_viewModel.Services.Settings.Current.Music.MinimizeToTray || _tray is null ||
            _tray.IsVisible) return;

        _tray.Show(TrayTooltip);
        AppWindow.Hide();
    }

    /// <summary>Shows the main window again (from the tray or after the mini player).</summary>
    private void ShowMainWindow()
    {
        AppWindow.Show();
        if (AppWindow.Presenter is OverlappedPresenter { State: OverlappedPresenterState.Minimized } presenter)
            presenter.Restore();
        Activate();
        _tray?.Hide();
    }
}
