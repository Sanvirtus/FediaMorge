// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Common.Helpers;

/// <summary>Well-known per-user folders.</summary>
public static class AppPaths
{
    /// <summary>%APPDATA%\FediaMorge, ~/.config/FediaMorge or ~/Library/Application Support/FediaMorge.</summary>
    public static string RoamingDataDirectory { get; } =
        DataDirectory(Environment.SpecialFolder.ApplicationData);

    /// <summary>Models and caches: %LOCALAPPDATA%\FediaMorge, or its counterpart on Linux and macOS.</summary>
    public static string LocalDataDirectory { get; } =
        DataDirectory(Environment.SpecialFolder.LocalApplicationData);

    /// <summary>Default folder for offline translation models.</summary>
    public static string DefaultModelsDirectory { get; } = Path.Combine(LocalDataDirectory, "Models");

    /// <summary>The FediaMorge folder inside the temporary folder, created on demand.</summary>
    public static string TempDirectory
    {
        get
        {
            var directory = Path.Combine(Path.GetTempPath(), "FediaMorge");
            Directory.CreateDirectory(directory);
            return directory;
        }
    }

    /// <summary>"DoNotVerify" matters on Linux: a missing ~/.config would otherwise give an empty path.</summary>
    private static string DataDirectory(Environment.SpecialFolder folder)
    {
        return Path.Combine(Environment.GetFolderPath(folder, Environment.SpecialFolderOption.DoNotVerify),
            "FediaMorge");
    }
}
