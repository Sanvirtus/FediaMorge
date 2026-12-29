// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.IO.Compression;

namespace FediaMorge.Skins.Helpers;

/// <summary>Finds the skin folder inside whatever the user picked: an archive, a folder or a skin.json file.</summary>
internal static class SkinPackage
{
    private const long MaximumUnpackedBytes = 200L * 1024 * 1024; // 200 MB: generous for images and fonts
    private const int MaximumEntries = 2000;
    private static readonly string[] ArchiveExtensions = [".zip", ".fmskin"];

    /// <summary>
    ///     Returns the folder that contains skin.json. Archives are unpacked into <paramref name="scratchDirectory" />
    ///     (which the caller deletes afterwards).
    /// </summary>
    public static string LocateSkinFolder(string path, string scratchDirectory)
    {
        if (Directory.Exists(path)) return FindSkinFolder(path);
        if (string.Equals(Path.GetFileName(path), SkinJson.FileName, StringComparison.OrdinalIgnoreCase))
            return Path.GetDirectoryName(path)!;
        if (!ArchiveExtensions.Contains(Path.GetExtension(path), StringComparer.OrdinalIgnoreCase))
        {
            throw new InvalidDataException(
                "Choose a skin archive (.zip or .fmskin), a skin folder or a skin.json file.");
        }

        Unpack(path, scratchDirectory);
        return FindSkinFolder(scratchDirectory);
    }

    /// <summary>Copies a folder with everything in it.</summary>
    public static void CopyFolder(string source, string target)
    {
        Directory.CreateDirectory(target);
        foreach (var file in Directory.EnumerateFiles(source, "*", SearchOption.AllDirectories))
        {
            var destination = Path.Combine(target, Path.GetRelativePath(source, file));
            Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
            File.Copy(file, destination, true);
        }
    }

    /// <summary>Unpacks an archive after checking it is not a "zip bomb"; .NET refuses entries that escape the folder.</summary>
    private static void Unpack(string archivePath, string targetDirectory)
    {
        using var archive = ZipFile.OpenRead(archivePath);
        if (archive.Entries.Count > MaximumEntries || archive.Entries.Sum(entry => entry.Length) > MaximumUnpackedBytes)
            throw new InvalidDataException("The skin archive is too large.");
        archive.ExtractToDirectory(targetDirectory, true);
    }

    /// <summary>skin.json at the top, or inside the archive's single top-level folder.</summary>
    private static string FindSkinFolder(string folder)
    {
        if (File.Exists(Path.Combine(folder, SkinJson.FileName))) return folder;
        var candidates = Directory.GetDirectories(folder)
            .Where(child => File.Exists(Path.Combine(child, SkinJson.FileName))).ToList();
        return candidates.Count == 1 ? candidates[0] : throw new InvalidDataException("No skin.json was found.");
    }
}
