// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.App.Helpers.Chrome;
using FediaMorge.App.Helpers.Diagnostics;
using FediaMorge.App.Services;
using FediaMorge.App.Views.Skins;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;

namespace FediaMorge.App.Helpers.Skins;

/// <summary>
///     Dresses a window in the active skin: the painted background behind the content, the window material (Mica,
///     Acrylic or none), light/dark controls, and live updates when the skin or the theme setting changes.
/// </summary>
public sealed class SkinWindowDecorator
{
    private const int SpanEverything = 64; // more rows/columns than any window grid has
    private readonly SkinBackdrop _backdrop = new();
    private readonly ISettingsService _settings;
    private readonly SkinManager _skins;

    private readonly Window _window;
    private bool _isClosed;

    private SkinWindowDecorator(Window window, SkinManager skins, ISettingsService settings)
    {
        _window = window;
        _skins = skins;
        _settings = settings;
        if (window.Content is Panel root)
        {
            Grid.SetRowSpan(_backdrop, SpanEverything);
            Grid.SetColumnSpan(_backdrop, SpanEverything);
            root.Children.Insert(0, _backdrop);
        }

        skins.SkinChanged += OnSkinChanged;
        settings.Saved += OnSettingsSaved;
        window.Closed += OnClosed;
        Apply();
    }

    /// <summary>Raised after the skin was re-applied (views adjust their layout to the new skin).</summary>
    public event EventHandler? Applied;

    /// <summary>Skins <paramref name="window" />, whose content must be a panel (its background goes underneath).</summary>
    public static SkinWindowDecorator Attach(Window window, SkinManager skins, ISettingsService settings)
    {
        return new SkinWindowDecorator(window, skins, settings);
    }

    /// <summary>Re-applies the theme (after content was rebuilt, e.g. for another language).</summary>
    public void Refresh()
    {
        Apply();
    }

    private void Apply()
    {
        if (_isClosed) return;
        var skin = _skins.Current;
        _backdrop.Show(skin);
        _window.SystemBackdrop = skin.Background.Kind switch
        {
            SkinBackgroundKind.Mica => _window.SystemBackdrop as MicaBackdrop ?? new MicaBackdrop(),
            SkinBackgroundKind.Acrylic => _window.SystemBackdrop as DesktopAcrylicBackdrop ??
                                          new DesktopAcrylicBackdrop(),
            _ => null
        };

        WindowHelper.ApplyAppearance(_window, _skins.EffectiveTheme);
        Applied?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>
    ///     Existing controls look up {ThemeResource} references again only when their theme changes, so the window passes
    ///     through the other theme and comes back on a later dispatcher pass (WinUI ignores a change undone within the same
    ///     pass). Recreating the controls instead would leave the old ones alive, bound to the view models, and WinUI
    ///     fails the process on exit while tearing them down.
    /// </summary>
    private void OnSkinChanged(object? sender, EventArgs args)
    {
        if (_isClosed || _window.Content is not FrameworkElement root) return;
        root.RequestedTheme = root.ActualTheme == ElementTheme.Dark ? ElementTheme.Light : ElementTheme.Dark;
        _window.DispatcherQueue.EnqueueGuarded(Apply, DispatcherQueuePriority.Low);
    }

    /// <summary>The theme setting may have changed; settings are saved from a background thread.</summary>
    private void OnSettingsSaved(object? sender, EventArgs args)
    {
        _window.DispatcherQueue.EnqueueGuarded(Apply);
    }

    private void OnClosed(object sender, WindowEventArgs args)
    {
        _isClosed = true;
        _skins.SkinChanged -= OnSkinChanged;
        _settings.Saved -= OnSettingsSaved;
        _backdrop.Release();
    }
}
