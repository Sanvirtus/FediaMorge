// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Music.Helpers.Generation.Theory;

namespace FediaMorge.Music.Helpers.Generation;

/// <summary>Spells a tonic and mode as a key name such as "F# minor" or "D dorian".</summary>
public static class MusicKeyNames
{
    private static readonly string[] NoteNames = ["C", "C#", "D", "Eb", "E", "F", "F#", "G", "Ab", "A", "Bb", "B"];

    /// <summary>The key of a song with its tonic on MIDI note <paramref name="tonicPitch" />.</summary>
    public static string Describe(int tonicPitch, MusicalMode mode)
    {
        return
            $"{NoteNames[MusicTheory.Modulo(tonicPitch, MusicEngineConstants.OctaveSemitones)]} {ModeName(mode)}";
    }

    private static string ModeName(MusicalMode mode)
    {
        return mode switch
        {
            MusicalMode.Ionian => "major",
            MusicalMode.Aeolian => "minor",
            MusicalMode.HarmonicMinor => "harmonic minor",
            MusicalMode.PhrygianDominant => "hijaz",
            MusicalMode.MajorPentatonic => "major pentatonic",
            MusicalMode.MinorPentatonic => "minor pentatonic",
            _ => mode.ToString().ToLowerInvariant()
        };
    }
}
