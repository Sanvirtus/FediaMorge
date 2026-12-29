// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Runtime.InteropServices;
using FediaMorge.Common.Helpers;
using FediaMorge.Media.Interfaces.Interop;

namespace FediaMorge.Media.Helpers;

/// <summary>
///     Converts video/audio with the Media Foundation Source Reader → Sink Writer pipeline.
/// </summary>
/// <remarks>
///     Streams whose codec already fits the target are passed through untouched ("stream copy"). If stream copy fails
///     the conversion is retried with re-encoding, and if a GPU encoder fails it is retried in software.
/// </remarks>
internal static class MediaFoundationTranscoder
{
    /// <summary>Runs the conversion on a dedicated MTA thread and returns non-fatal warnings.</summary>
    public static Task<IReadOnlyList<string>> TranscodeAsync(
        string inputPath,
        string outputPath,
        TranscodeProfile profile,
        TrackSelection audioSelection,
        bool preferStreamCopy,
        bool useHardware,
        IProgress<double>? progress,
        ConversionPauseSignal? pauseSignal,
        CancellationToken cancellationToken)
    {
        return Task.Factory.StartNew(
            () => TranscodeWithFallbacks(inputPath, outputPath, profile, audioSelection, preferStreamCopy, useHardware,
                progress, pauseSignal, cancellationToken),
            cancellationToken,
            TaskCreationOptions.LongRunning,
            TaskScheduler.Default);
    }

    private static IReadOnlyList<string> TranscodeWithFallbacks(
        string inputPath, string outputPath, TranscodeProfile profile, TrackSelection audioSelection,
        bool preferStreamCopy, bool useHardware, IProgress<double>? progress, ConversionPauseSignal? pauseSignal,
        CancellationToken cancellationToken)
    {
        MediaFoundationRuntime.EnsureStarted();
        var attempts = new List<(bool StreamCopy, bool Hardware)>
            { (preferStreamCopy, useHardware), (false, useHardware), (false, false) };
        Exception? lastError = null;

        foreach (var (streamCopy, hardware) in attempts.Distinct())
        {
            cancellationToken.ThrowIfCancellationRequested();
            var warnings = new List<string>();
            try
            {
                Transcode(new TranscodeJob(inputPath, outputPath, profile, audioSelection, streamCopy, hardware),
                    warnings, progress, pauseSignal, cancellationToken);
                return warnings;
            }
            catch (Exception exception) when (exception is COMException || exception.InnerException is COMException)
            {
                lastError = exception;
                OutputPathHelper.TryDelete(outputPath);
            }
        }

        throw lastError as ConversionException
              ?? new ConversionException($"Windows Media Foundation could not convert this file: {lastError?.Message}",
                  lastError);
    }

    private static void Transcode(TranscodeJob job, List<string> warnings, IProgress<double>? progress,
        ConversionPauseSignal? pauseSignal, CancellationToken cancellationToken)
    {
        IMFSourceReader? reader = null;
        IMFSinkWriter? writer = null;
        try
        {
            reader = SourceReaderFactory.Open(job.InputPath, job.UseHardware);
            var durationTicks = PresentationAttributeReader.ReadInt64(reader, MediaFoundationConstants.MediaSource,
                MediaFoundationGuids.PresentationDuration) ?? 0;
            MediaFoundationRuntime.Check(reader.SetStreamSelection(MediaFoundationConstants.AllStreams, false),
                "Deselect streams");

            writer = CreateWriter(job.OutputPath, job.UseHardware);
            var streamMap = TranscodeStreamMapper.MapStreams(reader, writer, job, warnings);

            MediaFoundationRuntime.Check(writer.BeginWriting(), "Cannot start writing");
            new SamplePump(reader, writer, streamMap).Run(durationTicks, progress, pauseSignal, cancellationToken);
            MediaFoundationRuntime.Check(writer.FinalizeWriting(), "Cannot finalize the output file");
        }
        finally
        {
            MediaFoundationRuntime.Release(writer);
            MediaFoundationRuntime.Release(reader);
        }
    }

    /// <summary>The sink writer picks the container (MP4, ASF/WMV, MP3) from the file extension.</summary>
    private static IMFSinkWriter CreateWriter(string outputPath, bool useHardware)
    {
        var attributes = MediaFoundationRuntime.CreateAttributes();
        try
        {
            attributes.SetUInt32(MediaFoundationGuids.EnableHardwareTransforms, useHardware ? 1 : 0);
            MediaFoundationRuntime.Check(
                MediaFoundationNative.MFCreateSinkWriterFromURL(outputPath, IntPtr.Zero, attributes, out var writer),
                "Cannot create the output file");
            return writer;
        }
        finally
        {
            MediaFoundationRuntime.Release(attributes);
        }
    }
}
