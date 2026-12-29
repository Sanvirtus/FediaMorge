// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Collections.Concurrent;
using System.Runtime.InteropServices;
using FediaMorge.Audio.Helpers;

namespace FediaMorge.Audio.Services;

/// <summary>Plays through an audio queue; the system hands each block back once it was heard.</summary>
internal sealed unsafe class MacPcmDevice : IPcmDevice
{
    private const int WaitMilliseconds = 2000; // far longer than a block lasts: the device is gone
    private readonly int _blockSamples;
    private readonly BlockingCollection<nint> _freeBuffers = [];
    private readonly nint _queue;
    private GCHandle _self;

    public MacPcmDevice(int sampleRate)
    {
        var format = new AudioStreamDescription
        {
            SampleRate = sampleRate, FormatId = AudioToolbox.LinearPcm,
            FormatFlags = AudioToolbox.SignedInteger | AudioToolbox.Packed, FramesPerPacket = 1,
            BytesPerPacket = AudioConstants.BytesPerFrame, BytesPerFrame = AudioConstants.BytesPerFrame,
            ChannelsPerFrame = AudioConstants.Channels, BitsPerChannel = AudioConstants.BitsPerSample
        };
        _self = GCHandle.Alloc(this);
        var error = AudioToolbox.NewOutput(format, &OnBufferPlayed, GCHandle.ToIntPtr(_self), 0, 0, 0, out _queue);
        if (error != 0)
        {
            _self.Free();
            throw new AudioOutputException($"macOS has no sound output (error {error}).");
        }

        _blockSamples = AudioConstants.BlockSamples(sampleRate);
        try
        {
            for (var block = 0; block < AudioConstants.QueuedBlocks; block++)
            {
                Check(AudioToolbox.AllocateBuffer(_queue, (uint)(_blockSamples * sizeof(short)), out var buffer));
                _freeBuffers.Add((nint)buffer);
            }

            Check(AudioToolbox.Start(_queue, 0));
        }
        catch (AudioOutputException)
        {
            Dispose();
            throw;
        }
    }

    /// <inheritdoc />
    public void Write(ReadOnlySpan<short> samples)
    {
        while (!samples.IsEmpty)
        {
            if (!_freeBuffers.TryTake(out var pointer, WaitMilliseconds))
                throw new AudioOutputException("The sound output stopped responding.");
            var buffer = (AudioQueueBuffer*)pointer;
            var count = Math.Min(samples.Length, _blockSamples);
            samples[..count].CopyTo(new Span<short>((void*)buffer->Data, _blockSamples));
            buffer->ByteSize = (uint)(count * sizeof(short));
            Check(AudioToolbox.EnqueueBuffer(_queue, buffer, 0, 0));
            samples = samples[count..];
        }
    }

    /// <inheritdoc />
    public void Dispose()
    {
        if (!_self.IsAllocated) return;
        AudioToolbox.DisposeQueue(_queue, 1); // immediately: no callback comes after this returns
        _self.Free();
        _freeBuffers.Dispose();
    }

    [UnmanagedCallersOnly]
    private static void OnBufferPlayed(nint userData, nint queue, AudioQueueBuffer* buffer)
    {
        if (GCHandle.FromIntPtr(userData).Target is MacPcmDevice device) device._freeBuffers.Add((nint)buffer);
    }

    private static void Check(int error)
    {
        if (error != 0) throw new AudioOutputException($"The sound output failed (error {error}).");
    }
}
