// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Music.Models.Generation;

/// <summary>A composed melody that returns every time its section comes round.</summary>
/// <param name="Bars">Length in bars before it repeats.</param>
/// <param name="Notes">The notes in order, in absolute pitches.</param>
public sealed record Theme(int Bars, IReadOnlyList<PhraseNote> Notes);
