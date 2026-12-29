// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Diagnostics;
using FediaMorge.Audio.Helpers;

namespace FediaMorge.Audio.Services;

/// <summary>
///     Plays an <see cref="IPcmSource" /> on a thread of its own, with pause, seeking and volume. All members can be
///     called from any thread; the events are raised on the playback thread.
/// </summary>
public sealed class PcmPlayer(Func<int, IPcmDevice> openDevice) : IDisposable
{
    private const double PerceptionExponent = 2; // loudness is heard roughly by the square of the slider
    private readonly Lock _lock = new();
    private readonly ManualResetEventSlim _mayPlay = new(false);
    private CancellationTokenSource? _playback;
    private long _position;
    private long _positionTimestamp;
    private long? _seekTarget;
    private IPcmSource? _source;
    private double _volume = 1;

    /// <summary>True while sound is playing.</summary>
    public bool IsPlaying => _mayPlay.IsSet;

    /// <summary>The volume from 0 to 1.</summary>
    public double Volume
    {
        get => Volatile.Read(ref _volume);
        set => Volatile.Write(ref _volume, Math.Clamp(value, 0, 1));
    }

    /// <summary>The time that is playing.</summary>
    public TimeSpan Position
    {
        get
        {
            lock (_lock)
            {
                return _source is { } source
                    ? TimeSpan.FromSeconds((_seekTarget ?? _position) /
                                           (double)source.SampleRate)
                    : TimeSpan.Zero;
            }
        }
    }

    /// <summary>
    ///     The time that is heard right now, for pictures that belong to the sound. The samples behind
    ///     <see cref="Position" /> still wait in the device, and it moves in steps of a block; both are evened out here.
    /// </summary>
    public TimeSpan HeardPosition
    {
        get
        {
            lock (_lock)
            {
                if (_source is not { } source) return TimeSpan.Zero;
                if (_seekTarget is not null || !IsPlaying) return Position;
                var block = TimeSpan.FromMilliseconds(AudioConstants.BlockMilliseconds);
                var sinceBlock = Stopwatch.GetElapsedTime(_positionTimestamp);
                var delay = block * AudioConstants.QueuedBlocks - (sinceBlock < block ? sinceBlock : block);
                var heard = Position - delay * source.Speed;
                return heard > TimeSpan.Zero ? heard : TimeSpan.Zero;
            }
        }
    }

    /// <inheritdoc />
    public void Dispose()
    {
        Stop();
    }

    /// <summary>Raised when the source was played to its end.</summary>
    public event EventHandler? Finished;

    /// <summary>Raised when the sound output or the source fails; playback has stopped.</summary>
    public event EventHandler<AudioOutputException>? Failed;

    /// <summary>Stops what is playing and plays <paramref name="source" />.</summary>
    /// <param name="source">What to play, from its position.</param>
    /// <param name="isPaused">True to wait for <see cref="Resume" />.</param>
    public void Play(IPcmSource source, bool isPaused = false)
    {
        lock (_lock)
        {
            _playback?.Cancel();
            _playback = new CancellationTokenSource();
            _source = source;
            _position = source.Position;
            _seekTarget = null;
            if (isPaused) _mayPlay.Reset();
            else _mayPlay.Set();
            var token = _playback.Token;
            new Thread(() => Run(source, token)) { IsBackground = true, Name = "Fedia Morge sound" }.Start();
        }
    }

    /// <summary>Pauses; <see cref="Resume" /> continues at the same place.</summary>
    public void Pause()
    {
        _mayPlay.Reset();
    }

    /// <summary>Continues after a pause.</summary>
    public void Resume()
    {
        lock (_lock)
        {
            if (_playback is { IsCancellationRequested: false })
                _mayPlay.Set();
        }
    }

    /// <summary>Continues from <paramref name="time" />.</summary>
    public void Seek(TimeSpan time)
    {
        lock (_lock)
        {
            if (_source is { } source)
                _seekTarget = Math.Clamp((long)(time.TotalSeconds * source.SampleRate), 0, source.TotalFrames);
        }
    }

    /// <summary>Stops the playback and closes the source; <see cref="Play" /> starts another one.</summary>
    public void Stop()
    {
        lock (_lock)
        {
            _playback?.Cancel();
            _mayPlay.Reset();
        }
    }

    private void Run(IPcmSource source, CancellationToken cancellationToken)
    {
        // A source that waits for a slow stream is woken up by closing it.
        using var closing = cancellationToken.Register(() => (source as IDisposable)?.Dispose());
        try
        {
            using var device = openDevice(source.SampleRate);
            PlayToEnd(source, device, cancellationToken);
        }
        catch (OperationCanceledException)
        {
            return; // another song was started, or the program closes
        }
        catch (Exception exception) when (exception is not OutOfMemoryException)
        {
            var failure = exception as AudioOutputException ?? new AudioOutputException(exception.Message, exception);
            if (Stop(cancellationToken)) Failed?.Invoke(this, failure);
            return;
        }

        if (Stop(cancellationToken)) Finished?.Invoke(this, EventArgs.Empty);
    }

    private void PlayToEnd(IPcmSource source, IPcmDevice device, CancellationToken cancellationToken)
    {
        var block = new short[AudioConstants.BlockSamples(source.SampleRate)];
        while (true)
        {
            _mayPlay.Wait(cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();
            ApplySeek(source, cancellationToken);
            var count = source.Read(block);
            if (count == 0) break;
            ApplyVolume(block.AsSpan(0, count), Volume);
            device.Write(block.AsSpan(0, count));
            lock (_lock)
            {
                if (!cancellationToken.IsCancellationRequested)
                {
                    _position = source.Position;
                    _positionTimestamp = Stopwatch.GetTimestamp();
                }
            }
        }

        WaitForQueue(cancellationToken);
    }

    /// <summary>The last blocks are still queued when the source ends; closing the device now would cut them off.</summary>
    private static void WaitForQueue(CancellationToken cancellationToken)
    {
        cancellationToken.WaitHandle.WaitOne(AudioConstants.QueuedBlocks * AudioConstants.BlockMilliseconds);
        cancellationToken.ThrowIfCancellationRequested();
    }

    private void ApplySeek(IPcmSource source, CancellationToken cancellationToken)
    {
        long? target;
        lock (_lock) target = cancellationToken.IsCancellationRequested ? null : _seekTarget;
        if (target is not { } frame) return;
        source.Seek(frame); // may take a moment, so not inside the lock
        lock (_lock)
        {
            if (cancellationToken.IsCancellationRequested) return;
            _position = frame;
            if (_seekTarget == frame) _seekTarget = null;
        }
    }

    /// <summary>Marks this playback as over; false when another one has already taken its place.</summary>
    private bool Stop(CancellationToken cancellationToken)
    {
        lock (_lock)
        {
            if (cancellationToken.IsCancellationRequested) return false;
            _playback?.Cancel();
            _mayPlay.Reset();
            return true;
        }
    }

    private static void ApplyVolume(Span<short> samples, double volume)
    {
        var gain = (float)Math.Pow(volume, PerceptionExponent);
        if (gain >= 1) return;
        for (var index = 0; index < samples.Length; index++) samples[index] = (short)(samples[index] * gain);
    }
}
