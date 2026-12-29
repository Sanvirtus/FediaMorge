// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using Avalonia.Controls;
using Avalonia.Interactivity;
using FediaMorge.Common.Helpers;
using FediaMorge.Common.Services;
using FediaMorge.Desktop.Helpers;
using FediaMorge.Desktop.ViewModels;

namespace FediaMorge.Desktop.Views;

/// <summary>Opens pictures and videos.</summary>
public sealed partial class ViewerView : UserControl
{
    /// <summary>Creates the view.</summary>
    public ViewerView()
    {
        InitializeComponent();
        VideoPage.FullScreenToggled += (_, _) => Main.IsFullScreen = !Main.IsFullScreen;
    }

    private MainViewModel Main => (MainViewModel)DataContext!;

    private async void OnOpenClick(object? sender, RoutedEventArgs args)
    {
        var path = await FileDialogs.OpenAsync(this, LocalizationService.Instance.Get("Main_Open"),
            [.. MediaFormats.ImageInputExtensions, .. MediaFormats.VideoInputExtensions]);
        if (path is not null) Main.OpenPaths([path]);
    }
}
