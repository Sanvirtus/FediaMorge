// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.App.Models;

namespace FediaMorge.App.Interfaces;

/// <summary>Native Windows file dialogs.</summary>
public interface IFilePickerService
{
    /// <summary>Lets the user choose an image, video, audio or playlist file; returns null when cancelled.</summary>
    Task<string?> PickMediaFileAsync(nint ownerWindow);

    /// <summary>Lets the user choose where to save a file; returns null when cancelled.</summary>
    Task<string?> PickSaveFileAsync(nint ownerWindow, string suggestedPath, string extension,
        string fileTypeDescription);

    /// <summary>Lets the user choose audio files for the music player; empty when cancelled.</summary>
    Task<IReadOnlyList<string>> PickAudioFilesAsync(nint ownerWindow);

    /// <summary>Lets the user choose one file with one of <paramref name="extensions" />; returns null when cancelled.</summary>
    Task<string?> PickFileAsync(nint ownerWindow, IReadOnlyList<string> extensions);

    /// <summary>Lets the user choose a playlist file to import; returns null when cancelled.</summary>
    Task<string?> PickPlaylistFileAsync(nint ownerWindow);

    /// <summary>Save dialog offering several file types; returns null when cancelled.</summary>
    Task<string?> PickSaveFileAsync(nint ownerWindow, string suggestedName, IReadOnlyList<FileTypeChoice> fileTypes);

    /// <summary>Lets the user choose any number of files of any type; empty when cancelled.</summary>
    Task<IReadOnlyList<string>> PickFilesAsync(nint ownerWindow);

    /// <summary>Lets the user choose a folder; returns null when cancelled.</summary>
    Task<string?> PickFolderAsync(nint ownerWindow);
}
