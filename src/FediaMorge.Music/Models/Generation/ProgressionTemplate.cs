// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Music.Models.Generation;

/// <summary>
///     A chord progression for one mode, as Roman numerals: bars separated by <c>|</c>, chords within a bar by spaces
///     (splitting it evenly), <c>%</c> extends the previous chord.
/// </summary>
/// <param name="Mode">The scale the progression lives in.</param>
/// <param name="Chords">The progression text.</param>
public sealed record ProgressionTemplate(MusicalMode Mode, string Chords);
