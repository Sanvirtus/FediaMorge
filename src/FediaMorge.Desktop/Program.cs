// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using Avalonia;
using FediaMorge.Desktop.Helpers;

namespace FediaMorge.Desktop;

/// <summary>Entry point. The first argument may be an archive to open.</summary>
internal static class Program
{
    [STAThread]
    public static int Main(string[] arguments)
    {
        try
        {
            return BuildAvaloniaApp().StartWithClassicDesktopLifetime(arguments);
        }
        catch (Exception exception)
        {
            DesktopLog.Write(exception);
            throw;
        }
    }

    /// <summary>Also used by the designers of IDEs.</summary>
    public static AppBuilder BuildAvaloniaApp()
    {
        return AppBuilder.Configure<App>().UsePlatformDetect();
    }
}
