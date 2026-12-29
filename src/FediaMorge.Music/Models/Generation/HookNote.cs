// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Music.Models.Generation;

/// <summary>One note of a <see cref="Hook" />, still independent of any key.</summary>
/// <param name="Tick">Start, in ticks from the hook's first bar line.</param>
/// <param name="Length">Length in ticks.</param>
/// <param name="Degree">Scale step above the anchor: 0 is the first degree, 7 the same degree an octave up.</param>
/// <param name="Alteration">Semitones added by an accidental.</param>
/// <param name="Slide">True when the note is reached by gliding from the one before it.</param>
/// <param name="Accent">True for a note played harder than its neighbours.</param>
/// <param name="IsPowerChord">True when a riff plays a root-fifth-octave chord here instead of one string.</param>
public readonly record struct HookNote(
    int Tick,
    int Length,
    int Degree,
    int Alteration = 0,
    bool Slide = false,
    bool Accent = false,
    bool IsPowerChord = false);
