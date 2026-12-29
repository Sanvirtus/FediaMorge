// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using Avalonia.Controls;
using Avalonia.Interactivity;
using FediaMorge.Desktop.Helpers;
using FediaMorge.Desktop.Models;
using FediaMorge.Desktop.ViewModels;

namespace FediaMorge.Desktop.Views;

/// <summary>The genre gallery.</summary>
public sealed partial class GeneratorView : UserControl
{
    /// <summary>Creates the view.</summary>
    public GeneratorView()
    {
        InitializeComponent();
    }

    private async void OnSaveClick(object? sender, RoutedEventArgs args)
    {
        if (DataContext is not GeneratorViewModel generator) return;
        var formats = generator.SaveFormats.Select(format => new SaveFormat(format.DisplayName, [format.Extension]));
        var path = await FileDialogs.SaveAsync(this, generator.SuggestedFileName, formats.ToList());
        if (path is not null) await generator.SaveAsync(path);
    }
}
