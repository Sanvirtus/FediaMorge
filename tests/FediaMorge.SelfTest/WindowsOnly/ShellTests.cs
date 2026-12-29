// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.SelfTest.Helpers;
using FediaMorge.Shell.Services;

namespace FediaMorge.SelfTest.WindowsOnly;

/// <summary>The commands registered for the Explorer context menu.</summary>
internal static class ShellTests
{
    [SelfTest]
    public static void ExplorerMenuCoversArchives()
    {
        var extensions = ShellIntegrationService.ArchiveExtensions.ToList();
        Check.That(extensions.Contains(".zip") && extensions.Contains(".gz") && extensions.Contains(".tgz"),
            "archive extensions registered");
        Check.That(extensions.All(extension => extension.LastIndexOf('.') == 0), "only extensions Explorer can match");
        Check.Equal("\"C:\\FM.exe\" --extract \"%1\"", ShellIntegrationService.BuildExtractCommand(@"C:\FM.exe"),
            "extract command");
        Check.Equal("\"C:\\FM.exe\" --archive \"%1\"", ShellIntegrationService.BuildCompressCommand(@"C:\FM.exe"),
            "compress command");
    }
}
