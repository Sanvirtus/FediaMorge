// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.ComponentModel;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using FediaMorge.Archives.Helpers;
using FediaMorge.Common.Services;
using FediaMorge.Desktop.Helpers;

namespace FediaMorge.Desktop.Views;

/// <summary>Browses an archive like a folder and unpacks it.</summary>
public sealed partial class ArchiveView : UserControl
{
    private ArchiveViewerViewModel? _archive;

    /// <summary>Creates the view.</summary>
    public ArchiveView()
    {
        InitializeComponent();
    }

    private List<ArchiveItemViewModel> Selection =>
        Entries.SelectedItems?.OfType<ArchiveItemViewModel>().ToList() ?? [];

    /// <summary>Raised with the archive the user chose to open.</summary>
    public event EventHandler<string>? OpenArchiveRequested;

    /// <inheritdoc />
    protected override void OnDataContextChanged(EventArgs args)
    {
        base.OnDataContextChanged(args);
        if (_archive is not null) _archive.PropertyChanged -= OnArchiveChanged;
        _archive = DataContext as ArchiveViewerViewModel;
        if (_archive is null) return;
        _archive.PropertyChanged += OnArchiveChanged;
        _archive.AskAboutExistingFiles = count => ExistingFilesWindow.AskAsync(this, count);
    }

    private void OnArchiveChanged(object? sender, PropertyChangedEventArgs args)
    {
        if (args.PropertyName == nameof(ArchiveViewerViewModel.IsIdle)) UpdateExtractSelected();
    }

    private void OnSelectionChanged(object? sender, SelectionChangedEventArgs args)
    {
        UpdateExtractSelected();
    }

    private void UpdateExtractSelected()
    {
        ExtractSelectedButton.IsEnabled = _archive is { IsIdle: true } && Selection.Count > 0;
    }

    private async void OnOpenClick(object? sender, RoutedEventArgs args)
    {
        var path = await FileDialogs.OpenAsync(this, LocalizationService.Instance.Get("Settings_ShellArchives"),
            ArchiveFormats.Extensions);
        if (path is not null) OpenArchiveRequested?.Invoke(this, path);
    }

    private async void OnExtractToClick(object? sender, RoutedEventArgs args)
    {
        if (_archive?.Contents is null) return;
        if (await FileDialogs.FolderAsync(this) is { } folder) await _archive.ExtractAsync(null, folder);
    }

    private async void OnExtractSelectedClick(object? sender, RoutedEventArgs args)
    {
        var selection = Selection;
        if (_archive is null || selection.Count == 0) return;
        if (await FileDialogs.FolderAsync(this) is { } folder) await _archive.ExtractAsync(selection, folder);
    }

    private void OnCrumbClick(object? sender, RoutedEventArgs args)
    {
        if (sender is Control { DataContext: ArchiveCrumb crumb }) _archive?.Navigate(crumb.FolderPath);
    }

    private async void OnEntryDoubleTapped(object? sender, TappedEventArgs args)
    {
        await OpenSelectedAsync();
    }

    private async void OnEntriesKeyDown(object? sender, KeyEventArgs args)
    {
        if (args.Key == Key.Back) _archive?.UpCommand.Execute(null);
        else if (args.Key == Key.Enter) await OpenSelectedAsync();
    }

    private async Task OpenSelectedAsync()
    {
        if (_archive is not null && Selection is [var item, ..]) await _archive.OpenItemAsync(item);
    }
}
