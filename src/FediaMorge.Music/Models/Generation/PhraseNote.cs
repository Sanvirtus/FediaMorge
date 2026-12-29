// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Music.Models.Generation;

/// <summary>A composed theme note, ticks from the start of the phrase.</summary>
/// <param name="Tick">Start tick.</param>
/// <param name="Length">Length in ticks.</param>
/// <param name="Pitch">MIDI note.</param>
/// <param name="Velocity">Loudness from 0 to 1.</param>
/// <param name="Slide">Glide into the note from the previous one.</param>
/// <param name="Grace">A grace note played just before the beat.</param>
public readonly record struct PhraseNote(
    int Tick,
    int Length,
    int Pitch,
    float Velocity,
    bool Slide = false,
    bool Grace = false);
