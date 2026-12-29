// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Common.Helpers;

namespace FediaMorge.Desktop.Helpers;

/// <summary>Writes unexpected errors to a file on this computer; nothing is sent anywhere.</summary>
public static class DesktopLog
{
    private const long MaximumBytes = 1024 * 1024;

    /// <summary>Adds <paramref name="exception" /> to the log. Never throws.</summary>
    public static void Write(Exception exception)
    {
        try
        {
            var folder = Path.Combine(AppPaths.LocalDataDirectory, "Logs");
            Directory.CreateDirectory(folder);
            var file = new FileInfo(Path.Combine(folder, "desktop.log"));
            if (file is { Exists: true, Length: > MaximumBytes }) file.Delete();
            File.AppendAllText(file.FullName, $"{DateTime.Now:O} {exception}{Environment.NewLine}");
        }
        catch (Exception failure) when (failure is IOException or UnauthorizedAccessException)
        {
            // A full or read-only disk must not turn a small error into a crash.
        }
    }
}
