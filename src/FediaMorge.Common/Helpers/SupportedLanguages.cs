// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT


namespace FediaMorge.Common.Helpers;

/// <summary>The 50 most widely spoken languages supported by the UI. English is the default and fallback.</summary>
public static class SupportedLanguages
{
    /// <summary>Culture name of the default (and fallback) language.</summary>
    public const string DefaultCode = "en";

    /// <summary>All supported languages, English first.</summary>
    public static IReadOnlyList<LanguageInfo> All { get; } =
    [
        Language("en", "English", "English"),
        Language("zh-Hans", "Chinese (Simplified)", "简体中文", "zh", ">>cmn_Hans<<", ">>zho_Hans<<"),
        Language("zh-Hant", "Chinese (Traditional)", "繁體中文", "zh", ">>cmn_Hant<<", ">>zho_Hant<<"),
        Language("hi", "Hindi", "हिन्दी"),
        Language("es", "Spanish", "Español"),
        Language("fr", "French", "Français"),
        Language("ar", "Arabic", "العربية"),
        Language("bn", "Bengali", "বাংলা"),
        Language("pt", "Portuguese", "Português", null, ">>pob<<", ">>por<<"),
        Language("ru", "Russian", "Русский"),
        Language("ur", "Urdu", "اردو"),
        Language("id", "Indonesian", "Bahasa Indonesia"),
        Language("de", "German", "Deutsch"),
        Language("ja", "Japanese", "日本語"),
        Language("pa", "Punjabi", "ਪੰਜਾਬੀ", null, ">>pan_Guru<<"),
        Language("mr", "Marathi", "मराठी"),
        Language("te", "Telugu", "తెలుగు"),
        Language("tr", "Turkish", "Türkçe"),
        Language("ta", "Tamil", "தமிழ்"),
        Language("vi", "Vietnamese", "Tiếng Việt"),
        Language("ko", "Korean", "한국어"),
        Language("it", "Italian", "Italiano"),
        Language("fa", "Persian", "فارسی", null, ">>pes<<"),
        Language("th", "Thai", "ไทย"),
        Language("gu", "Gujarati", "ગુજરાતી"),
        Language("pl", "Polish", "Polski"),
        Language("uk", "Ukrainian", "Українська"),
        Language("kn", "Kannada", "ಕನ್ನಡ"),
        Language("ml", "Malayalam", "മലയാളം"),
        Language("my", "Burmese", "မြန်မာ"),
        Language("sw", "Swahili", "Kiswahili"),
        Language("ha", "Hausa", "Hausa"),
        Language("nl", "Dutch", "Nederlands"),
        Language("ro", "Romanian", "Română"),
        Language("el", "Greek", "Ελληνικά"),
        Language("cs", "Czech", "Čeština"),
        Language("hu", "Hungarian", "Magyar"),
        Language("sv", "Swedish", "Svenska"),
        Language("he", "Hebrew", "עברית"),
        Language("da", "Danish", "Dansk"),
        Language("fi", "Finnish", "Suomi"),
        Language("nb", "Norwegian", "Norsk bokmål", "no", ">>nob<<"),
        Language("sk", "Slovak", "Slovenčina"),
        Language("bg", "Bulgarian", "Български"),
        Language("hr", "Croatian", "Hrvatski"),
        Language("sr-Latn", "Serbian", "Srpski", "sr", ">>srp_Cyrl<<"),
        Language("ms", "Malay", "Bahasa Melayu", null, ">>zlm_Latn<<"),
        Language("fil", "Filipino", "Filipino", "tl"),
        Language("am", "Amharic", "አማርኛ"),
        Language("az", "Azerbaijani", "Azərbaycan")
    ];

    /// <summary>English.</summary>
    public static LanguageInfo Default => All[0];

    /// <summary>Finds a language by culture name or model code ("de", "de-DE", "zh-Hans", "zh").</summary>
    public static LanguageInfo? Find(string? code)
    {
        if (string.IsNullOrWhiteSpace(code)) return null;
        return All.FirstOrDefault(language => string.Equals(language.Code, code, StringComparison.OrdinalIgnoreCase))
               ?? All.FirstOrDefault(language =>
                   string.Equals(language.ModelCode, code, StringComparison.OrdinalIgnoreCase))
               ?? All.FirstOrDefault(language =>
                   code.StartsWith(language.Code + "-", StringComparison.OrdinalIgnoreCase));
    }

    private static LanguageInfo Language(string code, string englishName, string nativeName, string? modelCode = null,
        params string[] targetTokens)
    {
        return new LanguageInfo(code, englishName, nativeName, modelCode ?? code, targetTokens);
    }
}
