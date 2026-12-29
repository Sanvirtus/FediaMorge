// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using Avalonia.Controls;
using Avalonia.Interactivity;
using FediaMorge.Desktop.Helpers;

namespace FediaMorge.Desktop.Views;

/// <summary>Packs files and folders into a new archive.</summary>
public sealed partial class CreateArchiveView : UserControl
{
    /// <summary>Creates the view.</summary>
    public CreateArchiveView()
    {
        InitializeComponent();
    }

    private CreateArchiveViewModel Archive => (CreateArchiveViewModel)DataContext!;

    private async void OnAddFilesClick(object? sender, RoutedEventArgs args)
    {
        Archive.AddSources(await FileDialogs.OpenManyAsync(this));
    }

    private async void OnAddFolderClick(object? sender, RoutedEventArgs args)
    {
        if (await FileDialogs.FolderAsync(this) is { } folder) Archive.AddSources([folder]);
    }

    private void OnRemoveClick(object? sender, RoutedEventArgs args)
    {
        Archive.RemoveSources(SourceList.SelectedItems?.OfType<ArchiveSourceItem>() ?? []);
    }

    private async void OnBrowseClick(object? sender, RoutedEventArgs args)
    {
        var format = Archive.SelectedFormat;
        var path = await FileDialogs.SaveAsync(this, Archive.SuggestedFileName, format.DisplayName, format.Extension);
        if (path is not null) Archive.ChooseOutput(path);
    }
}
