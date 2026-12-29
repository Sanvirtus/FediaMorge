// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Runtime.InteropServices;

namespace FediaMorge.Media.Interfaces.Interop;

/// <summary>A list of COM objects (mfobjects.h).</summary>
[ComImport]
[Guid("5BC8A76B-869A-46a3-9B03-FA218A66AEBE")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface IMFCollection
{
    [PreserveSig]
    int GetElementCount(out int elementCount);

    [PreserveSig]
    int GetElement(int index, [MarshalAs(UnmanagedType.IUnknown)] out object element);

    [PreserveSig]
    int AddElement([MarshalAs(UnmanagedType.IUnknown)] object element);

    [PreserveSig]
    int RemoveElement(int index, [MarshalAs(UnmanagedType.IUnknown)] out object element);

    [PreserveSig]
    int InsertElementAt(int index, [MarshalAs(UnmanagedType.IUnknown)] object element);

    [PreserveSig]
    int RemoveAllElements();
}
