// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Runtime.InteropServices;

namespace FediaMorge.Audio.Helpers;

/// <summary>The waveOut functions of winmm.dll.</summary>
internal static unsafe partial class WindowsMultimedia
{
    public const uint DefaultDevice = uint.MaxValue; // WAVE_MAPPER
    public const uint EventCallback = 0x00050000; // CALLBACK_EVENT
    public const ushort PcmFormat = 1; // WAVE_FORMAT_PCM
    public const uint HeaderDone = 1; // WHDR_DONE
    private const string Library = "winmm.dll";

    [LibraryImport(Library, EntryPoint = "waveOutOpen")]
    public static partial uint Open(out nint device, uint deviceId, in WaveFormat format, nint callback, nint instance,
        uint flags);

    [LibraryImport(Library, EntryPoint = "waveOutPrepareHeader")]
    public static partial uint PrepareHeader(nint device, WaveHeader* header, uint headerSize);

    [LibraryImport(Library, EntryPoint = "waveOutUnprepareHeader")]
    public static partial uint UnprepareHeader(nint device, WaveHeader* header, uint headerSize);

    [LibraryImport(Library, EntryPoint = "waveOutWrite")]
    public static partial uint Write(nint device, WaveHeader* header, uint headerSize);

    [LibraryImport(Library, EntryPoint = "waveOutReset")]
    public static partial uint Reset(nint device);

    [LibraryImport(Library, EntryPoint = "waveOutClose")]
    public static partial uint Close(nint device);
}
