// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Common.Helpers;

namespace FediaMorge.Archives.Helpers;

/// <summary>
///     The folder an archive is unpacked into. Every format writes its files through this class, so the choice about
///     existing files is applied the same way everywhere and nothing lands outside the folder.
/// </summary>
/// <remarks>
///     A file is written under a temporary name and only renamed once it is complete: cancelling, or a damaged
///     archive, never costs the user the file that was there before.
/// </remarks>
public sealed class ExtractionTarget(string destination, ExistingFileAction existingFiles)
{
    private const string PartialSuffix = ".fmpart";
    private const int FirstDuplicateNumber = 2;

    /// <summary>Where each entry of this run went; a repeated entry replaces its own earlier version.</summary>
    private readonly Dictionary<string, string> _writtenPaths = new(FileNameComparison.Comparer);

    /// <summary>Creates the folder <paramref name="entryPath" /> (and its parents) if it is missing.</summary>
    public void CreateFolder(string entryPath)
    {
        Directory.CreateDirectory(ArchivePaths.ResolveInside(destination, entryPath));
    }

    /// <summary>
    ///     Writes one file with <paramref name="writeContent" /> and gives it the date <paramref name="modified" />.
    ///     Returns false, without calling <paramref name="writeContent" />, when an existing file is to be kept.
    /// </summary>
    public bool WriteFile(string entryPath, DateTimeOffset? modified, Action<Stream> writeContent)
    {
        var requestedPath = ArchivePaths.ResolveInside(destination, entryPath);
        if (ChoosePath(requestedPath) is not { } targetPath) return false;

        Directory.CreateDirectory(Path.GetDirectoryName(targetPath)!);
        var partialPath = FreePath(targetPath + PartialSuffix);
        try
        {
            using (var output = new FileStream(partialPath, FileMode.CreateNew, FileAccess.Write))
                writeContent(output);
            if (modified is { } date) File.SetLastWriteTimeUtc(partialPath, date.UtcDateTime);
            File.Move(partialPath, targetPath, true);
        }
        finally
        {
            File.Delete(partialPath); // does nothing when the file was renamed
        }

        _writtenPaths[requestedPath] = targetPath;
        return true;
    }

    /// <summary>The path to write to, or null to skip the file.</summary>
    private string? ChoosePath(string requestedPath)
    {
        if (_writtenPaths.TryGetValue(requestedPath, out var earlierPath)) return earlierPath;
        if (!Path.Exists(requestedPath)) return requestedPath;
        return existingFiles switch
        {
            ExistingFileAction.Replace => requestedPath,
            ExistingFileAction.Skip => null,
            _ => FreePath(requestedPath)
        };
    }

    private static string FreePath(string path)
    {
        var folder = Path.GetDirectoryName(path)!;
        var name = Path.GetFileNameWithoutExtension(path);
        var extension = Path.GetExtension(path);
        var candidate = path;
        for (var number = FirstDuplicateNumber; Path.Exists(candidate); number++)
            candidate = Path.Combine(folder, $"{name} ({number}){extension}");
        return candidate;
    }
}
