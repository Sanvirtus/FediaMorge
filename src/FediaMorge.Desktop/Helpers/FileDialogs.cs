// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using Avalonia;
using Avalonia.Controls;
using Avalonia.Platform.Storage;
using FediaMorge.Desktop.Models;

namespace FediaMorge.Desktop.Helpers;

/// <summary>The file dialogs of the system; every method returns paths, and nothing when the user cancels.</summary>
public static class FileDialogs
{
    /// <summary>Asks for one existing file with one of <paramref name="extensions" />.</summary>
    public static async Task<string?> OpenAsync(Visual owner, string typeName, IReadOnlyList<string> extensions)
    {
        var type = new FilePickerFileType(typeName) { Patterns = [.. extensions.Select(extension => "*" + extension)] };
        var files = await Storage(owner).OpenFilePickerAsync(new FilePickerOpenOptions { FileTypeFilter = [type] });
        return LocalPaths(files).FirstOrDefault();
    }

    /// <summary>Asks for any number of files.</summary>
    public static async Task<IReadOnlyList<string>> OpenManyAsync(Visual owner)
    {
        return LocalPaths(await Storage(owner)
            .OpenFilePickerAsync(new FilePickerOpenOptions { AllowMultiple = true }));
    }

    /// <summary>Asks for a folder.</summary>
    public static async Task<string?> FolderAsync(Visual owner)
    {
        return LocalPaths(await Storage(owner).OpenFolderPickerAsync(new FolderPickerOpenOptions())).FirstOrDefault();
    }

    /// <summary>Asks where to save; the name always ends with <paramref name="extension" />.</summary>
    public static Task<string?> SaveAsync(Visual owner, string name, string typeName, string extension)
    {
        return SaveAsync(owner, name, [new SaveFormat(typeName, [extension])]);
    }

    /// <summary>
    ///     Asks where to save and in which format, the first one proposed. The name always ends with an extension of
    ///     one of the <paramref name="formats" />.
    /// </summary>
    public static async Task<string?> SaveAsync(Visual owner, string name, IReadOnlyList<SaveFormat> formats)
    {
        var types = formats.Select(format => new FilePickerFileType(format.Name)
            { Patterns = [.. format.Extensions.Select(extension => "*" + extension)] }).ToList();
        var result = await Storage(owner).SaveFilePickerWithResultAsync(new FilePickerSaveOptions
        {
            SuggestedFileName = name, FileTypeChoices = types,
            DefaultExtension = formats[0].Extensions[0].TrimStart('.')
        });
        if (result.File?.TryGetLocalPath() is not { } path) return null;
        if (formats.SelectMany(format => format.Extensions)
            .Any(extension => path.EndsWith(extension, StringComparison.OrdinalIgnoreCase))) return path;
        var chosen = result.SelectedFileType is { } type ? types.FindIndex(item => item.Name == type.Name) : 0;
        return path + formats[Math.Max(0, chosen)].Extensions[0];
    }

    private static IStorageProvider Storage(Visual owner)
    {
        return TopLevel.GetTopLevel(owner)!.StorageProvider;
    }

    private static List<string> LocalPaths(IEnumerable<IStorageItem> items)
    {
        return items.Select(item => item.TryGetLocalPath()).OfType<string>().ToList();
    }
}
