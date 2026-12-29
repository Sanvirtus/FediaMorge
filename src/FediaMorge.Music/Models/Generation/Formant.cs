// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Music.Models.Generation;

/// <summary>
///     A fixed resonance of an instrument's body or of a throat. Unlike a filter that follows the note, it stays at one
///     frequency, which is how the ear tells a violin from a voice playing the same pitch.
/// </summary>
/// <param name="Frequency">Centre in hertz.</param>
/// <param name="Level">Level relative to the dry sound.</param>
/// <param name="Resonance">Sharpness from 0 (broad) to 1 (ringing).</param>
public readonly record struct Formant(float Frequency, float Level, float Resonance);
