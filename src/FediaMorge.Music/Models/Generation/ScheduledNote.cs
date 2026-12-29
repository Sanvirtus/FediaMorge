// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Music.Models.Generation;

/// <summary>
///     One scheduled note, already resolved to an absolute sample time by the composer (swing and humanization
///     included). Pitched tracks use <see cref="Pitch" />; the drum track uses <see cref="Drum" /> (and
///     <see cref="Pitch" /> only for tuned drums such as timpani). <see cref="Slide" /> asks a mono track to glide into
///     this note from the one still sounding instead of retriggering: acid slides, blues bends, legato leads.
/// </summary>
/// <param name="Start">First sample of the note.</param>
/// <param name="Length">Gate length in samples.</param>
/// <param name="Pitch">MIDI note number (fractional values bend the pitch).</param>
/// <param name="Velocity">Loudness from 0 to 1.</param>
/// <param name="Track">The mixer track that plays the note.</param>
/// <param name="Drum">The drum sound, on the drum track.</param>
/// <param name="Slide">True to glide from the previous note on a mono track.</param>
public readonly record struct ScheduledNote(
    long Start,
    int Length,
    float Pitch,
    float Velocity,
    TrackRole Track,
    DrumPiece Drum = DrumPiece.None,
    bool Slide = false);
