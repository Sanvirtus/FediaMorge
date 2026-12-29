// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Collections.ObjectModel;
using FediaMorge.Archives.Helpers;
using FediaMorge.Presentation.Helpers;

namespace FediaMorge.Presentation.ViewModels.Archives;

/// <summary>
///     The archive browser: walks the folders inside an archive like Explorer, opens files in Fedia Morge's viewers
///     and unpacks everything or a selection. This file holds browsing; the other part holds unpacking.
/// </summary>
public sealed partial class ArchiveViewerViewModel : ObservableObject
{
    private readonly IPresentationServices _services;
    private string _currentFolder = string.Empty;
    private string _summary = string.Empty;

    /// <summary>Creates the browser.</summary>
    public ArchiveViewerViewModel(IPresentationServices services)
    {
        _services = services;
        UpCommand = new RelayCommand(() => Navigate(ArchivePaths.Parent(_currentFolder)),
            () => _currentFolder.Length > 0);
        InitializeExtraction();
    }

    public RelayCommand UpCommand { get; }

    /// <summary>The rows of the folder shown: folders first, then files, by name.</summary>
    public ObservableCollection<ArchiveItemViewModel> Items { get; } = [];

    /// <summary>The path bar: the archive, then the folders down to the one shown.</summary>
    public ObservableCollection<ArchiveCrumb> Crumbs { get; } = [];

    public ArchiveContents? Contents { get; private set; }

    public string ArchiveName => Contents is null ? string.Empty : Path.GetFileName(Contents.ArchivePath);

    /// <summary>"ZIP · 120 files · 48 MB → 12 MB (25 %)".</summary>
    public string Summary
    {
        get => _summary;
        private set => SetProperty(ref _summary, value);
    }

    public bool IsEmptyFolder => Items.Count == 0;

    /// <summary>Raised with the path of a file unpacked for viewing; the main window opens it.</summary>
    public event EventHandler<string>? OpenFileRequested;

    /// <summary>Reads the archive and shows its top level.</summary>
    public async Task LoadAsync(string archivePath)
    {
        CancelCommand.Execute(null);
        var contents = await _services.Archives.OpenAsync(archivePath);
        Contents = contents;
        ErrorMessage = null;
        StatusText = null;
        LastDestination = null;
        OnPropertyChanged(nameof(Contents));
        OnPropertyChanged(nameof(ArchiveName));
        Summary = BuildSummary(contents);
        Navigate(string.Empty);
    }

    /// <summary>Forgets the archive (another file was opened).</summary>
    public void Clear()
    {
        CancelCommand.Execute(null);
        Contents = null;
        Items.Clear();
        Crumbs.Clear();
    }

    /// <summary>Shows the folder <paramref name="folderPath" /> inside the archive ("" = top level).</summary>
    public void Navigate(string folderPath)
    {
        if (Contents is null) return;
        _currentFolder = folderPath;
        Items.Clear();
        var children = Contents.Entries.Where(entry => ArchivePaths.Parent(entry.Path) == folderPath)
            .OrderByDescending(entry => entry.IsDirectory)
            .ThenBy(entry => entry.Name, StringComparer.CurrentCultureIgnoreCase);
        foreach (var entry in children)
            Items.Add(new ArchiveItemViewModel(entry, entry.IsDirectory ? FolderSize(entry.Path) : 0));

        Crumbs.Clear();
        Crumbs.Add(new ArchiveCrumb(ArchiveName, string.Empty));
        var path = string.Empty;
        foreach (var part in folderPath.Split('/', StringSplitOptions.RemoveEmptyEntries))
        {
            path = path.Length == 0 ? part : path + "/" + part;
            Crumbs.Add(new ArchiveCrumb(part, path));
        }

        UpCommand.NotifyCanExecuteChanged();
        OnPropertyChanged(nameof(IsEmptyFolder));
    }

    /// <summary>A folder is entered; a file is unpacked to a temporary folder and opened.</summary>
    public async Task OpenItemAsync(ArchiveItemViewModel item)
    {
        if (item.IsFolder)
        {
            Navigate(item.Entry.Path);
            return;
        }

        if (Contents is null) return;
        await RunAsync(async token =>
        {
            StatusText = _services.Localization.Format("Archive_Opening", item.Name);
            var path = await _services.Archives.ExtractForViewingAsync(Contents, item.Entry.Path, token);
            StatusText = null;
            OpenFileRequested?.Invoke(this, path);
        });
    }

    private long FolderSize(string folderPath)
    {
        return Contents!.Entries
            .Where(entry => !entry.IsDirectory && ArchivePaths.IsSameOrInside(entry.Path, folderPath))
            .Sum(entry => entry.Size);
    }

    private string BuildSummary(ArchiveContents contents)
    {
        var sizes = contents.TotalSize > 0
            ? $"{DisplayFormatter.FileSize(contents.TotalSize)} → {DisplayFormatter.FileSize(contents.ArchiveSize)} ({DisplayFormatter.Percent(contents.ArchiveSize / (double)contents.TotalSize)})"
            : DisplayFormatter.FileSize(contents.ArchiveSize);
        return
            $"{contents.Format.DisplayName} · {_services.Localization.Format("Archive_FileCount", contents.FileCount)} · {sizes}";
    }
}
