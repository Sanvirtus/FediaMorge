// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using FediaMorge.Common.Helpers;

namespace FediaMorge.App.Helpers.Diagnostics;

/// <summary>
///     The troubleshooting log, %LOCALAPPDATA%\FediaMorge\Logs\FediaMorge.log. Errors are always written; the detailed
///     trace of context-menu conversions only with the environment variable <c>FEDIAMORGE_DIAGNOSTICS=1</c>.
///     The log never leaves the PC.
/// </summary>
/// <remarks>Several Fedia Morge processes may log at the same moment, so writes share the file and never throw.</remarks>
public static class DiagnosticLog
{
    private const string TraceVariable = "FEDIAMORGE_DIAGNOSTICS";
    private const string FileName = "FediaMorge.log";
    private const string PreviousFileName = "FediaMorge.previous.log";
    private const long MaximumBytes = 1024 * 1024;
    private const int MaximumAttempts = 5;
    private static readonly bool IsTraceEnabled = Environment.GetEnvironmentVariable(TraceVariable) == "1";

    /// <summary>The folder with the log files.</summary>
    public static string DirectoryPath { get; } = Path.Combine(AppPaths.LocalDataDirectory, "Logs");

    /// <summary>The current log file.</summary>
    public static string FilePath { get; } = Path.Combine(DirectoryPath, FileName);

    /// <summary>Appends a line of the detailed trace (no-op unless enabled).</summary>
    public static void Write(string message)
    {
        if (IsTraceEnabled) Append(message);
    }

    /// <summary>Records an unexpected error with everything needed to find its cause.</summary>
    public static void WriteError(string context, Exception exception)
    {
        Append($"ERROR {context} — {ProductInfo.Version}, {Environment.OSVersion.VersionString}, " +
               $"{RuntimeInformation.ProcessArchitecture}{Environment.NewLine}{exception}");
    }

    private static void Append(string message)
    {
        var line = string.Create(CultureInfo.InvariantCulture,
            $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} [{Environment.ProcessId}/{Environment.CurrentManagedThreadId}] {message}{Environment.NewLine}");
        var bytes = Encoding.UTF8.GetBytes(line);
        for (var attempt = 0; attempt < MaximumAttempts; attempt++)
        {
            try
            {
                Directory.CreateDirectory(DirectoryPath);
                StartNewFileWhenFull();
                using var stream = new FileStream(FilePath, FileMode.Append, FileAccess.Write,
                    FileShare.ReadWrite | FileShare.Delete);
                stream.Write(bytes);
                return;
            }
            catch (IOException)
            {
                Thread.Sleep(attempt + 1); // another process is appending; try again shortly
            }
            catch (UnauthorizedAccessException)
            {
                return; // a locked-down profile: logging must never cause a second error
            }
        }
    }

    /// <summary>Keeps the log small: one full file is kept next to the current one.</summary>
    private static void StartNewFileWhenFull()
    {
        var file = new FileInfo(FilePath);
        if (file.Exists && file.Length > MaximumBytes)
            File.Move(FilePath, Path.Combine(DirectoryPath, PreviousFileName), true);
    }
}
