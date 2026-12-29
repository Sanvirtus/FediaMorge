// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.ComponentModel;
using System.Globalization;

namespace FediaMorge.Common.Interfaces;

/// <summary>Provides localized UI strings for the 50 supported languages.</summary>
public interface ILocalizationService : INotifyPropertyChanged
{
    /// <summary>The active UI culture.</summary>
    CultureInfo Culture { get; }

    /// <summary>True for right-to-left languages (Arabic, Hebrew, Persian, Urdu).</summary>
    bool IsRightToLeft { get; }

    /// <summary>Indexer used by UI bindings: <c>Loc["Main_Open"]</c>.</summary>
    string this[string key] { get; }

    /// <summary>Raised after the UI language changed.</summary>
    event EventHandler? LanguageChanged;

    /// <summary>Returns the string for <paramref name="key" /> (English fallback, or the key itself if unknown).</summary>
    string Get(string key);

    /// <summary>Formats the localized string with culture-aware formatting.</summary>
    string Format(string key, params object?[] args);

    /// <summary>Switches the UI language; unknown codes fall back to English.</summary>
    void SetLanguage(string? code);
}
