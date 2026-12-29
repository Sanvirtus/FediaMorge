// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.ComponentModel;
using System.Runtime.CompilerServices;
using Windows.System;
using FediaMorge.App.Helpers.Archives;
using FediaMorge.App.Helpers.Chrome;
using FediaMorge.App.Helpers.Diagnostics;
using FediaMorge.App.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;

namespace FediaMorge.App.Views.Archives;

/// <summary>The archive browser page: path bar, file list, unpack buttons and progress.</summary>
public sealed partial class ArchiveViewerView : UserControl, INotifyPropertyChanged
{
    private readonly Window _owner;
    private readonly AppServices _services;
    private int _selectionCount;

    /// <summary>Creates the page.</summary>
    public ArchiveViewerView(ArchiveViewerViewModel viewModel, Window owner, AppServices services)
    {
        ViewModel = viewModel;
        _owner = owner;
        _services = services;
        InitializeComponent();
        viewModel.AskAboutExistingFiles = count => ExistingFilesDialog.AskAsync(XamlRoot, ActualTheme, count);
    }

    public ArchiveViewerViewModel ViewModel { get; }

    /// <summary>Number of selected rows (for the "Extract selected" button).</summary>
    public int SelectionCount
    {
        get => _selectionCount;
        private set
        {
            if (_selectionCount == value) return;
            _selectionCount = value;
            OnPropertyChanged();
        }
    }

    /// <inheritdoc />
    public event PropertyChangedEventHandler? PropertyChanged;

    /// <summary>x:Bind helper.</summary>
    public bool CanExtractSelected(bool isIdle, int selectionCount)
    {
        return isIdle && selectionCount > 0;
    }

    /// <summary>x:Bind helper.</summary>
    public bool HasText(string? text)
    {
        return !string.IsNullOrEmpty(text);
    }

    /// <summary>x:Bind helper.</summary>
    public Visibility VisibleWhenText(string? text)
    {
        return string.IsNullOrEmpty(text) ? Visibility.Collapsed : Visibility.Visible;
    }

    private void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        SelectionCount = EntryList.SelectedItems.Count;
    }

    private void OnEntryDoubleTapped(object sender, DoubleTappedRoutedEventArgs e)
    {
        OpenSelected();
    }

    private void OnEntryListKeyDown(object sender, KeyRoutedEventArgs e)
    {
        if (e.Key == VirtualKey.Enter) OpenSelected();
        else if (e.Key == VirtualKey.Back) ViewModel.UpCommand.Execute(null);
        else return;
        e.Handled = true;
    }

    private void OpenSelected()
    {
        if (EntryList.SelectedItem is ArchiveItemViewModel item) ViewModel.OpenItemAsync(item).ReportFailure();
    }

    private void OnCrumbClicked(BreadcrumbBar sender, BreadcrumbBarItemClickedEventArgs args)
    {
        if (args.Item is ArchiveCrumb crumb) ViewModel.Navigate(crumb.FolderPath);
    }

    private async void OnExtractToClick(object sender, RoutedEventArgs e)
    {
        var folder = await _services.FilePicker.PickFolderAsync(WindowHelper.GetHandle(_owner));
        if (folder is not null) await ViewModel.ExtractAsync(null, folder);
    }

    private async void OnExtractSelectedClick(object sender, RoutedEventArgs e)
    {
        var selection = EntryList.SelectedItems.OfType<ArchiveItemViewModel>().ToList();
        if (selection.Count == 0) return;
        var folder = await _services.FilePicker.PickFolderAsync(WindowHelper.GetHandle(_owner));
        if (folder is not null) await ViewModel.ExtractAsync(selection, folder);
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
