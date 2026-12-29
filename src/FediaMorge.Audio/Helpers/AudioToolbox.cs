// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Runtime.InteropServices;

namespace FediaMorge.Audio.Helpers;

/// <summary>The audio queue functions of macOS.</summary>
internal static unsafe partial class AudioToolbox
{
    public const uint LinearPcm = 0x6C70636D; // 'lpcm'
    public const uint SignedInteger = 1 << 2; // kAudioFormatFlagIsSignedInteger
    public const uint Packed = 1 << 3; // kAudioFormatFlagIsPacked
    private const string Library = "/System/Library/Frameworks/AudioToolbox.framework/AudioToolbox";

    [LibraryImport(Library, EntryPoint = "AudioQueueNewOutput")]
    public static partial int NewOutput(in AudioStreamDescription format,
        delegate* unmanaged<nint, nint, AudioQueueBuffer*, void> callback, nint userData, nint runLoop,
        nint runLoopMode, uint flags, out nint queue);

    [LibraryImport(Library, EntryPoint = "AudioQueueAllocateBuffer")]
    public static partial int AllocateBuffer(nint queue, uint byteSize, out AudioQueueBuffer* buffer);

    [LibraryImport(Library, EntryPoint = "AudioQueueEnqueueBuffer")]
    public static partial int EnqueueBuffer(nint queue, AudioQueueBuffer* buffer, uint packetCount, nint packets);

    [LibraryImport(Library, EntryPoint = "AudioQueueStart")]
    public static partial int Start(nint queue, nint startTime);

    [LibraryImport(Library, EntryPoint = "AudioQueueDispose")]
    public static partial int DisposeQueue(nint queue, byte immediately);
}
