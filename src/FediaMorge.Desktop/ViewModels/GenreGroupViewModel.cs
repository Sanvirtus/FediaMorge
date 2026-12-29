// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Desktop.ViewModels;

/// <summary>A shelf of the gallery: a category and its genres.</summary>
public sealed record GenreGroupViewModel(string Name, IReadOnlyList<GenreCardViewModel> Genres);
