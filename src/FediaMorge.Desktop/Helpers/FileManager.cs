// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Diagnostics;

namespace FediaMorge.Desktop.Helpers;

/// <summary>Opens files, folders and web pages with the programs the system has for them.</summary>
public static class FileManager
{
    /// <summary>Opens a file, a folder or a web address.</summary>
    public static void Open(string target)
    {
        if (OperatingSystem.IsWindows()) Process.Start(new ProcessStartInfo(target) { UseShellExecute = true });
        else Start(OperatingSystem.IsMacOS() ? "open" : "xdg-open", target);
    }

    /// <summary>Shows a file selected in its folder; on Linux, where no common way exists, just the folder.</summary>
    public static void Reveal(string path)
    {
        if (OperatingSystem.IsWindows()) Start("explorer.exe", $"/select,{path}");
        else if (OperatingSystem.IsMacOS()) Start("open", "-R", path);
        else if (Path.GetDirectoryName(path) is { } folder) Open(folder);
    }

    private static void Start(string program, params string[] arguments)
    {
        Process.Start(new ProcessStartInfo(program, arguments));
    }
}
