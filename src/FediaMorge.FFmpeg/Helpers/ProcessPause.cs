// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Runtime.InteropServices;

namespace FediaMorge.FFmpeg.Helpers;

/// <summary>Freezes another process and lets it continue, with the signals macOS and Linux have for this.</summary>
internal static partial class ProcessPause
{
    private const int LinuxStop = 19; // SIGSTOP
    private const int LinuxContinue = 18; // SIGCONT
    private const int MacStop = 17;
    private const int MacContinue = 19;

    /// <summary>False on Windows, which has no such signal.</summary>
    public static bool IsSupported => !OperatingSystem.IsWindows();

    /// <summary>Freezes the process or lets it continue.</summary>
    public static void Set(int processId, bool isPaused)
    {
        if (!IsSupported) return;
        var signal = OperatingSystem.IsMacOS()
            ? isPaused ? MacStop : MacContinue
            : isPaused
                ? LinuxStop
                : LinuxContinue;
        _ = Kill(processId, signal); // fails only when the process has just ended
    }

    [LibraryImport("libc", EntryPoint = "kill")]
    private static partial int Kill(int processId, int signal);
}
