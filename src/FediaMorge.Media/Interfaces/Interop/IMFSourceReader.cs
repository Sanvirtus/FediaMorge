// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Runtime.InteropServices;

namespace FediaMorge.Media.Interfaces.Interop;

/// <summary>Demuxes and decodes a media file sample by sample (mfreadwrite.h).</summary>
[ComImport]
[Guid("70ae66f2-c809-4e4f-8915-bdcb406b7993")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface IMFSourceReader
{
    [PreserveSig]
    int GetStreamSelection(int streamIndex, [MarshalAs(UnmanagedType.Bool)] out bool isSelected);

    [PreserveSig]
    int SetStreamSelection(int streamIndex, [MarshalAs(UnmanagedType.Bool)] bool isSelected);

    [PreserveSig]
    int GetNativeMediaType(int streamIndex, int mediaTypeIndex, out IMFMediaType mediaType);

    [PreserveSig]
    int GetCurrentMediaType(int streamIndex, out IMFMediaType mediaType);

    [PreserveSig]
    int SetCurrentMediaType(int streamIndex, IntPtr reserved, IMFMediaType mediaType);

    [PreserveSig]
    int SetCurrentPosition(in Guid timeFormat, IntPtr position);

    [PreserveSig]
    int ReadSample(int streamIndex, int controlFlags, out int actualStreamIndex, out int streamFlags,
        out long timestamp, out IMFSample? sample);

    [PreserveSig]
    int Flush(int streamIndex);

    [PreserveSig]
    int GetServiceForStream(int streamIndex, in Guid service, in Guid interfaceId, out IntPtr result);

    [PreserveSig]
    int GetPresentationAttribute(int streamIndex, in Guid attribute, IntPtr propertyVariant);
}
