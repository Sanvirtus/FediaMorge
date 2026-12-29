// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Translation.Models;

/// <summary>The chain of models used to translate between two languages (1 step, or 2 when pivoting through English).</summary>
/// <param name="Steps">Models applied in order.</param>
/// <param name="TargetLanguage">The final target language (used to choose target tokens for multilingual models).</param>
public sealed record TranslationRoute(IReadOnlyList<TranslationModelInfo> Steps, string TargetLanguage);
