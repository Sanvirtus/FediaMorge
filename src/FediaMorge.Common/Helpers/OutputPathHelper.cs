// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Common.Helpers;

/// <summary>Builds output file names for conversions.</summary>
public static class OutputPathHelper
{
    private const string ConvertedSuffix = "_converted";
    private const int FirstDuplicateNumber = 2;

    /// <summary>
    ///     Returns "<c>folder/name_converted.ext</c>" next to <paramref name="inputPath" />, adding " (2)", " (3)", …
    ///     when that file already exists so nothing is ever overwritten.
    /// </summary>
    public static string GetConvertedPath(string inputPath, string extension)
    {
        var directory = Path.GetDirectoryName(Path.GetFullPath(inputPath))!;
        var baseName = Path.GetFileNameWithoutExtension(inputPath) + ConvertedSuffix;
        var normalizedExtension = extension.StartsWith('.') ? extension : "." + extension;

        var candidate = Path.Combine(directory, baseName + normalizedExtension);
        for (var duplicateNumber = FirstDuplicateNumber; File.Exists(candidate); duplicateNumber++)
            candidate = Path.Combine(directory, $"{baseName} ({duplicateNumber}){normalizedExtension}");

        return candidate;
    }

    /// <summary>
    ///     Returns "<c>video.&lt;suffix&gt;.srt</c>" for side-car subtitles of <paramref name="videoPath" />,
    ///     de-duplicated like <see cref="GetConvertedPath" />.
    /// </summary>
    public static string GetSideCarPath(string videoPath, string suffix, string extension = ".srt")
    {
        var directory = Path.GetDirectoryName(Path.GetFullPath(videoPath))!;
        var baseName = Path.GetFileNameWithoutExtension(videoPath);
        var invalidCharacters = Path.GetInvalidFileNameChars();
        var safeSuffix =
            string.Concat(suffix.Select(character => invalidCharacters.Contains(character) ? '_' : character));

        var candidate = Path.Combine(directory, $"{baseName}.{safeSuffix}{extension}");
        for (var duplicateNumber = FirstDuplicateNumber; File.Exists(candidate); duplicateNumber++)
            candidate = Path.Combine(directory, $"{baseName}.{safeSuffix}.{duplicateNumber}{extension}");

        return candidate;
    }

    /// <summary>
    ///     A hidden temporary path in the same folder as <paramref name="finalPath" /> (so the final move is atomic)
    ///     that keeps the real extension, because Media Foundation picks the container from it.
    /// </summary>
    public static string GetTemporarySibling(string finalPath)
    {
        var directory = Path.GetDirectoryName(finalPath)!;
        var uniqueName =
            $".{Path.GetFileNameWithoutExtension(finalPath)}.{Guid.NewGuid():N}.partial{Path.GetExtension(finalPath)}";
        return Path.Combine(directory, uniqueName);
    }

    /// <summary>Deletes a file, ignoring I/O and permission errors.</summary>
    public static void TryDelete(string? path)
    {
        if (path is null) return;
        try
        {
            File.Delete(path);
        }
        catch (IOException)
        {
        }
        catch (UnauthorizedAccessException)
        {
        }
    }
}
