// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Runtime.InteropServices;

namespace FediaMorge.App.Interfaces.Interop;

/// <summary>
///     The Windows taskbar button API (shobjidl.h). Only the methods up to SetProgressState are used, but every
///     earlier method must be declared because the order defines the COM vtable.
/// </summary>
[ComImport]
[Guid("ea1afb91-9e28-4b86-90e9-9e9f8a5eefaf")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface ITaskbarList3
{
    // ITaskbarList
    [PreserveSig]
    int HrInit();

    [PreserveSig]
    int AddTab(nint windowHandle);

    [PreserveSig]
    int DeleteTab(nint windowHandle);

    [PreserveSig]
    int ActivateTab(nint windowHandle);

    [PreserveSig]
    int SetActiveAlt(nint windowHandle);

    // ITaskbarList2
    [PreserveSig]
    int MarkFullscreenWindow(nint windowHandle, [MarshalAs(UnmanagedType.Bool)] bool isFullscreen);

    // ITaskbarList3
    [PreserveSig]
    int SetProgressValue(nint windowHandle, ulong completed, ulong total);

    [PreserveSig]
    int SetProgressState(nint windowHandle, int state);
}
