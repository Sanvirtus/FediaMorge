// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.ComponentModel;
using System.Globalization;
using System.Resources;
using FediaMorge.Common.Helpers;

namespace FediaMorge.Common.Services;

/// <summary>
///     Provides localized UI strings from <c>Localization/Strings*.resx</c>.
/// </summary>
/// <remarks>
///     Strings missing from a language's .resx automatically fall back to English (the neutral resources),
///     so partially translated languages still work. To add or improve a translation, edit
///     <c>Strings.&lt;culture&gt;.resx</c>; no code changes are needed.
/// </remarks>
public sealed class LocalizationService : ILocalizationService
{
    private static readonly ResourceManager Resources =
        new("FediaMorge.Common.Localization.Strings", typeof(LocalizationService).Assembly);

    /// <summary>Process-wide instance (UI markup extensions need static access).</summary>
    public static LocalizationService Instance { get; } = new();

    /// <inheritdoc />
    public CultureInfo Culture { get; private set; } = CultureInfo.GetCultureInfo(SupportedLanguages.DefaultCode);

    /// <inheritdoc />
    public bool IsRightToLeft => Culture.TextInfo.IsRightToLeft;

    /// <inheritdoc />
    public string this[string key] => Get(key);

    /// <inheritdoc />
    public event PropertyChangedEventHandler? PropertyChanged;

    /// <inheritdoc />
    public event EventHandler? LanguageChanged;

    /// <inheritdoc />
    public string Get(string key)
    {
        return Resources.GetString(key, Culture) ?? key;
    }

    /// <inheritdoc />
    public string Format(string key, params object?[] args)
    {
        return string.Format(Culture, Get(key), args);
    }

    /// <inheritdoc />
    public void SetLanguage(string? code)
    {
        var language = SupportedLanguages.Find(code) ?? SupportedLanguages.Default;
        var culture = CultureInfo.GetCultureInfo(language.Code);
        if (Equals(culture, Culture)) return;

        Culture = culture;
        CultureInfo.DefaultThreadCurrentUICulture = culture;
        CultureInfo.CurrentUICulture = culture;

        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Item[]"));
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Culture)));
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsRightToLeft)));
        LanguageChanged?.Invoke(this, EventArgs.Empty);
    }
}
