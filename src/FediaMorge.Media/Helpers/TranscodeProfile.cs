// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Media.Helpers;

/// <summary>Output codec combination produced by the Media Foundation transcoder.</summary>
/// <param name="FormatId">FediaMorge format id.</param>
/// <param name="VideoCodec">Video subtype, or null for audio-only outputs.</param>
/// <param name="AudioCodec">Audio subtype.</param>
/// <param name="SupportsMultipleAudioTracks">Whether the container can hold more than one audio track.</param>
internal sealed record TranscodeProfile(
    string FormatId,
    Guid? VideoCodec,
    Guid AudioCodec,
    bool SupportsMultipleAudioTracks)
{
    /// <summary>True for the audio-only outputs (M4A, MP3, WMA, FLAC).</summary>
    public bool IsAudioOnly => VideoCodec is null;

    /// <summary>The profile for a target format.</summary>
    public static TranscodeProfile For(MediaFormat format)
    {
        return format.Id switch
        {
            "mp4" => new TranscodeProfile("mp4", MediaFoundationGuids.H264, MediaFoundationGuids.Aac, true),
            "hevc" => new TranscodeProfile("hevc", MediaFoundationGuids.Hevc, MediaFoundationGuids.Aac, true),
            "wmv" => new TranscodeProfile("wmv", MediaFoundationGuids.Wmv3, MediaFoundationGuids.Wma2, true),
            "m4a" => new TranscodeProfile("m4a", null, MediaFoundationGuids.Aac, false),
            "mp3" => new TranscodeProfile("mp3", null, MediaFoundationGuids.Mp3, false),
            "wma" => new TranscodeProfile("wma", null, MediaFoundationGuids.Wma2, false),
            "flac" => new TranscodeProfile("flac", null, MediaFoundationGuids.Flac, false),
            _ => throw new NotSupportedException($"{format.DisplayName} is not produced by Media Foundation.")
        };
    }
}
