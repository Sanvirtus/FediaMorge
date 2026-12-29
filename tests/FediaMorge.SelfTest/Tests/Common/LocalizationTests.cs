// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Collections;
using System.Globalization;
using System.Resources;
using System.Text.RegularExpressions;
using FediaMorge.Common.Helpers;
using FediaMorge.Common.Services;
using FediaMorge.SelfTest.Helpers;

namespace FediaMorge.SelfTest.Tests.Common;

/// <summary>Checks that the 50 UI languages load, are complete and keep the placeholders of the English text.</summary>
internal static partial class LocalizationTests
{
    private const string TranslatedKey = "Main_Open";
    private const string ResourceBaseName = "FediaMorge.Common.Localization.Strings";

    [SelfTest]
    public static void ExactlyFiftyLanguagesWithEnglishFirst()
    {
        Check.Equal(50, SupportedLanguages.All.Count, "language count");
        Check.Equal("en", SupportedLanguages.All[0].Code, "default language");
        Check.Equal(50, SupportedLanguages.All.Select(language => language.Code).Distinct().Count(), "unique codes");
    }

    [SelfTest]
    public static void EveryLanguageLoadsItsOwnStrings()
    {
        var localization = LocalizationService.Instance;
        localization.SetLanguage("en");
        var english = localization.Get(TranslatedKey);

        foreach (var language in SupportedLanguages.All.Skip(1))
        {
            localization.SetLanguage(language.Code);
            Check.That(localization.Get(TranslatedKey) != english,
                $"{language.Code}: '{TranslatedKey}' is not translated");
        }

        localization.SetLanguage("en");
    }

    [SelfTest]
    public static void EveryLanguageIsComplete()
    {
        var english = LoadStrings(CultureInfo.InvariantCulture);
        foreach (var language in SupportedLanguages.All.Skip(1))
        {
            var translated = LoadStrings(CultureInfo.GetCultureInfo(language.Code));
            var missing = english.Keys.Where(key => string.IsNullOrWhiteSpace(translated.GetValueOrDefault(key)))
                .ToList();
            Check.That(missing.Count == 0, $"{language.Code}: missing strings: {string.Join(", ", missing)}");
        }
    }

    [SelfTest]
    public static void TranslationsKeepThePlaceholders()
    {
        var english = LoadStrings(CultureInfo.InvariantCulture);
        foreach (var language in SupportedLanguages.All.Skip(1))
        {
            var translated = LoadStrings(CultureInfo.GetCultureInfo(language.Code));
            foreach (var (key, text) in translated)
                Check.Equal(Placeholders(english[key]), Placeholders(text),
                    $"{language.Code}: placeholders of '{key}'");
        }
    }

    [SelfTest]
    public static void RightToLeftLanguagesAreDetected()
    {
        var rightToLeft = SupportedLanguages.All.Where(language => language.IsRightToLeft)
            .Select(language => language.Code).Order().ToArray();
        Check.Equal("ar,fa,he,ur", string.Join(',', rightToLeft), "right-to-left languages");
    }

    private static string Placeholders(string text)
    {
        return string.Join(' ', PlaceholderPattern().Matches(text).Select(match => match.Value).Distinct().Order());
    }

    /// <summary>The strings defined in exactly this culture's resource file (no fallback).</summary>
    private static Dictionary<string, string> LoadStrings(CultureInfo culture)
    {
        var manager = new ResourceManager(ResourceBaseName, typeof(LocalizationService).Assembly);
        var set = manager.GetResourceSet(culture, true, false);
        return set is null
            ? []
            : set.Cast<DictionaryEntry>().ToDictionary(entry => (string)entry.Key, entry => (string)entry.Value!);
    }

    [GeneratedRegex(@"\{\d+[^}]*\}")]
    private static partial Regex PlaceholderPattern();
}
