// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Music.Enums;

/// <summary>The scale a generated song is built on (relative to its tonic).</summary>
public enum MusicalMode
{
    /// <summary>Major.</summary>
    Ionian,

    /// <summary>Minor with a bright sixth: folk, funk, jazz.</summary>
    Dorian,

    /// <summary>Minor with a dark flat second: techno, flamenco.</summary>
    Phrygian,

    /// <summary>Major with a floating raised fourth: ambient, film.</summary>
    Lydian,

    /// <summary>Major with a flat seventh: blues, rock, Celtic.</summary>
    Mixolydian,

    /// <summary>Natural minor.</summary>
    Aeolian,

    /// <summary>Minor with a raised seventh: classical, tango.</summary>
    HarmonicMinor,

    /// <summary>Phrygian with a major third (Hijaz): Middle Eastern, flamenco.</summary>
    PhrygianDominant,

    /// <summary>Five-note major: East Asian, country.</summary>
    MajorPentatonic,

    /// <summary>Five-note minor: rock, African music.</summary>
    MinorPentatonic
}
