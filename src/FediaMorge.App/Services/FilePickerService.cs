// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using Windows.Storage.Pickers;
using FediaMorge.App.Interfaces;
using FediaMorge.App.Models;
using FediaMorge.Archives.Helpers;
using FediaMorge.Common.Helpers;
using WinRT.Interop;

namespace FediaMorge.App.Services;

/// <summary>
///     Windows file pickers. Unpackaged desktop apps must associate each picker with an owner window
///     (<see cref="InitializeWithWindow" />), otherwise the picker throws.
/// </summary>
public sealed class FilePickerService : IFilePickerService
{
    private const string AllFilesFilter = "*";

    /// <inheritdoc />
    public async Task<string?> PickMediaFileAsync(nint ownerWindow)
    {
        var picker = new FileOpenPicker
            { ViewMode = PickerViewMode.Thumbnail, SuggestedStartLocation = PickerLocationId.PicturesLibrary };
        var extensions = MediaFormats.ImageInputExtensions.Concat(MediaFormats.VideoInputExtensions)
            .Concat(MediaFormats.AudioInputExtensions).Concat(MediaFormats.PlaylistExtensions)
            .Concat(ArchiveFormats.Extensions.Where(extension =>
                extension.LastIndexOf('.') == 0)); // the picker takes no ".tar.gz"
        foreach (var extension in extensions.Distinct().Order())
            picker.FileTypeFilter.Add(extension);
        picker.FileTypeFilter.Add(AllFilesFilter);

        InitializeWithWindow.Initialize(picker, ownerWindow);
        var file = await picker.PickSingleFileAsync();
        return file?.Path;
    }

    /// <inheritdoc />
    public async Task<string?> PickSaveFileAsync(nint ownerWindow, string suggestedPath, string extension,
        string fileTypeDescription)
    {
        var picker = new FileSavePicker { SuggestedFileName = Path.GetFileNameWithoutExtension(suggestedPath) };
        picker.FileTypeChoices.Add(fileTypeDescription, [extension]);

        InitializeWithWindow.Initialize(picker, ownerWindow);
        var file = await picker.PickSaveFileAsync();
        return file?.Path;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<string>> PickAudioFilesAsync(nint ownerWindow)
    {
        var picker = new FileOpenPicker
            { ViewMode = PickerViewMode.List, SuggestedStartLocation = PickerLocationId.MusicLibrary };
        foreach (var extension in MediaFormats.AudioInputExtensions.Order()) picker.FileTypeFilter.Add(extension);

        InitializeWithWindow.Initialize(picker, ownerWindow);
        var files = await picker.PickMultipleFilesAsync();
        return files?.Select(file => file.Path).ToList() ?? [];
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<string>> PickFilesAsync(nint ownerWindow)
    {
        var picker = new FileOpenPicker
            { ViewMode = PickerViewMode.List, SuggestedStartLocation = PickerLocationId.DocumentsLibrary };
        picker.FileTypeFilter.Add(AllFilesFilter);

        InitializeWithWindow.Initialize(picker, ownerWindow);
        var files = await picker.PickMultipleFilesAsync();
        return files?.Select(file => file.Path).ToList() ?? [];
    }

    /// <inheritdoc />
    public async Task<string?> PickFileAsync(nint ownerWindow, IReadOnlyList<string> extensions)
    {
        var picker = new FileOpenPicker
            { ViewMode = PickerViewMode.List, SuggestedStartLocation = PickerLocationId.Downloads };
        foreach (var extension in extensions) picker.FileTypeFilter.Add(extension);

        InitializeWithWindow.Initialize(picker, ownerWindow);
        var file = await picker.PickSingleFileAsync();
        return file?.Path;
    }

    /// <inheritdoc />
    public async Task<string?> PickPlaylistFileAsync(nint ownerWindow)
    {
        var picker = new FileOpenPicker
            { ViewMode = PickerViewMode.List, SuggestedStartLocation = PickerLocationId.MusicLibrary };
        foreach (var extension in MediaFormats.PlaylistExtensions.Order()) picker.FileTypeFilter.Add(extension);

        InitializeWithWindow.Initialize(picker, ownerWindow);
        var file = await picker.PickSingleFileAsync();
        return file?.Path;
    }

    /// <inheritdoc />
    public async Task<string?> PickSaveFileAsync(nint ownerWindow, string suggestedName,
        IReadOnlyList<FileTypeChoice> fileTypes)
    {
        var picker = new FileSavePicker
            { SuggestedFileName = suggestedName, SuggestedStartLocation = PickerLocationId.MusicLibrary };
        foreach (var fileType in fileTypes)
            picker.FileTypeChoices.Add(fileType.Description, fileType.Extensions.ToList());

        InitializeWithWindow.Initialize(picker, ownerWindow);
        var file = await picker.PickSaveFileAsync();
        return file?.Path;
    }

    /// <inheritdoc />
    public async Task<string?> PickFolderAsync(nint ownerWindow)
    {
        var picker = new FolderPicker();
        picker.FileTypeFilter.Add(AllFilesFilter);

        InitializeWithWindow.Initialize(picker, ownerWindow);
        var folder = await picker.PickSingleFolderAsync();
        return folder?.Path;
    }
}
