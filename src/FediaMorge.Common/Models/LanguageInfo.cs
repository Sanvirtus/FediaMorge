// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Globalization;

namespace FediaMorge.Common.Models;

/// <summary>A language FediaMorge can display its UI in and/or translate subtitles to.</summary>
/// <param name="Code">.NET culture name used for the <c>Strings.&lt;Code&gt;.resx</c> satellite resources.</param>
/// <param name="EnglishName">Name in English.</param>
/// <param name="NativeName">Name in the language itself (shown in the language picker).</param>
/// <param name="ModelCode">ISO 639-1 code used by OPUS-MT model names (opus-mt-{src}-{tgt}).</param>
/// <param name="TargetTokens">
///     Target-language tokens (e.g. "&gt;&gt;cmn_Hant&lt;&lt;") tried first for multilingual models; generic
///     "&gt;&gt;xx&lt;&lt;" / "&gt;&gt;xxx&lt;&lt;" tokens are always tried afterwards.
/// </param>
public sealed record LanguageInfo(
    string Code,
    string EnglishName,
    string NativeName,
    string ModelCode,
    IReadOnlyList<string> TargetTokens)
{
    /// <summary>"Deutsch — German" style label for pickers.</summary>
    public string DisplayName => EnglishName == NativeName ? NativeName : $"{NativeName} — {EnglishName}";

    /// <summary>True for Arabic, Hebrew, Persian, Urdu.</summary>
    public bool IsRightToLeft => CultureInfo.GetCultureInfo(Code).TextInfo.IsRightToLeft;

    /// <inheritdoc />
    public override string ToString()
    {
        return DisplayName;
    }
}
