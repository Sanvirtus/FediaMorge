// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Media.Helpers;

/// <summary>Attribute keys, major types and subtypes from mfapi.h / mfidl.h / mfreadwrite.h.</summary>
internal static class MediaFoundationGuids
{
    // ---- Media type attribute keys
    public static readonly Guid MajorType = new("48eba18e-f8c9-4687-bf11-0a74c9f96a8f");
    public static readonly Guid Subtype = new("f7e34c9a-42e8-4714-b74b-cb29d72c35e5");
    public static readonly Guid FrameSize = new("1652c33d-d6b2-4012-b834-72030849a37d");
    public static readonly Guid FrameRate = new("c459a2e8-3d2c-4e44-b132-fee5156c7bb0");
    public static readonly Guid PixelAspectRatio = new("c6376a1e-8d0a-4027-be45-6d9a0ad39bb6");
    public static readonly Guid InterlaceMode = new("e2724bb8-e676-4806-b4b2-a8d6efb44ccd");
    public static readonly Guid AverageBitrate = new("20332624-fb0d-4d9e-bd0d-cbf6786c102e");
    public static readonly Guid DefaultStride = new("644b4e48-1e02-4516-b0eb-c01ca9d49ac6");
    public static readonly Guid VideoProfile = new("ad76a80b-2d5c-4e0b-b375-64e520137036");
    public static readonly Guid AudioChannelCount = new("37e48bf5-645e-4c5b-89de-ada9e29b696a");
    public static readonly Guid AudioSampleRate = new("5faeeae7-0290-4c31-9e8a-c534f68d9dba");
    public static readonly Guid AudioBitsPerSample = new("f2deb57f-40fa-4764-aa33-ed4f2d1ff669");
    public static readonly Guid AudioAverageBytesPerSecond = new("1aab75c8-cfef-451c-ab95-ac034b8e1731");
    public static readonly Guid AudioBlockAlignment = new("322de230-9eeb-43bd-ab7a-ff412251541d");

    // ---- Source reader / sink writer configuration keys
    public static readonly Guid EnableHardwareTransforms = new("a634a91c-822b-41b9-a494-4de4643612b0");
    public static readonly Guid EnableAdvancedVideoProcessing = new("0f81da2c-b537-4672-a8b2-a681b17307a3");

    // ---- Presentation / stream descriptor attributes
    public static readonly Guid PresentationDuration = new("6c990d33-bb8e-477a-8598-0d5d96fcd88a");
    public static readonly Guid StreamLanguage = new("00af2180-bdc2-423c-abca-f503593bc121");
    public static readonly Guid StreamName = new("4f1b099d-d314-41e5-a781-7fefaa4c501f");

    // ---- Major types
    public static readonly Guid VideoMajorType = new("73646976-0000-0010-8000-00AA00389B71");
    public static readonly Guid AudioMajorType = new("73647561-0000-0010-8000-00AA00389B71");

    // ---- Video subtypes (FOURCC based)
    public static readonly Guid H264 = MediaSubtypeFactory.FromFourCharacterCode("H264");
    public static readonly Guid Hevc = MediaSubtypeFactory.FromFourCharacterCode("HEVC");
    public static readonly Guid Wmv3 = MediaSubtypeFactory.FromFourCharacterCode("WMV3");
    public static readonly Guid Nv12 = MediaSubtypeFactory.FromFourCharacterCode("NV12");
    public static readonly Guid Rgb32 = MediaSubtypeFactory.FromFormatTag(MediaSubtypeFactory.Direct3DFormatX8R8G8B8);

    // ---- Audio subtypes (WAVE_FORMAT tag based)
    public static readonly Guid Pcm = MediaSubtypeFactory.FromFormatTag(MediaSubtypeFactory.WaveFormatPcm);
    public static readonly Guid Mp3 = MediaSubtypeFactory.FromFormatTag(MediaSubtypeFactory.WaveFormatMp3);
    public static readonly Guid Aac = MediaSubtypeFactory.FromFormatTag(MediaSubtypeFactory.WaveFormatAac);
    public static readonly Guid Wma2 = MediaSubtypeFactory.FromFormatTag(MediaSubtypeFactory.WaveFormatWma2);
    public static readonly Guid Flac = MediaSubtypeFactory.FromFormatTag(MediaSubtypeFactory.WaveFormatFlac);
}
