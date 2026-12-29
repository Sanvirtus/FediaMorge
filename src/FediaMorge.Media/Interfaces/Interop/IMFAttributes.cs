// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Runtime.InteropServices;

namespace FediaMorge.Media.Interfaces.Interop;

/// <summary>
///     Media Foundation key/value attribute store (mfobjects.h). The method order defines the COM vtable and must
///     never change. Every method returns an HRESULT (PreserveSig) so failures are handled explicitly.
/// </summary>
[ComImport]
[Guid("2cd2d921-c447-44a7-a13c-4adabfc247e3")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface IMFAttributes
{
    [PreserveSig]
    int GetItem(in Guid key, IntPtr value);

    [PreserveSig]
    int GetItemType(in Guid key, out int attributeType);

    [PreserveSig]
    int CompareItem(in Guid key, IntPtr value, [MarshalAs(UnmanagedType.Bool)] out bool isEqual);

    [PreserveSig]
    int Compare(IMFAttributes other, int matchType, [MarshalAs(UnmanagedType.Bool)] out bool isEqual);

    [PreserveSig]
    int GetUINT32(in Guid key, out int value);

    [PreserveSig]
    int GetUINT64(in Guid key, out long value);

    [PreserveSig]
    int GetDouble(in Guid key, out double value);

    [PreserveSig]
    int GetGUID(in Guid key, out Guid value);

    [PreserveSig]
    int GetStringLength(in Guid key, out int length);

    [PreserveSig]
    int GetString(in Guid key, IntPtr buffer, int bufferSize, out int length);

    [PreserveSig]
    int GetAllocatedString(in Guid key, out IntPtr value, out int length);

    [PreserveSig]
    int GetBlobSize(in Guid key, out int blobSize);

    [PreserveSig]
    int GetBlob(in Guid key, [Out] byte[] buffer, int bufferSize, out int blobSize);

    [PreserveSig]
    int GetAllocatedBlob(in Guid key, out IntPtr buffer, out int size);

    [PreserveSig]
    int GetUnknown(in Guid key, in Guid interfaceId, out IntPtr result);

    [PreserveSig]
    int SetItem(in Guid key, IntPtr value);

    [PreserveSig]
    int DeleteItem(in Guid key);

    [PreserveSig]
    int DeleteAllItems();

    [PreserveSig]
    int SetUINT32(in Guid key, int value);

    [PreserveSig]
    int SetUINT64(in Guid key, long value);

    [PreserveSig]
    int SetDouble(in Guid key, double value);

    [PreserveSig]
    int SetGUID(in Guid key, in Guid value);

    [PreserveSig]
    int SetString(in Guid key, [MarshalAs(UnmanagedType.LPWStr)] string value);

    [PreserveSig]
    int SetBlob(in Guid key, byte[] buffer, int bufferSize);

    [PreserveSig]
    int SetUnknown(in Guid key, IntPtr value);

    [PreserveSig]
    int LockStore();

    [PreserveSig]
    int UnlockStore();

    [PreserveSig]
    int GetCount(out int itemCount);

    [PreserveSig]
    int GetItemByIndex(int index, out Guid key, IntPtr value);

    [PreserveSig]
    int CopyAllItems(IMFAttributes destination);
}
