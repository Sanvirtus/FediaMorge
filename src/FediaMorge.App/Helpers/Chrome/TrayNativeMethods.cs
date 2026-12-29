// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Runtime.InteropServices;
using FediaMorge.App.Models;

namespace FediaMorge.App.Helpers.Chrome;

/// <summary>The Win32 functions behind the notification-area icon and its context menu.</summary>
internal static class TrayNativeMethods
{
    // Shell_NotifyIcon messages and flags.
    public const uint AddIcon = 0x0;
    public const uint ModifyIcon = 0x1;
    public const uint DeleteIcon = 0x2;
    public const uint MessageFlag = 0x1;
    public const uint IconFlag = 0x2;
    public const uint TooltipFlag = 0x4;

    // Window messages.
    public const uint NullMessage = 0x0000;
    public const uint ContextMenuMessage = 0x007B;
    public const uint LeftButtonUpMessage = 0x0202;
    public const uint RightButtonUpMessage = 0x0205;
    public const uint ApplicationMessage = 0x8000; // WM_APP: the first message number free for applications

    // Menus.
    public const uint StringItem = 0x0000;
    public const uint SeparatorItem = 0x0800;
    public const uint ReturnCommand = 0x0100; // TPM_RETURNCMD: return the chosen id instead of posting WM_COMMAND
    public const uint RightButtonTracking = 0x0002;

    // Icons.
    public const uint IconImage = 1;
    public const uint LoadFromFile = 0x0010;
    public const int SmallIconWidthMetric = 49; // SM_CXSMICON
    public const int SmallIconHeightMetric = 50; // SM_CYSMICON

    [DllImport("shell32.dll", CharSet = CharSet.Unicode, EntryPoint = "Shell_NotifyIconW")]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static extern bool ShellNotifyIcon(uint message, ref NotifyIconData data);

    [DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "LoadImageW")]
    public static extern nint LoadImage(nint instance, string name, uint type, int width, int height, uint flags);

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static extern bool DestroyIcon(nint iconHandle);

    [DllImport("user32.dll")]
    public static extern int GetSystemMetrics(int index);

    [DllImport("user32.dll")]
    public static extern nint CreatePopupMenu();

    [DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "AppendMenuW")]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static extern bool AppendMenu(nint menu, uint flags, nuint itemId, string? text);

    [DllImport("user32.dll")]
    public static extern int TrackPopupMenuEx(nint menu, uint flags, int horizontal, int vertical, nint windowHandle,
        nint parameters);

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static extern bool DestroyMenu(nint menu);

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static extern bool SetForegroundWindow(nint windowHandle);

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static extern bool PostMessage(nint windowHandle, uint message, nint wordParameter, nint longParameter);

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static extern bool GetCursorPos(out NativePoint point);

    [DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "RegisterWindowMessageW")]
    public static extern uint RegisterWindowMessage(string name);

    [DllImport("comctl32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static extern bool SetWindowSubclass(nint windowHandle, WindowSubclassProcedure procedure, nuint subclassId,
        nuint referenceData);

    [DllImport("comctl32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static extern bool RemoveWindowSubclass(nint windowHandle, WindowSubclassProcedure procedure,
        nuint subclassId);

    [DllImport("comctl32.dll")]
    public static extern nint DefSubclassProc(nint windowHandle, uint message, nint wordParameter, nint longParameter);
}
