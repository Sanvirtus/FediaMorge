// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Collections.Concurrent;

namespace FediaMorge.FFmpeg.Services;

/// <summary>Decodes the pictures of a video with ffmpeg on a thread of its own, a few of them in advance.</summary>
public sealed class VideoFrameReader : IDisposable
{
    private const int FramesInAdvance = 8;
    private const int LargestWidth = 1920;
    private const int LargestHeight = 1080;
    private const double LargestFrameRate = 60;
    private readonly CancellationTokenSource _cancellation = new();
    private readonly double _frameRate;
    private readonly ConcurrentQueue<VideoFrame> _frames = [];
    private readonly SemaphoreSlim _freePlaces = new(FramesInAdvance);
    private readonly FFmpegProcess _process;
    private readonly TimeSpan _start;
    private readonly ConcurrentBag<byte[]> _unusedPixels = [];
    private volatile bool _hasReadAll;

    /// <summary>Starts decoding.</summary>
    /// <param name="path">The video file.</param>
    /// <param name="video">Its video stream.</param>
    /// <param name="start">The time of the first picture.</param>
    public VideoFrameReader(string path, VideoTrackInfo video, TimeSpan start)
    {
        (Width, Height) = SizeFor(video);
        _start = start;
        _frameRate = Math.Min(video.FrameRate, LargestFrameRate);
        var filter = $"scale={Width}:{Height},fps={InputArguments.Number(_frameRate)}:start_time=0";
        _process = FFmpegProcess.Start(FFmpegPrograms.ConverterPath,
        [
            .. InputArguments.Common, .. InputArguments.For(path, start), "-map", $"0:{video.StreamIndex}",
            "-vf", filter, "-pix_fmt", "bgra", "-f", "rawvideo", "pipe:1"
        ]);
        new Thread(Read) { IsBackground = true, Name = "Fedia Morge video" }.Start();
    }

    /// <summary>The width of the pictures, at most 1920.</summary>
    public int Width { get; }

    /// <summary>The height of the pictures, at most 1080.</summary>
    public int Height { get; }

    /// <summary>What ffmpeg complained about, for a video without any picture.</summary>
    public string ErrorText => _process.ErrorText;

    /// <summary>True after the last picture was taken.</summary>
    public bool IsAtEnd => _hasReadAll && _frames.IsEmpty;

    /// <inheritdoc />
    public void Dispose()
    {
        _cancellation.Cancel();
        _process.Dispose();
    }

    /// <summary>
    ///     The picture to show at <paramref name="time" />, or null when the one shown is still right. Pictures that
    ///     came too late are left out.
    /// </summary>
    public VideoFrame? TakeFrameFor(TimeSpan time)
    {
        VideoFrame? latest = null;
        while (_frames.TryPeek(out var next) && next.Time <= time && _frames.TryDequeue(out var frame))
        {
            _freePlaces.Release();
            if (latest is not null) GiveBack(latest);
            latest = frame;
        }

        return latest;
    }

    /// <summary>Hands the memory of a shown picture back.</summary>
    public void GiveBack(VideoFrame frame)
    {
        _unusedPixels.Add(frame.Pixels);
    }

    /// <summary>The size to decode: the size of the video, or smaller to fit into Full HD.</summary>
    internal static (int Width, int Height) SizeFor(VideoTrackInfo video)
    {
        var scale = Math.Min(1, Math.Min((double)LargestWidth / video.Width, (double)LargestHeight / video.Height));
        return (Math.Max(1, (int)Math.Round(video.Width * scale)), Math.Max(1, (int)Math.Round(video.Height * scale)));
    }

    private void Read()
    {
        try
        {
            for (var index = 0L; ReadPicture() is { } pixels; index++)
            {
                _freePlaces.Wait(_cancellation.Token);
                _frames.Enqueue(new VideoFrame(_start + TimeSpan.FromSeconds(index / _frameRate), pixels));
            }
        }
        catch (Exception exception) when (exception is OperationCanceledException or IOException
                                              or ObjectDisposedException)
        {
            // Closed while reading.
        }
        finally
        {
            _hasReadAll = true;
        }
    }

    private byte[]? ReadPicture()
    {
        const int bytesPerPixel = 4;
        if (!_unusedPixels.TryTake(out var pixels)) pixels = new byte[Width * Height * bytesPerPixel];
        return _process.Output.ReadAtLeast(pixels, pixels.Length, false) == pixels.Length ? pixels : null;
    }
}
