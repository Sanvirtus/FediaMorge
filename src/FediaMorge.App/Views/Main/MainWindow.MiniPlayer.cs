// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.App.Views.Music;

namespace FediaMorge.App.Views.Main;

/// <summary>
///     Switching between the full window and the always-on-top mini player. Only one of them is visible at a time;
///     closing the mini player brings the full window back.
/// </summary>
public sealed partial class MainWindow
{
    private bool _isClosing;
    private MiniPlayerWindow? _miniPlayer;

    /// <summary>Brings FediaMorge to the front: the mini player when it is open, otherwise the main window.</summary>
    public void BringToFront()
    {
        if (_miniPlayer is not null) _miniPlayer.Activate();
        else ShowMainWindow();
    }

    private void InitializeMiniPlayer()
    {
        _viewModel.Music.MiniPlayerRequested += (_, _) => ShowMiniPlayer();
        Closed += (_, _) =>
        {
            _isClosing = true;
            _miniPlayer?.Close();
        };
    }

    private void ShowMiniPlayer()
    {
        if (_miniPlayer is null)
        {
            var miniPlayer = new MiniPlayerWindow(_viewModel.Music, _viewModel.Services);
            miniPlayer.FullPlayerRequested += (_, _) => miniPlayer.Close();
            miniPlayer.Closed += (_, _) =>
            {
                _miniPlayer = null;
                if (!_isClosing) ShowMainWindow();
            };
            _miniPlayer = miniPlayer;
        }

        _miniPlayer.Activate();
        _tray?.Hide();
        AppWindow.Hide();
    }

    /// <summary>The full player: closing the mini player shows the main window again.</summary>
    private void OpenFullPlayer()
    {
        if (_miniPlayer is not null) _miniPlayer.Close();
        else ShowMainWindow();
    }
}
