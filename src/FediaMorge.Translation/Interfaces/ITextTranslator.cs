// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Translation.Interfaces;

/// <summary>Translates plain text in one fixed language direction.</summary>
public interface ITextTranslator : IDisposable
{
    /// <summary>Source language (ISO 639-1).</summary>
    string SourceLanguage { get; }

    /// <summary>Target language (ISO 639-1).</summary>
    string TargetLanguage { get; }

    /// <summary>Translates one sentence or short paragraph.</summary>
    Task<string> TranslateAsync(string text, CancellationToken cancellationToken = default);
}
