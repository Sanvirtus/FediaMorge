// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Translation.Interfaces;

/// <summary>Offline machine translation of text and subtitles (no network, no external services).</summary>
public interface ILocalTranslationService
{
    /// <summary>True when installed models can translate between the two languages (directly or via English).</summary>
    bool CanTranslate(string sourceLanguage, string targetLanguage);

    /// <summary>Translates plain text.</summary>
    Task<string> TranslateAsync(string text, string sourceLanguage, string targetLanguage,
        CancellationToken cancellationToken = default);

    /// <summary>Translates every cue while preserving the exact timestamps.</summary>
    Task<IReadOnlyList<SubtitleCue>> TranslateCuesAsync(
        IReadOnlyList<SubtitleCue> cues,
        string sourceLanguage,
        string targetLanguage,
        IProgress<double>? progress = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    ///     Starts a background translation that prioritizes the cues around the current playback position
    ///     (used for real-time translation in the player).
    /// </summary>
    ISubtitleTranslationSession StartSession(IReadOnlyList<SubtitleCue> cues, string sourceLanguage,
        string targetLanguage);
}
