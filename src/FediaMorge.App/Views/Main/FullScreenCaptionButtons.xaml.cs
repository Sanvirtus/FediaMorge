// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.App.Helpers.Chrome;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace FediaMorge.App.Views.Main;

/// <summary>
///     Minimize / leave full screen / close buttons shown in the top-right corner while the window is full screen,
///     where Windows hides its own caption buttons.
/// </summary>
public sealed partial class FullScreenCaptionButtons : UserControl
{
    /// <summary>Creates the buttons.</summary>
    public FullScreenCaptionButtons()
    {
        InitializeComponent();
    }

    /// <summary>The window the buttons act on.</summary>
    public Window? Owner { get; set; }

    private void OnMinimizeClick(object sender, RoutedEventArgs e)
    {
        if (Owner is not null) WindowHelper.Minimize(Owner);
    }

    private void OnExitFullScreenClick(object sender, RoutedEventArgs e)
    {
        if (Owner is not null) WindowHelper.ExitFullScreen(Owner);
    }

    private void OnCloseClick(object sender, RoutedEventArgs e)
    {
        Owner?.Close();
    }
}
