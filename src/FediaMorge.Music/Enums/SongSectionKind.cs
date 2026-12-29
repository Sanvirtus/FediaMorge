// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Music.Enums;

/// <summary>The role of a section in a song's form.</summary>
public enum SongSectionKind
{
    Intro,

    Verse,

    Chorus,

    /// <summary>The rise before a drop.</summary>
    Build,

    /// <summary>The peak of an electronic track.</summary>
    Drop,

    Breakdown,

    Bridge,

    Solo,

    Outro,

    /// <summary>A long, slowly evolving ambient stretch.</summary>
    Drift
}
