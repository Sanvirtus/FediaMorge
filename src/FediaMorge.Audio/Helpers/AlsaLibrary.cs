// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Runtime.InteropServices;

namespace FediaMorge.Audio.Helpers;

/// <summary>The playback functions of ALSA, which also reach PipeWire and PulseAudio through its default device.</summary>
internal static unsafe partial class AlsaLibrary
{
    public const int Playback = 0; // SND_PCM_STREAM_PLAYBACK
    public const int LittleEndian16 = 2; // SND_PCM_FORMAT_S16_LE
    public const int Interleaved = 3; // SND_PCM_ACCESS_RW_INTERLEAVED
    private const string Library = "libasound.so.2";

    [LibraryImport(Library, EntryPoint = "snd_pcm_open", StringMarshalling = StringMarshalling.Utf8)]
    public static partial int Open(out nint device, string name, int stream, int mode);

    [LibraryImport(Library, EntryPoint = "snd_pcm_set_params")]
    public static partial int SetParameters(nint device, int format, int access, uint channels, uint rate,
        int allowResampling, uint latencyMicroseconds);

    [LibraryImport(Library, EntryPoint = "snd_pcm_writei")]
    public static partial nint Write(nint device, short* samples, nuint frames);

    [LibraryImport(Library, EntryPoint = "snd_pcm_recover")]
    public static partial int Recover(nint device, int error, int silent);

    [LibraryImport(Library, EntryPoint = "snd_pcm_drop")]
    public static partial int Drop(nint device);

    [LibraryImport(Library, EntryPoint = "snd_pcm_close")]
    public static partial int Close(nint device);
}
