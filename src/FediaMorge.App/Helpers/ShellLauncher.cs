// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Diagnostics;

namespace FediaMorge.App.Helpers;

/// <summary>Opens files and folders with Windows Explorer.</summary>
public static class ShellLauncher
{
    /// <summary>Opens a file with its default application.</summary>
    public static void OpenFile(string path)
    {
        if (File.Exists(path)) Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });
    }

    /// <summary>Opens Explorer with the file selected.</summary>
    public static void RevealInExplorer(string path)
    {
        if (File.Exists(path))
            Process.Start(new ProcessStartInfo("explorer.exe") { ArgumentList = { $"/select,{path}" } });
        else if (Directory.Exists(path))
            Process.Start(new ProcessStartInfo("explorer.exe") { ArgumentList = { path } });
    }

    /// <summary>Opens a web page in the default browser.</summary>
    public static void OpenWebPage(Uri address)
    {
        if (address.Scheme is "https" or "http")
            Process.Start(new ProcessStartInfo(address.AbsoluteUri) { UseShellExecute = true });
    }
}
