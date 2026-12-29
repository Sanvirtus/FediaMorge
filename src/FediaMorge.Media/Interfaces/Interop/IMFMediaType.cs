// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Runtime.InteropServices;

namespace FediaMorge.Media.Interfaces.Interop;

/// <summary>
///     Describes a media format (mfobjects.h). Classic COM interop requires the inherited
///     <see cref="IMFAttributes" /> methods to be repeated first, in vtable order.
/// </summary>
[ComImport]
[Guid("44ae0fa8-ea31-4109-8d2e-4cae4997c555")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface IMFMediaType : IMFAttributes
{
    [PreserveSig]
    new int GetItem(in Guid key, IntPtr value);

    [PreserveSig]
    new int GetItemType(in Guid key, out int attributeType);

    [PreserveSig]
    new int CompareItem(in Guid key, IntPtr value, [MarshalAs(UnmanagedType.Bool)] out bool isEqual);

    [PreserveSig]
    new int Compare(IMFAttributes other, int matchType, [MarshalAs(UnmanagedType.Bool)] out bool isEqual);

    [PreserveSig]
    new int GetUINT32(in Guid key, out int value);

    [PreserveSig]
    new int GetUINT64(in Guid key, out long value);

    [PreserveSig]
    new int GetDouble(in Guid key, out double value);

    [PreserveSig]
    new int GetGUID(in Guid key, out Guid value);

    [PreserveSig]
    new int GetStringLength(in Guid key, out int length);

    [PreserveSig]
    new int GetString(in Guid key, IntPtr buffer, int bufferSize, out int length);

    [PreserveSig]
    new int GetAllocatedString(in Guid key, out IntPtr value, out int length);

    [PreserveSig]
    new int GetBlobSize(in Guid key, out int blobSize);

    [PreserveSig]
    new int GetBlob(in Guid key, [Out] byte[] buffer, int bufferSize, out int blobSize);

    [PreserveSig]
    new int GetAllocatedBlob(in Guid key, out IntPtr buffer, out int size);

    [PreserveSig]
    new int GetUnknown(in Guid key, in Guid interfaceId, out IntPtr result);

    [PreserveSig]
    new int SetItem(in Guid key, IntPtr value);

    [PreserveSig]
    new int DeleteItem(in Guid key);

    [PreserveSig]
    new int DeleteAllItems();

    [PreserveSig]
    new int SetUINT32(in Guid key, int value);

    [PreserveSig]
    new int SetUINT64(in Guid key, long value);

    [PreserveSig]
    new int SetDouble(in Guid key, double value);

    [PreserveSig]
    new int SetGUID(in Guid key, in Guid value);

    [PreserveSig]
    new int SetString(in Guid key, [MarshalAs(UnmanagedType.LPWStr)] string value);

    [PreserveSig]
    new int SetBlob(in Guid key, byte[] buffer, int bufferSize);

    [PreserveSig]
    new int SetUnknown(in Guid key, IntPtr value);

    [PreserveSig]
    new int LockStore();

    [PreserveSig]
    new int UnlockStore();

    [PreserveSig]
    new int GetCount(out int itemCount);

    [PreserveSig]
    new int GetItemByIndex(int index, out Guid key, IntPtr value);

    [PreserveSig]
    new int CopyAllItems(IMFAttributes destination);

    [PreserveSig]
    int GetMajorType(out Guid majorType);

    [PreserveSig]
    int IsCompressedFormat([MarshalAs(UnmanagedType.Bool)] out bool isCompressed);

    [PreserveSig]
    int IsEqual(IMFMediaType other, out int equalityFlags);

    [PreserveSig]
    int GetRepresentation(Guid representation, out IntPtr representationData);

    [PreserveSig]
    int FreeRepresentation(Guid representation, IntPtr representationData);
}
