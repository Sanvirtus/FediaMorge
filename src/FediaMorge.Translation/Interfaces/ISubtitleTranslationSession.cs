// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Translation.Interfaces;

/// <summary>A running, position-aware subtitle translation for the player.</summary>
public interface ISubtitleTranslationSession : IDisposable
{
    /// <summary>The original cues (timestamps are shared with the translation).</summary>
    IReadOnlyList<SubtitleCue> Cues { get; }

    /// <summary>Number of cues translated so far.</summary>
    int TranslatedCount { get; }

    /// <summary>True when every cue has been translated.</summary>
    bool IsCompleted { get; }

    /// <summary>Raised (on a background thread) whenever a cue finished translating.</summary>
    event EventHandler? Progressed;

    /// <summary>Raised (on a background thread) if translation fails.</summary>
    event EventHandler<Exception>? Failed;

    /// <summary>Tells the session where playback is, so nearby cues are translated first.</summary>
    void UpdatePosition(TimeSpan position);

    /// <summary>
    ///     Translated text visible at <paramref name="position" />; <paramref name="pending" /> is true while a visible
    ///     cue is still being translated.
    /// </summary>
    string? GetTextAt(TimeSpan position, out bool pending);

    /// <summary>All cues with translated text (untranslated cues keep their original text).</summary>
    IReadOnlyList<SubtitleCue> GetTranslatedCues();
}
