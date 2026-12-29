// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Music.Models.Generation;

/// <summary>A genre the music generator can write in.</summary>
/// <param name="Id">Stable identifier, used for settings and localized names (e.g. "drum-and-bass").</param>
/// <param name="EnglishName">The display name when no translation exists.</param>
/// <param name="Category">The shelf the genre sits on in the gallery.</param>
/// <param name="AccentColor">The genre's card and cover colour, 0xRRGGBB.</param>
/// <param name="Variants">The styles a song may be written in; each song picks one (e.g. 4/4 or a waltz).</param>
public sealed record MusicGenre(
    string Id,
    string EnglishName,
    GenreCategory Category,
    uint AccentColor,
    IReadOnlyList<MusicStyle> Variants);
