// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.FFmpeg.Helpers;

/// <summary>Finds the ffmpeg programs. A missing one is looked for again each time: it may get installed meanwhile.</summary>
public static class FFmpegPrograms
{
    private const string Converter = "ffmpeg";
    private const string Inspector = "ffprobe";

    /// <summary>Programs started from the Finder or a menu do not get the search path of the terminal.</summary>
    private static readonly string[] UsualFolders =
        ["/opt/homebrew/bin", "/usr/local/bin", "/opt/local/bin", "/usr/bin", "/snap/bin"];

    /// <summary>True when both programs are there.</summary>
    public static bool AreInstalled => Find(Converter) is not null && Find(Inspector) is not null;

    /// <summary>The path of ffmpeg.</summary>
    /// <exception cref="FFmpegMissingException">It is not installed.</exception>
    public static string ConverterPath => Find(Converter) ?? throw new FFmpegMissingException();

    /// <summary>The path of ffprobe.</summary>
    /// <exception cref="FFmpegMissingException">It is not installed.</exception>
    public static string InspectorPath => Find(Inspector) ?? throw new FFmpegMissingException();

    private static string? Find(string program)
    {
        var fileName = OperatingSystem.IsWindows() ? program + ".exe" : program;
        var searchPath = Environment.GetEnvironmentVariable("PATH") ?? string.Empty;
        return searchPath.Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries)
            .Where(Path.IsPathFullyQualified) // never a program that happens to lie in the current folder
            .Concat(UsualFolders)
            .Select(folder => Path.Combine(folder, fileName))
            .FirstOrDefault(File.Exists);
    }
}
