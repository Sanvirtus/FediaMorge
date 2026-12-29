// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Runtime.InteropServices;
using FediaMorge.Audio.Helpers;

namespace FediaMorge.Audio.Services;

/// <summary>Plays through waveOut, which every Windows version has.</summary>
internal sealed unsafe class WindowsPcmDevice : IPcmDevice
{
    private const int WaitMilliseconds = 2000; // far longer than a block lasts: the device is gone
    private readonly AutoResetEvent _blockPlayed = new(false);
    private readonly int _blockSamples;
    private readonly nint _device;
    private readonly WaveHeader* _headers;
    private readonly short* _samples;
    private bool _isDisposed;
    private int _nextBlock;

    public WindowsPcmDevice(int sampleRate)
    {
        var format = new WaveFormat
        {
            FormatTag = WindowsMultimedia.PcmFormat, Channels = AudioConstants.Channels,
            SamplesPerSecond = (uint)sampleRate, BitsPerSample = AudioConstants.BitsPerSample,
            BlockAlign = AudioConstants.BytesPerFrame,
            AverageBytesPerSecond = (uint)(sampleRate * AudioConstants.BytesPerFrame)
        };
        var error = WindowsMultimedia.Open(out _device, WindowsMultimedia.DefaultDevice, format,
            _blockPlayed.SafeWaitHandle.DangerousGetHandle(), 0, WindowsMultimedia.EventCallback);
        if (error != 0) throw new AudioOutputException($"Windows has no sound output (error {error}).");

        _blockSamples = AudioConstants.BlockSamples(sampleRate);
        _samples = (short*)NativeMemory.AllocZeroed((nuint)(_blockSamples * AudioConstants.QueuedBlocks),
            sizeof(short));
        _headers = (WaveHeader*)NativeMemory.AllocZeroed(AudioConstants.QueuedBlocks, (nuint)sizeof(WaveHeader));
        for (var block = 0; block < AudioConstants.QueuedBlocks; block++)
        {
            _headers[block].Data = (nint)(_samples + block * _blockSamples);
            _headers[block].BufferLength = (uint)(_blockSamples * sizeof(short));
            Check(WindowsMultimedia.PrepareHeader(_device, _headers + block, (uint)sizeof(WaveHeader)));
            _headers[block].Flags |= WindowsMultimedia.HeaderDone; // free to use
        }
    }

    /// <inheritdoc />
    public void Write(ReadOnlySpan<short> samples)
    {
        while (!samples.IsEmpty)
        {
            var header = _headers + _nextBlock;
            while ((Volatile.Read(ref header->Flags) & WindowsMultimedia.HeaderDone) == 0)
            {
                if (!_blockPlayed.WaitOne(WaitMilliseconds))
                    throw new AudioOutputException("The sound output stopped responding.");
            }

            var count = Math.Min(samples.Length, _blockSamples);
            samples[..count].CopyTo(new Span<short>((void*)header->Data, _blockSamples));
            header->BufferLength = (uint)(count * sizeof(short));
            header->Flags &= ~WindowsMultimedia.HeaderDone;
            Check(WindowsMultimedia.Write(_device, header, (uint)sizeof(WaveHeader)));
            samples = samples[count..];
            _nextBlock = (_nextBlock + 1) % AudioConstants.QueuedBlocks;
        }
    }

    /// <inheritdoc />
    public void Dispose()
    {
        if (_isDisposed) return;
        _isDisposed = true;
        WindowsMultimedia.Reset(_device);
        for (var block = 0; block < AudioConstants.QueuedBlocks; block++)
            WindowsMultimedia.UnprepareHeader(_device, _headers + block, (uint)sizeof(WaveHeader));
        WindowsMultimedia.Close(_device);
        NativeMemory.Free(_headers);
        NativeMemory.Free(_samples);
        _blockPlayed.Dispose();
    }

    private static void Check(uint error)
    {
        if (error != 0) throw new AudioOutputException($"The sound output failed (error {error}).");
    }
}
