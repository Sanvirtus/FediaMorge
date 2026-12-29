// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Media.Core;
using Windows.Media.MediaProperties;
using FediaMorge.Music.Helpers.Generation;
using FediaMorge.Music.Helpers.Generation.Mixing;
using FediaMorge.Music.Models.Generation;

namespace FediaMorge.App.Helpers.Music;

/// <summary>
///     Feeds a generated song to the Windows media player as raw PCM, rendering each buffer the moment the player asks
///     for it. Seeking recreates the renderer at the new position, which recomposes the song up to there.
/// </summary>
public sealed class GeneratedSongStream
{
    private const int
        BufferFrames = 4096; // about 93 ms per sample: small enough to seek quickly, large enough to stay ahead

    private const int BitsPerSample = 16;
    private const double BufferAheadSeconds = 0.5;

    private readonly IMusicGeneratorService _generator;
    private readonly float[] _left = new float[BufferFrames];
    private readonly float[] _right = new float[BufferFrames];
    private readonly GeneratedSongInfo _song;
    private SongRenderer _renderer;

    private GeneratedSongStream(IMusicGeneratorService generator, GeneratedSongInfo song)
    {
        _generator = generator;
        _song = song;
        _renderer = generator.CreateRenderer(song);
    }

    /// <summary>A media source that plays <paramref name="song" /> from the start.</summary>
    public static MediaStreamSource CreateSource(IMusicGeneratorService generator, GeneratedSongInfo song)
    {
        var stream = new GeneratedSongStream(generator, song);
        var encoding =
            AudioEncodingProperties.CreatePcm((uint)song.SampleRate, MusicEngineConstants.Channels, BitsPerSample);
        var source = new MediaStreamSource(new AudioStreamDescriptor(encoding))
        {
            CanSeek = true,
            Duration = song.Duration,
            BufferTime = TimeSpan.FromSeconds(BufferAheadSeconds)
        };
        source.Starting += stream.OnStarting;
        source.SampleRequested += stream.OnSampleRequested;
        return source;
    }

    private void OnStarting(MediaStreamSource sender, MediaStreamSourceStartingEventArgs args)
    {
        if (args.Request.StartPosition is { } start)
        {
            var frame = Math.Clamp((long)(start.TotalSeconds * _song.SampleRate), 0, _song.TotalFrames);
            if (frame != _renderer.Position) _renderer = _generator.CreateRenderer(_song, frame);
        }

        args.Request.SetActualStartPosition(FrameTime(_renderer.Position));
    }

    private void OnSampleRequested(MediaStreamSource sender, MediaStreamSourceSampleRequestedEventArgs args)
    {
        if (_renderer.IsFinished) return; // no sample: the end of the stream
        var position = _renderer.Position;
        var frames = (int)Math.Min(BufferFrames, _renderer.TotalFrames - position);
        _renderer.Render(_left, _right, 0, frames);
        var bytes = new byte[frames * PcmConverter.BytesPerFrame];
        PcmConverter.WriteInt16(_left, _right, frames, bytes);
        var sample = MediaStreamSample.CreateFromBuffer(bytes.AsBuffer(), FrameTime(position));
        sample.Duration = FrameTime(frames);
        args.Request.Sample = sample;
    }

    private TimeSpan FrameTime(long frames)
    {
        return TimeSpan.FromSeconds(frames / (double)_song.SampleRate);
    }
}
