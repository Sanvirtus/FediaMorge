// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using Windows.ApplicationModel.DataTransfer;
using Windows.Storage;
using Windows.System;
using FediaMorge.App.Helpers.Chrome;
using FediaMorge.App.Helpers.Skins;
using FediaMorge.App.Models;
using FediaMorge.App.Services;
using FediaMorge.Common.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Input;

namespace FediaMorge.App.Views.Archives;

/// <summary>Packs files and folders into a new archive with a chosen format and compression level.</summary>
public sealed partial class CreateArchiveWindow : Window
{
    private const int InitialWidth = 760;
    private const int InitialHeight = 700;

    private readonly AppServices _services;

    /// <summary>Creates the window with <paramref name="initialSources" /> already listed.</summary>
    public CreateArchiveWindow(AppServices services, IEnumerable<string> initialSources)
    {
        _services = services;
        ViewModel = new CreateArchiveViewModel(services, initialSources);
        InitializeComponent();
        Title = LocalizationService.Instance.Get("Archive_CreateTitle");
        WindowHelper.ConfigureChrome(this, WindowTitleBar, InitialWidth, InitialHeight, nameof(CreateArchiveWindow),
            services.Settings);
        SkinWindowDecorator.Attach(this, services.Skins, services.Settings);

        // Closing the window stops packing; the unfinished ".part" file is removed by the archiver.
        Closed += (_, _) => ViewModel.CancelCommand.Execute(null);

        var taskbar = new TaskbarProgress(this);
        ViewModel.PropertyChanged += (_, args) =>
        {
            if (args.PropertyName is nameof(CreateArchiveViewModel.ProgressValue)
                or nameof(CreateArchiveViewModel.IsRunning))
            {
                taskbar.Show(ViewModel.ProgressValue / 100,
                    ViewModel.IsRunning ? TaskbarProgressState.Normal : TaskbarProgressState.None);
            }
        };
    }

    public CreateArchiveViewModel ViewModel { get; }

    /// <summary>x:Bind helper.</summary>
    public bool HasText(string? text)
    {
        return !string.IsNullOrEmpty(text);
    }

    private async void OnAddFiles(object sender, RoutedEventArgs e)
    {
        ViewModel.AddSources(await _services.FilePicker.PickFilesAsync(WindowHelper.GetHandle(this)));
    }

    private async void OnAddFolder(object sender, RoutedEventArgs e)
    {
        var folder = await _services.FilePicker.PickFolderAsync(WindowHelper.GetHandle(this));
        if (folder is not null) ViewModel.AddSources(new[] { folder });
    }

    private void OnRemoveSelected(object sender, RoutedEventArgs e)
    {
        ViewModel.RemoveSources(SourceList.SelectedItems.OfType<ArchiveSourceItem>());
    }

    private void OnSourceListKeyDown(object sender, KeyRoutedEventArgs e)
    {
        if (e.Key != VirtualKey.Delete || ViewModel.IsRunning) return;
        ViewModel.RemoveSources(SourceList.SelectedItems.OfType<ArchiveSourceItem>());
        e.Handled = true;
    }

    private async void OnBrowseOutput(object sender, RoutedEventArgs e)
    {
        // The save dialog takes only one-dot extensions: ".tar.gz" is offered as ".gz" and completed afterwards.
        var format = ViewModel.SelectedFormat;
        var dialogExtension = format.Extension[format.Extension.LastIndexOf('.')..];
        var choices = new[] { new FileTypeChoice(format.DisplayName, new[] { dialogExtension }) };
        var path = await _services.FilePicker.PickSaveFileAsync(WindowHelper.GetHandle(this),
            ViewModel.SuggestedFileName, choices);
        if (path is null) return;
        if (!path.EndsWith(format.Extension, StringComparison.OrdinalIgnoreCase) &&
            path.EndsWith(dialogExtension, StringComparison.OrdinalIgnoreCase))
            path = path[..^dialogExtension.Length];
        ViewModel.ChooseOutput(path);
    }

    private void OnSourcesDragOver(object sender, DragEventArgs e)
    {
        if (ViewModel.IsIdle && e.DataView.Contains(StandardDataFormats.StorageItems))
            e.AcceptedOperation = DataPackageOperation.Copy;
    }

    private async void OnSourcesDrop(object sender, DragEventArgs e)
    {
        if (!ViewModel.IsIdle || !e.DataView.Contains(StandardDataFormats.StorageItems)) return;
        var items = await e.DataView.GetStorageItemsAsync();
        ViewModel.AddSources(items.OfType<IStorageItem>().Select(item => item.Path)
            .Where(path => !string.IsNullOrEmpty(path)));
    }
}
