// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Runtime.InteropServices;
using FediaMorge.App.Enums;
using FediaMorge.App.Models;

namespace FediaMorge.App.Helpers;

/// <summary>Parses FediaMorge's command line.</summary>
public static partial class LaunchOptionsParser
{
    private const string ConvertSwitch = "--convert";
    private const string ExecutableExtension = ".exe";
    private const string TargetSwitch = "--to";
    private const string ExtractSwitch = "--extract";
    private const string ArchiveSwitch = "--archive";
    private const string RegisterSwitch = "--register-shell";
    private const string UnregisterSwitch = "--unregister-shell";

    /// <summary>Parses already-split arguments.</summary>
    public static LaunchOptions Parse(IReadOnlyList<string> arguments)
    {
        if (Contains(arguments, RegisterSwitch)) return new LaunchOptions(LaunchMode.RegisterShell, null, null);
        if (Contains(arguments, UnregisterSwitch)) return new LaunchOptions(LaunchMode.UnregisterShell, null, null);

        if (ValueAfter(arguments, ExtractSwitch) is { } archive)
            return new LaunchOptions(LaunchMode.ExtractArchive, archive, null);
        if (ValueAfter(arguments, ArchiveSwitch) is { } source)
            return new LaunchOptions(LaunchMode.CreateArchive, source, null);

        var convertFile = ValueAfter(arguments, ConvertSwitch);
        var formatId = ValueAfter(arguments, TargetSwitch);
        if (convertFile is not null && formatId is not null)
            return new LaunchOptions(LaunchMode.BackgroundConversion, convertFile, formatId);

        // Any other non-switch argument that is an existing file is opened in the viewer. Redirected activations
        // repeat the program path first; that file exists too, so programs (.exe) are skipped.
        var fileToOpen = arguments.FirstOrDefault(argument =>
            !argument.StartsWith('-') && !argument.EndsWith(ExecutableExtension, StringComparison.OrdinalIgnoreCase) &&
            File.Exists(argument));
        return new LaunchOptions(LaunchMode.Interactive, fileToOpen, null);
    }

    /// <summary>
    ///     Parses a raw command line (as delivered by redirected activations) using the same rules as Windows itself
    ///     (CommandLineToArgvW). The executable path, if present, is skipped.
    /// </summary>
    public static LaunchOptions Parse(string commandLine)
    {
        return Parse(SplitCommandLine(commandLine));
    }

    private static bool Contains(IReadOnlyList<string> arguments, string switchName)
    {
        return arguments.Any(argument => string.Equals(argument, switchName, StringComparison.OrdinalIgnoreCase));
    }

    private static string? ValueAfter(IReadOnlyList<string> arguments, string switchName)
    {
        for (var position = 0; position + 1 < arguments.Count; position++)
        {
            if (string.Equals(arguments[position], switchName, StringComparison.OrdinalIgnoreCase))
                return arguments[position + 1];
        }

        return null;
    }

    private static string[] SplitCommandLine(string commandLine)
    {
        if (string.IsNullOrWhiteSpace(commandLine)) return [];
        var argumentArray = CommandLineToArgvW(commandLine, out var count);
        if (argumentArray == IntPtr.Zero) return [];
        try
        {
            return Enumerable.Range(0, count)
                .Select(index => Marshal.PtrToStringUni(Marshal.ReadIntPtr(argumentArray, index * IntPtr.Size)) ??
                                 string.Empty)
                .ToArray();
        }
        finally
        {
            LocalFree(argumentArray);
        }
    }

    [LibraryImport("shell32.dll", StringMarshalling = StringMarshalling.Utf16)]
    private static partial IntPtr CommandLineToArgvW(string commandLine, out int argumentCount);

    [LibraryImport("kernel32.dll")]
    private static partial IntPtr LocalFree(IntPtr memory);
}
