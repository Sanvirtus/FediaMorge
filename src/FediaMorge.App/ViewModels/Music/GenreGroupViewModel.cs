// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.App.ViewModels.Music;

/// <summary>One shelf of the generator gallery: a category and its genres.</summary>
/// <param name="Name">The localized category name.</param>
/// <param name="Genres">The genre cards.</param>
public sealed record GenreGroupViewModel(string Name, IReadOnlyList<GenreCardViewModel> Genres);
