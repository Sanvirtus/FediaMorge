// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Runtime.InteropServices;

namespace FediaMorge.Audio.Models;

/// <summary>WAVEHDR of Windows: one block of samples in the playback queue.</summary>
[StructLayout(LayoutKind.Sequential)]
internal struct WaveHeader
{
    public nint Data;
    public uint BufferLength;
    public uint BytesRecorded;
    public nint User;
    public uint Flags;
    public uint Loops;
    public nint Next;
    public nint Reserved;
}
