// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Runtime.InteropServices;

namespace FediaMorge.Audio.Models;

/// <summary>The start of AudioQueueBuffer of macOS; the fields after these are not used here.</summary>
[StructLayout(LayoutKind.Sequential)]
internal struct AudioQueueBuffer
{
    public uint Capacity;
    public nint Data;
    public uint ByteSize;
}
