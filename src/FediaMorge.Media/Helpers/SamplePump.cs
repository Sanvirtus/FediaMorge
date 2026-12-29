// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Media.Interfaces.Interop;

namespace FediaMorge.Media.Helpers;

/// <summary>Moves samples from the source reader to the sink writer until every selected stream has ended.</summary>
internal sealed class SamplePump(
    IMFSourceReader reader,
    IMFSinkWriter writer,
    IReadOnlyDictionary<int, int> writerIndexByReaderIndex)
{
    private const long ProgressIntervalMilliseconds = 200;

    private readonly HashSet<int> _endedStreams = [];
    private long? _firstTimestamp;
    private long _lastProgressTick = Environment.TickCount64;

    /// <summary>Runs the pump. Timestamps are rebased so the output starts at zero.</summary>
    public void Run(long durationTicks, IProgress<double>? progress, ConversionPauseSignal? pauseSignal,
        CancellationToken cancellationToken)
    {
        while (_endedStreams.Count < writerIndexByReaderIndex.Count)
        {
            cancellationToken.ThrowIfCancellationRequested();
            pauseSignal?.WaitWhilePaused(cancellationToken);
            MediaFoundationRuntime.Check(
                reader.ReadSample(MediaFoundationConstants.AnyStream, 0, out var streamIndex, out var flags,
                    out var timestamp, out var sample),
                "Reading the input failed");
            try
            {
                HandleSample(streamIndex, flags, timestamp, sample);
                ReportProgress(timestamp, durationTicks, progress);
            }
            finally
            {
                MediaFoundationRuntime.Release(sample);
            }
        }

        progress?.Report(1);
    }

    private void HandleSample(int streamIndex, int flags, long timestamp, IMFSample? sample)
    {
        if ((flags & MediaFoundationConstants.ReaderFlagError) != 0)
            throw new ConversionException("The input file could not be decoded.");
        if (!writerIndexByReaderIndex.TryGetValue(streamIndex, out var writerIndex)) return;
        if ((flags & MediaFoundationConstants.ReaderFlagEndOfStream) != 0) _endedStreams.Add(streamIndex);

        // A stream tick marks a gap (e.g. no subtitles/audio for a while); the writer needs it to keep streams in sync.
        if ((flags & MediaFoundationConstants.ReaderFlagStreamTick) != 0)
            MediaFoundationRuntime.Check(writer.SendStreamTick(writerIndex, Rebase(timestamp)), "Stream tick");

        if (sample is null) return;
        MediaFoundationRuntime.Check(sample.SetSampleTime(Rebase(timestamp)), "Set sample time");
        MediaFoundationRuntime.Check(writer.WriteSample(writerIndex, sample), "Writing the output failed");
    }

    private long Rebase(long timestamp)
    {
        _firstTimestamp ??= timestamp;
        return Math.Max(0, timestamp - _firstTimestamp.Value);
    }

    private void ReportProgress(long timestamp, long durationTicks, IProgress<double>? progress)
    {
        if (progress is null || durationTicks <= 0 ||
            Environment.TickCount64 - _lastProgressTick < ProgressIntervalMilliseconds) return;
        _lastProgressTick = Environment.TickCount64;
        progress.Report(Math.Clamp((double)Rebase(timestamp) / durationTicks, 0, 1));
    }
}
