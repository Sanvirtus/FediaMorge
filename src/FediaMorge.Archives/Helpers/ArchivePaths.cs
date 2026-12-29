// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Archives.Helpers;

/// <summary>
///     Path rules shared by every archive format: entry names use forward slashes, and nothing is ever extracted
///     outside the chosen folder, whatever "../" or drive letters a hostile archive contains ("zip slip").
/// </summary>
public static class ArchivePaths
{
    private const char EntrySeparator = '/';

    /// <summary>"folder\sub/file.txt/" → "folder/sub/file.txt"; leading "./" and "/" removed.</summary>
    public static string Normalize(string entryPath)
    {
        var path = entryPath.Replace('\\', EntrySeparator).Trim(EntrySeparator);
        while (path.StartsWith("./", StringComparison.Ordinal)) path = path[2..];
        return path;
    }

    /// <summary>The folder that holds <paramref name="entryPath" />, or an empty string at the top level.</summary>
    public static string Parent(string entryPath)
    {
        var separator = entryPath.LastIndexOf(EntrySeparator);
        return separator < 0 ? string.Empty : entryPath[..separator];
    }

    /// <summary>
    ///     The full path on disk for <paramref name="entryPath" /> under <paramref name="destination" />.
    ///     Throws when the entry would land outside the destination.
    /// </summary>
    public static string ResolveInside(string destination, string entryPath)
    {
        var root = Path.GetFullPath(destination);
        var rootWithSeparator = root.EndsWith(Path.DirectorySeparatorChar) ? root : root + Path.DirectorySeparatorChar;
        var target = Path.GetFullPath(Path.Combine(root,
            Normalize(entryPath).Replace(EntrySeparator, Path.DirectorySeparatorChar)));
        if (!target.StartsWith(rootWithSeparator, StringComparison.Ordinal) && target != root)
            throw new InvalidDataException($"The archive entry \"{entryPath}\" points outside the destination folder.");
        return target;
    }

    /// <summary>True when <paramref name="entryPath" /> is <paramref name="folderOrFile" /> or lies inside that folder.</summary>
    public static bool IsSameOrInside(string entryPath, string folderOrFile)
    {
        return entryPath == folderOrFile ||
               entryPath.StartsWith(folderOrFile + EntrySeparator, StringComparison.Ordinal);
    }

    /// <summary>
    ///     Adds the folders that are only implied by file paths ("a/b/c.txt" implies "a" and "a/b"), so every
    ///     archive can be browsed like a folder tree.
    /// </summary>
    public static IReadOnlyList<ArchiveEntry> WithImpliedFolders(IEnumerable<ArchiveEntry> entries)
    {
        var result = new List<ArchiveEntry>();
        var folders = new HashSet<string>(StringComparer.Ordinal);
        foreach (var entry in entries.Where(entry => entry.Path.Length > 0))
        {
            if (entry.IsDirectory && !folders.Add(entry.Path)) continue;
            result.Add(entry);
            for (var parent = Parent(entry.Path); parent.Length > 0 && folders.Add(parent); parent = Parent(parent))
                result.Add(new ArchiveEntry(parent, 0, null, null, true));
        }

        return result;
    }
}
