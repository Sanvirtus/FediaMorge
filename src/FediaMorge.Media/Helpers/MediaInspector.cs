// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Common.Helpers;
using FediaMorge.Media.Interfaces.Interop;

namespace FediaMorge.Media.Helpers;

/// <summary>Reads duration, video format and audio tracks through the Media Foundation source reader.</summary>
internal static class MediaInspector
{
    /// <summary>Inspects <paramref name="path" />; subtitles are left empty (they come from the container readers).</summary>
    public static MediaInfo Inspect(string path)
    {
        var reader = SourceReaderFactory.Open(path, false, false);
        try
        {
            var durationTicks = PresentationAttributeReader.ReadInt64(reader, MediaFoundationConstants.MediaSource,
                MediaFoundationGuids.PresentationDuration) ?? 0;
            VideoTrackInfo? video = null;
            var audioTracks = new List<AudioTrackInfo>();

            foreach (var stream in SourceReaderFactory.EnumerateStreams(reader))
            {
                if (stream.IsVideo && video is null) video = DescribeVideo(reader, stream);
                else if (stream.IsAudio) audioTracks.Add(DescribeAudio(reader, stream));
            }

            return new MediaInfo(path, TimeSpan.FromTicks(durationTicks), video, audioTracks, []);
        }
        finally
        {
            MediaFoundationRuntime.Release(reader);
        }
    }

    private static VideoTrackInfo DescribeVideo(IMFSourceReader reader, StreamDescription stream)
    {
        MediaFoundationRuntime.Check(reader.GetNativeMediaType(stream.Index, 0, out var nativeType),
            "Read video format");
        try
        {
            var (width, height) = nativeType.GetPair(MediaFoundationGuids.FrameSize);
            var (rateNumerator, rateDenominator) = nativeType.GetPair(MediaFoundationGuids.FrameRate);
            var framesPerSecond = rateDenominator > 0 ? (double)rateNumerator / rateDenominator : 0;
            return new VideoTrackInfo(stream.Index, stream.CodecName, width, height, framesPerSecond);
        }
        finally
        {
            MediaFoundationRuntime.Release(nativeType);
        }
    }

    private static AudioTrackInfo DescribeAudio(IMFSourceReader reader, StreamDescription stream)
    {
        MediaFoundationRuntime.Check(reader.GetNativeMediaType(stream.Index, 0, out var nativeType),
            "Read audio format");
        try
        {
            var channels = nativeType.GetUInt32OrDefault(MediaFoundationGuids.AudioChannelCount);
            var sampleRate = nativeType.GetUInt32OrDefault(MediaFoundationGuids.AudioSampleRate);
            var language =
                LanguageCodes.Normalize(PresentationAttributeReader.ReadString(reader, stream.Index,
                    MediaFoundationGuids.StreamLanguage));
            var name = PresentationAttributeReader.ReadString(reader, stream.Index, MediaFoundationGuids.StreamName);
            return new AudioTrackInfo(stream.Index, stream.CodecName, channels, sampleRate, language, name);
        }
        finally
        {
            MediaFoundationRuntime.Release(nativeType);
        }
    }
}
