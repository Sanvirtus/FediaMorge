// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Runtime.InteropServices;
using FediaMorge.Media.Interfaces.Interop;

namespace FediaMorge.Media.Helpers;

/// <summary>Decides which source streams go into the output and wires them to sink writer streams.</summary>
internal static class TranscodeStreamMapper
{
    /// <summary>Returns a map from source reader stream index to sink writer stream index.</summary>
    public static Dictionary<int, int> MapStreams(IMFSourceReader reader, IMFSinkWriter writer, TranscodeJob job,
        List<string> warnings)
    {
        var streams = SourceReaderFactory.EnumerateStreams(reader);
        var writerIndexByReaderIndex = new Dictionary<int, int>();

        if (!job.Profile.IsAudioOnly)
        {
            var video = streams.FirstOrDefault(stream => stream.IsVideo);
            if (!video.IsVideo) throw new ConversionException("The file has no video stream.");
            writerIndexByReaderIndex[video.Index] = VideoStreamConfigurator.Configure(reader, writer, video,
                job.Profile.VideoCodec!.Value, job.AllowStreamCopy);
        }

        foreach (var audio in SelectAudioStreams(streams, job, warnings))
        {
            try
            {
                writerIndexByReaderIndex[audio.Index] = AudioStreamConfigurator.Configure(reader, writer, audio,
                    job.Profile.AudioCodec, job.AllowStreamCopy);
            }
            catch (COMException exception) when (!job.Profile.IsAudioOnly)
            {
                // One exotic audio track should not sink the whole conversion.
                reader.SetStreamSelection(audio.Index, false);
                warnings.Add(
                    $"Audio track #{audio.Index} ({audio.CodecName}) could not be converted and was skipped: {exception.Message}");
            }
        }

        return writerIndexByReaderIndex;
    }

    private static List<StreamDescription> SelectAudioStreams(List<StreamDescription> streams, TranscodeJob job,
        List<string> warnings)
    {
        var selected = streams.Where(stream => stream.IsAudio && job.AudioSelection.Includes(stream.Index)).ToList();
        if (job.Profile.IsAudioOnly && selected.Count == 0)
            throw new ConversionException("No audio track was selected.");

        if (!job.Profile.SupportsMultipleAudioTracks && selected.Count > 1)
        {
            warnings.Add(
                $"{job.Profile.FormatId.ToUpperInvariant()} holds a single audio track; only track #{selected[0].Index} was kept.");
            selected = selected.Take(1).ToList();
        }

        return selected;
    }
}
