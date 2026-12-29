// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using Windows.Graphics;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;

namespace FediaMorge.App.Helpers.Chrome;

/// <summary>
///     Restores a window's last position, size and maximized state, and remembers them when it closes.
///     While maximized, minimized or full screen, the last normal bounds are kept so the window later returns to the
///     user's size.
/// </summary>
public sealed class WindowPlacementTracker
{
    private readonly string _key;
    private readonly ISettingsService _settings;
    private readonly Window _window;
    private RectInt32 _boundsBeforeLastChange;
    private RectInt32 _restoredBounds;

    private WindowPlacementTracker(Window window, string key, ISettingsService settings)
    {
        _window = window;
        _key = key;
        _settings = settings;
        _restoredBounds = CurrentBounds();
        _boundsBeforeLastChange = _restoredBounds;
        window.AppWindow.Changed += OnAppWindowChanged;
        window.Closed += (_, _) => Remember();
    }

    /// <summary>Applies the saved placement (when it is still on a connected monitor) and starts tracking.</summary>
    public static WindowPlacementTracker Attach(Window window, string key, ISettingsService settings)
    {
        if (settings.Current.WindowPlacements.TryGetValue(key, out var placement)) Restore(window, placement);
        return new WindowPlacementTracker(window, key, settings);
    }

    private static void Restore(Window window, WindowPlacement placement)
    {
        var bounds = new RectInt32(placement.X, placement.Y, placement.Width, placement.Height);
        var isOnScreen = placement.Width > 0 && placement.Height > 0 &&
                         DisplayArea.GetFromRect(bounds, DisplayAreaFallback.None) is not null;
        if (!isOnScreen) return; // the monitor it was on has been disconnected

        window.AppWindow.MoveAndResize(bounds);
        if (placement.IsMaximized && window.AppWindow.Presenter is OverlappedPresenter presenter) presenter.Maximize();
    }

    private void OnAppWindowChanged(AppWindow sender, AppWindowChangedEventArgs args)
    {
        if ((args.DidPositionChange || args.DidSizeChange) && IsNormalWindow())
        {
            _boundsBeforeLastChange = _restoredBounds;
            _restoredBounds = CurrentBounds();
        }

        // Windows resizes the window to the whole screen a moment before it reports the full-screen presenter,
        // so that last "normal" size was really the full-screen one: forget it.
        var enteredFullScreen = args.DidPresenterChange &&
                                _window.AppWindow.Presenter.Kind == AppWindowPresenterKind.FullScreen;
        if (enteredFullScreen && _restoredBounds.Equals(CurrentBounds())) _restoredBounds = _boundsBeforeLastChange;
    }

    /// <summary>Stores the placement and saves immediately (the process may be about to exit).</summary>
    private void Remember()
    {
        _settings.Current.WindowPlacements[_key] = new WindowPlacement
        {
            X = _restoredBounds.X,
            Y = _restoredBounds.Y,
            Width = _restoredBounds.Width,
            Height = _restoredBounds.Height,
            IsMaximized = IsMaximized()
        };
        // Saved on a pool thread: blocking the UI thread on an await that wants the UI thread back would deadlock.
        Task.Run(() => _settings.SaveAsync()).GetAwaiter().GetResult();
    }

    /// <summary>An ordinary window: not maximized, minimized (parked off-screen) or full screen.</summary>
    private bool IsNormalWindow()
    {
        return _window.AppWindow.Presenter is OverlappedPresenter { State: OverlappedPresenterState.Restored };
    }

    private bool IsMaximized()
    {
        return _window.AppWindow.Presenter is OverlappedPresenter { State: OverlappedPresenterState.Maximized };
    }

    private RectInt32 CurrentBounds()
    {
        return new RectInt32(_window.AppWindow.Position.X, _window.AppWindow.Position.Y, _window.AppWindow.Size.Width,
            _window.AppWindow.Size.Height);
    }
}
