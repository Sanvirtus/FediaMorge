// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Media.Helpers;

/// <summary>Numeric constants from the Media Foundation headers.</summary>
internal static class MediaFoundationConstants
{
    /// <summary>MF_VERSION = (MF_SDK_VERSION 0x0002 &lt;&lt; 16) | MF_API_VERSION 0x0070.</summary>
    public const int Version = 0x00020070;

    /// <summary>MFSTARTUP_LITE: no network socket support is needed.</summary>
    public const int StartupLite = 1;

    // Special stream indices accepted by the source reader.
    public const int AllStreams = unchecked((int)0xFFFFFFFE);
    public const int AnyStream = unchecked((int)0xFFFFFFFE);
    public const int MediaSource = unchecked((int)0xFFFFFFFF);

    // MF_SOURCE_READER_FLAG values returned by ReadSample.
    public const int ReaderFlagError = 0x1;
    public const int ReaderFlagEndOfStream = 0x2;
    public const int ReaderFlagStreamTick = 0x100;

    // HRESULTs.
    public const int InvalidStreamNumber = unchecked((int)0xC00D36B3);
    public const int NoMoreTypes = unchecked((int)0xC00D36B9);

    /// <summary>MFT_ENUM_FLAG_ALL without MFT_ENUM_FLAG_FIELDOFUSE (as recommended for transcoding).</summary>
    public const int TranscodeEncoderEnumerationFlags = 0x37;

    /// <summary>MFVideoInterlace_Progressive.</summary>
    public const int ProgressiveVideo = 2;

    /// <summary>eAVEncH264VProfile_High.</summary>
    public const int H264HighProfile = 100;

    /// <summary>AAC encoder bitrate in bytes per second (192 kbit/s).</summary>
    public const int AacBytesPerSecond = 24000;

    /// <summary>Upper limit when choosing an MP3/WMA bitrate (320 kbit/s).</summary>
    public const int MaximumAudioBytesPerSecond = 40000;

    /// <summary>Media Foundation time unit: 100-nanosecond ticks per second.</summary>
    public const long TicksPerSecond = 10_000_000;
}
