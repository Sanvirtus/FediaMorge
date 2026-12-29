// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Runtime.InteropServices;

namespace FediaMorge.Media.Interfaces.Interop;

/// <summary>Encodes and muxes samples into a media file (mfreadwrite.h).</summary>
[ComImport]
[Guid("3137f1cd-fe5e-4805-a5d8-fb477448cb3d")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface IMFSinkWriter
{
    [PreserveSig]
    int AddStream(IMFMediaType targetMediaType, out int streamIndex);

    [PreserveSig]
    int SetInputMediaType(int streamIndex, IMFMediaType inputMediaType, IMFAttributes? encodingParameters);

    [PreserveSig]
    int BeginWriting();

    [PreserveSig]
    int WriteSample(int streamIndex, IMFSample sample);

    [PreserveSig]
    int SendStreamTick(int streamIndex, long timestamp);

    [PreserveSig]
    int PlaceMarker(int streamIndex, IntPtr context);

    [PreserveSig]
    int NotifyEndOfSegment(int streamIndex);

    [PreserveSig]
    int Flush(int streamIndex);

    /// <summary>IMFSinkWriter::Finalize (renamed to avoid clashing with <see cref="object.Finalize" />).</summary>
    [PreserveSig]
    int FinalizeWriting();

    [PreserveSig]
    int GetServiceForStream(int streamIndex, in Guid service, in Guid interfaceId, out IntPtr result);

    [PreserveSig]
    int GetStatistics(int streamIndex, IntPtr statistics);
}
