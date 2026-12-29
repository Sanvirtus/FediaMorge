// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.App.Enums;
using FediaMorge.App.Helpers;
using FediaMorge.Common.Helpers;

namespace FediaMorge.App.ViewModels.Main;

/// <summary>
///     The archive part of the main window: archives open in the archive browser, a picture, video or song inside
///     one opens in its viewer, and "Back to archive" returns to the folder the user was in.
/// </summary>
public sealed partial class MainViewModel
{
    private string? _archiveFileShown;

    /// <summary>The archive browser.</summary>
    public ArchiveViewerViewModel ArchiveViewer { get; }

    /// <summary>Opens the "Compress" window.</summary>
    public RelayCommand CompressCommand { get; }

    /// <summary>Shows the archive browser again after opening a file from the archive.</summary>
    public RelayCommand BackToArchiveCommand { get; }

    public bool IsArchiveViewerVisible => ViewerKind == ViewerKind.Archive;

    /// <summary>True while a file from an archive is shown and the archive can be returned to.</summary>
    public bool CanReturnToArchive => ArchiveViewer.Contents is not null && _archiveFileShown is not null
                                                                         && CurrentFilePath == _archiveFileShown &&
                                                                         ViewerKind is ViewerKind.Image
                                                                             or ViewerKind.Video;

    /// <summary>Raised when the view should open the "Compress" window.</summary>
    public event EventHandler? CompressRequested;

    private void ReturnToArchive()
    {
        VideoPlayer.Player.Pause();
        ViewerKind = ViewerKind.Archive;
    }

    private async Task OpenArchiveAsync(string path)
    {
        IsBusy = true;
        ErrorMessage = null;
        try
        {
            Music.Pause();
            VideoPlayer.Close();
            ImageViewer.Clear();
            await ArchiveViewer.LoadAsync(path);
            CurrentFilePath = path;
            ViewerKind = ViewerKind.Archive;
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException
                                              or InvalidDataException or NotSupportedException)
        {
            ErrorMessage =
                Services.Localization.Format("Archive_CannotOpen", Path.GetFileName(path), exception.Message);
        }
        finally
        {
            IsBusy = false;
        }
    }

    /// <summary>Explorer "Extract here": shows the archive and unpacks it into a folder next to it.</summary>
    public async Task ExtractHereAsync(string archivePath)
    {
        await OpenArchiveAsync(archivePath);
        if (ViewerKind == ViewerKind.Archive) await ArchiveViewer.ExtractAsync(null, null);
    }

    /// <summary>A file from the archive: Fedia Morge's own viewers open what they can, Windows opens the rest.</summary>
    private async void OnArchiveFileRequested(object? sender, string path)
    {
        if (MediaFormats.DetectKind(path) == MediaKind.Unknown && !Services.Archives.IsArchive(path))
        {
            ShellLauncher.OpenFile(path);
            return;
        }

        _archiveFileShown = path;
        await OpenFileAsync(path);
        OnPropertyChanged(nameof(CanReturnToArchive));
    }
}
