// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Archives.Helpers;
using Microsoft.Win32;

namespace FediaMorge.Shell.Services;

/// <summary>
///     The archive entries of the Explorer menu: "Open" and "Extract here" on archives, "Add to archive" on every file
///     and folder. Like the rest of the menu they live under the current user's classes in keys prefixed with
///     <c>FediaMorge.</c>, so removing them never touches another program's entries.
/// </summary>
public sealed partial class ShellIntegrationService
{
    internal const string ExtractHereVerb = "FediaMorge.ExtractHere";
    internal const string CompressVerb = "FediaMorge.Compress";

    /// <summary>"Add to archive" goes on all files (<c>*</c>) and on folders.</summary>
    private static readonly string[] CompressShellPaths =
        [@"Software\Classes\*\shell", @"Software\Classes\Directory\shell"];

    /// <summary>
    ///     Archive extensions Explorer can match: a file named "photos.tar.gz" has the extension ".gz", so the
    ///     two-part extensions are covered by their last part.
    /// </summary>
    internal static IEnumerable<string> ArchiveExtensions =>
        ArchiveFormats.Extensions.Where(extension => extension.LastIndexOf('.') == 0);

    /// <summary>Builds the command line Explorer runs for "Extract here".</summary>
    internal static string BuildExtractCommand(string executablePath)
    {
        return $"\"{executablePath}\" --extract \"%1\"";
    }

    /// <summary>Builds the command line Explorer runs for "Add to archive" (once per selected item).</summary>
    internal static string BuildCompressCommand(string executablePath)
    {
        return $"\"{executablePath}\" --archive \"%1\"";
    }

    private static void RegisterArchives(ShellRegistration registration)
    {
        foreach (var extension in registration.ArchiveVerbs ? ArchiveExtensions : [])
        {
            var shellPath = $@"{AssociationsRoot}\{extension}\shell";
            RegisterOpenVerb(shellPath, registration);
            RegisterVerb($@"{shellPath}\{ExtractHereVerb}", registration.ExtractHereLabel, registration.ExecutablePath,
                BuildExtractCommand(registration.ExecutablePath));
        }

        foreach (var shellPath in registration.CompressVerb ? CompressShellPaths : [])
        {
            RegisterVerb($@"{shellPath}\{CompressVerb}", registration.CompressLabel, registration.ExecutablePath,
                BuildCompressCommand(registration.ExecutablePath));
        }
    }

    private static void RegisterVerb(string verbPath, string label, string executablePath, string commandLine)
    {
        using var verb = Registry.CurrentUser.CreateSubKey(verbPath);
        verb.SetValue("MUIVerb", label);
        verb.SetValue("Icon", $"\"{executablePath}\",0");
        verb.SetValue("MultiSelectModel", "Player"); // many selected items still launch (they gather in one window)
        using var command = verb.CreateSubKey("command");
        command.SetValue(string.Empty, commandLine);
    }

    /// <summary>Every "shell" key FediaMorge may write verbs into.</summary>
    private static IEnumerable<string> AllShellPaths()
    {
        return AllExtensions().Concat(ArchiveExtensions).Distinct(StringComparer.OrdinalIgnoreCase)
            .Select(extension => $@"{AssociationsRoot}\{extension}\shell")
            .Concat(CompressShellPaths);
    }
}
