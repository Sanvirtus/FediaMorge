// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.App.Interfaces;

/// <summary>The FediaMorge icon in the Windows notification area (system tray), with player controls in its menu.</summary>
public interface ITrayIconService : IDisposable
{
    /// <summary>Whether the icon is currently shown.</summary>
    bool IsVisible { get; }

    /// <summary>Raised when the icon is clicked or "Open FediaMorge" is chosen.</summary>
    event EventHandler? OpenRequested;

    event EventHandler? PlayPauseRequested;

    event EventHandler? NextRequested;

    event EventHandler? PreviousRequested;

    /// <summary>Raised when "Mini player" is chosen.</summary>
    event EventHandler? MiniPlayerRequested;

    /// <summary>Raised when "Exit" is chosen.</summary>
    event EventHandler? ExitRequested;

    /// <summary>Shows the icon with <paramref name="tooltip" />.</summary>
    void Show(string tooltip);

    /// <summary>Changes the tooltip (for example to the track playing now).</summary>
    void UpdateTooltip(string tooltip);

    /// <summary>Removes the icon.</summary>
    void Hide();
}
