// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using Avalonia.Controls;
using Avalonia.Interactivity;

namespace FediaMorge.Desktop.Views;

/// <summary>Language, theme, skins and the about text.</summary>
public sealed partial class SettingsView : UserControl
{
    /// <summary>Creates the view.</summary>
    public SettingsView()
    {
        InitializeComponent();
    }

    private async void OnLicensesClick(object? sender, RoutedEventArgs args)
    {
        await new LicensesWindow().ShowDialog((Window)TopLevel.GetTopLevel(this)!);
    }
}
