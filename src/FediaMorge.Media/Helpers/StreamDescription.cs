// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Media.Helpers;

/// <summary>A stream exposed by the source reader.</summary>
/// <param name="Index">Source reader stream index.</param>
/// <param name="MajorType">Audio or video major type GUID.</param>
/// <param name="Subtype">Native codec subtype GUID.</param>
/// <param name="CodecName">Friendly codec name.</param>
internal readonly record struct StreamDescription(int Index, Guid MajorType, Guid Subtype, string CodecName)
{
    public bool IsVideo => MajorType == MediaFoundationGuids.VideoMajorType;

    public bool IsAudio => MajorType == MediaFoundationGuids.AudioMajorType;
}
