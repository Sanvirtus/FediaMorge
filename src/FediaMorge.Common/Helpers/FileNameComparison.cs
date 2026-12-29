// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Common.Helpers;

/// <summary>
///     How this system compares file names: "A.txt" and "a.txt" are one file on Windows and macOS, but two on Linux.
/// </summary>
public static class FileNameComparison
{
    private static readonly bool IgnoresCase = OperatingSystem.IsWindows() || OperatingSystem.IsMacOS();

    /// <summary>For comparing two paths.</summary>
    public static StringComparison Comparison { get; } =
        IgnoresCase ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;

    /// <summary>For sets and dictionaries of paths.</summary>
    public static StringComparer Comparer { get; } =
        IgnoresCase ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal;
}
