// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Subtitles.Helpers.Containers;

/// <summary>The fields of a Matroska TrackEntry that FediaMorge needs.</summary>
internal sealed class MatroskaTrackEntry
{
    private const string TextSubtitleCodecPrefix = "S_TEXT/";

    // Matroska's default language when the element is absent.
    private const string DefaultLanguage = "eng";

    public long Number { get; set; }

    public int Type { get; set; }

    public string Codec { get; set; } = string.Empty;

    public string? Language { get; set; }

    public string? Name { get; set; }

    public bool IsDefault { get; set; } = true;

    /// <summary>True for text subtitles (SRT, ASS/SSA, WebVTT); image subtitles (PGS, VobSub) are excluded.</summary>
    public bool IsTextSubtitle =>
        Type == MatroskaElementIds.SubtitleTrackType &&
        Codec.StartsWith(TextSubtitleCodecPrefix, StringComparison.Ordinal);

    /// <summary>Converts to the public model.</summary>
    public ContainerSubtitleTrack ToContainerTrack()
    {
        return new ContainerSubtitleTrack(Number, Codec, Language ?? DefaultLanguage, Name, IsDefault);
    }
}
