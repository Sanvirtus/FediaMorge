// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.SelfTest.Helpers;

/// <summary>A per-run scratch folder for generated test files.</summary>
internal static class TestFiles
{
    private static readonly Lazy<string> Root = new(() =>
    {
        var directory = Path.Combine(Path.GetTempPath(), "FediaMorge.SelfTest",
            DateTime.Now.ToString("yyyyMMdd-HHmmss"));
        Directory.CreateDirectory(directory);
        return directory;
    });

    /// <summary>The scratch folder for this run.</summary>
    public static string ScratchDirectory => Root.Value;

    /// <summary>A file name inside the scratch folder.</summary>
    public static string PathFor(string fileName)
    {
        return Path.Combine(Root.Value, fileName);
    }
}
