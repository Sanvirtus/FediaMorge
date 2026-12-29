// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Runtime.InteropServices;

namespace FediaMorge.App.Models;

/// <summary>Win32 NOTIFYICONDATAW: describes the notification-area (system tray) icon for Shell_NotifyIcon.</summary>
[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
public struct NotifyIconData
{
    /// <summary>Maximum tooltip length including the terminating zero.</summary>
    public const int TooltipCapacity = 128;

    private const int InfoCapacity = 256;
    private const int InfoTitleCapacity = 64;

    public int StructureSize;
    public nint WindowHandle;
    public uint IconId;
    public uint Flags;
    public uint CallbackMessage;
    public nint IconHandle;

    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = TooltipCapacity)]
    public string Tooltip;

    public uint State;
    public uint StateMask;

    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = InfoCapacity)]
    public string Info;

    public uint TimeoutOrVersion;

    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = InfoTitleCapacity)]
    public string InfoTitle;

    public uint InfoFlags;
    public Guid ItemGuid;
    public nint BalloonIconHandle;
}
