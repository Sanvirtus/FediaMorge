// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Music.Models.Generation;

/// <summary>A written musical phrase: a theme's hook, a soloist's lick or a guitar riff.</summary>
/// <param name="Bars">Length in bars.</param>
/// <param name="Notes">The notes in order.</param>
public sealed record Hook(int Bars, IReadOnlyList<HookNote> Notes);
