// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Runtime.InteropServices;
using Windows.Graphics;
using Windows.UI;
using FediaMorge.Common.Services;
using Microsoft.UI;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using WinRT.Interop;

namespace FediaMorge.App.Helpers.Chrome;

/// <summary>Shared window chrome: custom title bar, icon, theme and right-to-left layout.</summary>
public static class WindowHelper
{
    private const string IconRelativePath = @"Assets\FediaMorge.ico";
    private const int ShowWindowMinimize = 6; // SW_MINIMIZE
    private const byte HoverTintAlpha = 0x20; // about 12 % opacity, matching Windows' own caption buttons

    private static readonly Color DarkThemeHover =
        Color.FromArgb(HoverTintAlpha, byte.MaxValue, byte.MaxValue, byte.MaxValue);

    private static readonly Color LightThemeHover = Color.FromArgb(HoverTintAlpha, 0, 0, 0);

    /// <summary>
    ///     Applies FediaMorge's Fluent chrome to <paramref name="window" /> and restores its remembered placement
    ///     (stored under <paramref name="placementKey" />); <paramref name="width" />/<paramref name="height" /> are the
    ///     first-run size.
    /// </summary>
    public static void ConfigureChrome(Window window, FrameworkElement titleBar, int width, int height,
        string placementKey,
        ISettingsService settings)
    {
        window.ExtendsContentIntoTitleBar = true;
        SetTitleBar(window, titleBar);
        window.AppWindow.SetIcon(Path.Combine(AppContext.BaseDirectory, IconRelativePath));
        window.AppWindow.Resize(new SizeInt32(Scale(window, width), Scale(window, height)));
        WindowPlacementTracker.Attach(window, placementKey, settings);
    }

    /// <summary>
    ///     Makes <paramref name="titleBar" /> the drag area. Windows keeps the caption buttons on the right in every
    ///     language, so the title always starts on the left.
    /// </summary>
    public static void SetTitleBar(Window window, FrameworkElement titleBar)
    {
        titleBar.FlowDirection = FlowDirection.LeftToRight;
        window.SetTitleBar(titleBar);
    }

    /// <summary>The Win32 handle (needed by file pickers).</summary>
    public static nint GetHandle(Window window)
    {
        return WindowNative.GetWindowHandle(window);
    }

    /// <summary>Applies the theme and reading direction to the window content and caption buttons.</summary>
    public static void ApplyAppearance(Window window, AppTheme theme)
    {
        if (window.Content is not FrameworkElement root) return;
        root.RequestedTheme = theme switch
        {
            AppTheme.Light => ElementTheme.Light,
            AppTheme.Dark => ElementTheme.Dark,
            _ => ElementTheme.Default
        };
        root.FlowDirection = LocalizationService.Instance.IsRightToLeft
            ? FlowDirection.RightToLeft
            : FlowDirection.LeftToRight;

        // Caption buttons are drawn by the system; give them a foreground that matches the effective theme.
        var isDark = root.ActualTheme == ElementTheme.Dark;
        window.AppWindow.TitleBar.ButtonForegroundColor = isDark ? Colors.White : Colors.Black;
        window.AppWindow.TitleBar.ButtonBackgroundColor = Colors.Transparent;
        window.AppWindow.TitleBar.ButtonInactiveBackgroundColor = Colors.Transparent;
        window.AppWindow.TitleBar.ButtonHoverBackgroundColor = isDark ? DarkThemeHover : LightThemeHover;
    }

    /// <summary>Toggles borderless full screen.</summary>
    public static void ToggleFullScreen(Window window)
    {
        window.AppWindow.SetPresenter(IsFullScreen(window)
            ? AppWindowPresenterKind.Overlapped
            : AppWindowPresenterKind.FullScreen);
    }

    /// <summary>True while the window uses the borderless full-screen presenter.</summary>
    public static bool IsFullScreen(Window window)
    {
        return window.AppWindow.Presenter.Kind == AppWindowPresenterKind.FullScreen;
    }

    /// <summary>Returns to a normal window; does nothing when the window is not full screen.</summary>
    public static void ExitFullScreen(Window window)
    {
        if (IsFullScreen(window)) window.AppWindow.SetPresenter(AppWindowPresenterKind.Overlapped);
    }

    /// <summary>Minimizes the window; also works in full screen, whose presenter has no minimize of its own.</summary>
    public static void Minimize(Window window)
    {
        ShowWindow(GetHandle(window), ShowWindowMinimize);
    }

    /// <summary>Converts device-independent pixels to physical pixels for the window's monitor.</summary>
    private static int Scale(Window window, int deviceIndependentPixels)
    {
        const double DefaultDpi = 96.0;
        var dpi = GetDpiForWindow(GetHandle(window));
        return (int)(deviceIndependentPixels * (dpi > 0 ? dpi / DefaultDpi : 1));
    }

    [DllImport("user32.dll")]
    private static extern uint GetDpiForWindow(nint windowHandle);

    [DllImport("user32.dll")]
    private static extern bool ShowWindow(nint windowHandle, int command);
}
