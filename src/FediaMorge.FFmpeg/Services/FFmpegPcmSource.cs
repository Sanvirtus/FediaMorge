// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Runtime.InteropServices;

namespace FediaMorge.FFmpeg.Services;

/// <summary>
///     The sound of a file or a web stream, decoded by ffmpeg while it plays. Seeking starts ffmpeg again at that
///     place. Disposing also wakes up a thread that waits for a slow stream.
/// </summary>
public sealed class FFmpegPcmSource : IPcmSource, IDisposable
{
    private const double LargestTempoStep = 2; // one "atempo" filter of older versions does not go further
    private readonly TimeSpan? _duration;
    private readonly string _location;
    private readonly Lock _lock = new();
    private readonly bool _padsToEnd;
    private readonly int? _trackIndex;
    private bool _hasSound;
    private bool _isDisposed;
    private double _position;
    private FFmpegProcess? _process;

    /// <summary>Prepares the source; ffmpeg starts with the first read.</summary>
    /// <param name="location">A file path or a web address.</param>
    /// <param name="duration">The length, or null for a live stream.</param>
    /// <param name="trackIndex">The stream to play, or null for the usual one.</param>
    /// <param name="speed">How fast to play; the pitch stays the same.</param>
    /// <param name="padsToEnd">Adds silence when the sound ends before <paramref name="duration" />.</param>
    public FFmpegPcmSource(string location, TimeSpan? duration, int? trackIndex = null, double speed = 1,
        bool padsToEnd = false)
    {
        _location = location;
        _duration = duration;
        _trackIndex = trackIndex;
        _padsToEnd = padsToEnd && duration is not null;
        Speed = speed;
    }

    /// <inheritdoc />
    public void Dispose()
    {
        lock (_lock)
        {
            _isDisposed = true;
            _process?.Dispose();
            _process = null;
        }
    }

    /// <inheritdoc />
    public double Speed { get; }

    /// <inheritdoc />
    public int SampleRate => 48000;

    /// <inheritdoc />
    public long TotalFrames => _duration is { } duration ? (long)(duration.TotalSeconds * SampleRate) : long.MaxValue;

    /// <inheritdoc />
    public long Position => (long)_position;

    /// <inheritdoc />
    public int Read(Span<short> samples)
    {
        if (CurrentProcess() is not { } process) return 0;
        var bytes = MemoryMarshal.AsBytes(samples);
        var count = process.Output.ReadAtLeast(bytes, bytes.Length, false) / AudioConstants.BytesPerFrame *
                    AudioConstants.BytesPerFrame;
        if (count == 0)
        {
            ThrowIfFailed(process);
            return 0;
        }

        _hasSound = true;
        _position += count / AudioConstants.BytesPerFrame * Speed;
        return count / sizeof(short);
    }

    /// <inheritdoc />
    public void Seek(long frame)
    {
        lock (_lock)
        {
            _process?.Dispose();
            _process = null;
            _position = frame;
        }
    }

    private FFmpegProcess? CurrentProcess()
    {
        lock (_lock)
        {
            if (_isDisposed || _position >= TotalFrames) return null;
            return _process ??= FFmpegProcess.Start(FFmpegPrograms.ConverterPath, Arguments());
        }
    }

    private void ThrowIfFailed(FFmpegProcess process)
    {
        lock (_lock)
        {
            if (!_isDisposed && !_hasSound && process.HasFailed())
                throw new IOException(process.ErrorText);
        }
    }

    private string[] Arguments()
    {
        var start = TimeSpan.FromSeconds(_position / SampleRate);
        var map = _trackIndex is { } index ? $"0:{index}" : "0:a:0";
        string[] limit = _padsToEnd ? ["-t", InputArguments.Seconds((_duration!.Value - start) / Speed)] : [];
        return
        [
            .. InputArguments.Common, .. InputArguments.For(_location, start), "-map", map, "-af", Filters(), .. limit,
            "-ac", $"{AudioConstants.Channels}", "-ar", $"{SampleRate}", "-f", "s16le", "pipe:1"
        ];
    }

    /// <summary>Sound that starts later than the picture gets silence in front, so both stay together.</summary>
    private string Filters()
    {
        List<string> filters = ["aresample=async=1:first_pts=0"];
        if (_padsToEnd) filters.Add("apad");
        var remaining = Speed;
        for (; remaining > LargestTempoStep; remaining /= LargestTempoStep)
            filters.Add($"atempo={InputArguments.Number(LargestTempoStep)}");
        if (Math.Abs(remaining - 1) > double.Epsilon) filters.Add($"atempo={InputArguments.Number(remaining)}");
        return string.Join(',', filters);
    }
}
