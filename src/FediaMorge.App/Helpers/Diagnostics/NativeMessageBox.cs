// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Runtime.InteropServices;

namespace FediaMorge.App.Helpers.Diagnostics;

/// <summary>A plain Windows message box: it works even when no window, or no working XAML, is left.</summary>
internal static class NativeMessageBox
{
    private const uint ErrorIcon = 0x10; // MB_ICONERROR
    private const uint SetForeground = 0x10000; // MB_SETFOREGROUND

    /// <summary>Shows an error and waits until it is closed.</summary>
    public static void ShowError(string message, string title)
    {
        _ = MessageBox(0, message, title, ErrorIcon | SetForeground);
    }

    [DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "MessageBoxW")]
    private static extern int MessageBox(nint owner, string text, string caption, uint type);
}
