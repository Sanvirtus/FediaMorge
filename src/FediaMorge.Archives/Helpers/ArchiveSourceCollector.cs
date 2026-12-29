// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Common.Helpers;

namespace FediaMorge.Archives.Helpers;

/// <summary>
///     Turns the files and folders the user picked into the list of archive entries: a picked folder keeps its own
///     name as the top folder in the archive, like Explorer's "Send to → Compressed folder".
/// </summary>
public static class ArchiveSourceCollector
{
    /// <summary>Every file and folder to pack, folders first within each level; the output archive itself is skipped.</summary>
    public static IReadOnlyList<ArchiveSourceFile> Collect(IReadOnlyList<string> sources, string? outputPath = null)
    {
        var result = new List<ArchiveSourceFile>();
        var used = new HashSet<string>(FileNameComparison.Comparer);
        var skip = outputPath is null ? null : Path.GetFullPath(outputPath);
        foreach (var source in sources.Select(Path.GetFullPath))
        {
            var name = Path.GetFileName(source.TrimEnd(Path.DirectorySeparatorChar));
            if (Directory.Exists(source)) AddFolder(result, used, new DirectoryInfo(source), name, skip);
            else if (File.Exists(source)) AddFile(result, used, new FileInfo(source), name, skip);
            else throw new FileNotFoundException("The file or folder to pack no longer exists.", source);
        }

        return result;
    }

    private static void AddFolder(List<ArchiveSourceFile> result, HashSet<string> used, DirectoryInfo folder,
        string entryPath, string? skip)
    {
        if (!used.Add(entryPath)) return;
        result.Add(new ArchiveSourceFile(folder.FullName, entryPath, true, 0, folder.LastWriteTimeUtc));
        foreach (var child in folder.EnumerateFileSystemInfos().OrderBy(info => info is FileInfo)
                     .ThenBy(info => info.Name, StringComparer.OrdinalIgnoreCase))
        {
            var childPath = entryPath + "/" + child.Name;
            if (child is DirectoryInfo childFolder)
            {
                // Links and junctions could loop forever or reach outside the folder; they are not followed.
                if (!childFolder.Attributes.HasFlag(FileAttributes.ReparsePoint))
                    AddFolder(result, used, childFolder, childPath, skip);
            }
            else if (child is FileInfo file) AddFile(result, used, file, childPath, skip);
        }
    }

    private static void AddFile(List<ArchiveSourceFile> result, HashSet<string> used, FileInfo file, string entryPath,
        string? skip)
    {
        if (string.Equals(file.FullName, skip, FileNameComparison.Comparison) || !used.Add(entryPath)) return;
        result.Add(new ArchiveSourceFile(file.FullName, entryPath, false, file.Length, file.LastWriteTimeUtc));
    }
}
