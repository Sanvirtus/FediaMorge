// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Music.Models.Generation;

/// <summary>How a genre's lead sings: its written vocabulary, range and articulation.</summary>
public sealed record MelodySettings
{
    /// <summary>
    ///     Written phrases themes are built from, all of the same length in bars (see <c>HookParser</c> for the
    ///     notation). Degrees count from the song's tonic along its mode.
    /// </summary>
    public string[] Hooks { get; init; } = [];

    /// <summary>Written phrases solos are built from; empty to solo on the hooks.</summary>
    public string[] Licks { get; init; } = [];

    /// <summary>True to move long notes to chord tones; false for riff-like leads that hold their own notes.</summary>
    public bool FitsChords { get; init; } = true;

    /// <summary>Chance that a theme leaves gaps for the band to answer.</summary>
    public float CallAndResponse { get; init; }

    /// <summary>
    ///     Extra parallel voices, in scale steps from the melody (−2 is a third below); needs a polyphonic lead.
    /// </summary>
    public int[] HarmonySteps { get; init; } = [];

    /// <summary>Lowest note, in semitones above the tonic.</summary>
    public int RangeLow { get; init; } = 12;

    /// <summary>Highest note, in semitones above the tonic.</summary>
    public int RangeHigh { get; init; } = 31;

    /// <summary>Share of its written length a note is held.</summary>
    public float Legato { get; init; } = 0.92f;

    /// <summary>Chance of a grace note before a longer note.</summary>
    public float Ornaments { get; init; }

    /// <summary>Chance of scooping up into a longer note.</summary>
    public float Slides { get; init; }
}
