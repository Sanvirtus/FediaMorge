// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Translation.Helpers;

/// <summary>
///     Which OPUS-MT repository translates a language pair. Most are named after the pair ("opus-mt-en-de"); the rest
///     are listed here: newer models with other names, and models that serve a whole group of languages. Every listed
///     model was chosen by comparing real translations.
/// </summary>
internal static class OpusModelCatalog
{
    private const string PivotLanguage = "en";
    private const string DefaultPrefix = "opus-mt-";
    private const string LargePrefix = "opus-mt-tc-big-";
    private const string LargestPrefix = "opus-mt-tc-bible-big-";

    private const double DefaultGigabytes = 0.3;
    private const double LargeGigabytes = 0.47;
    private const double LargestGigabytes = 0.95;

    private const string RomanceToEnglish = "opus-mt-ROMANCE-en";
    private const string DravidianToEnglish = "opus-mt-dra-en";
    private const string SerboCroatianToEnglish = "opus-mt-tc-big-sh-en";
    private const string ManyToEnglish = "opus-mt-tc-bible-big-mul-deu_eng_nld";
    private const string EnglishToIndic = "opus-mt-en-inc";
    private const string EnglishToDravidian = "opus-mt-en-dra";
    private const string EnglishToSouthSlavic = "opus-mt-en-zls";
    private const string EnglishToMany = "opus-mt-en-mul";
    private const string EnglishToManyLarge = "opus-mt-tc-bible-big-deu_eng_fra_por_spa-mul";

    private static readonly Dictionary<string, string> ToEnglish = new(StringComparer.OrdinalIgnoreCase)
    {
        ["pt"] = RomanceToEnglish, ["ro"] = RomanceToEnglish,
        ["el"] = "opus-mt-tc-big-el-en", ["he"] = "opus-mt-tc-big-he-en", ["no"] = "opus-mt-tc-big-gmq-en",
        ["hr"] = SerboCroatianToEnglish, ["sr"] = SerboCroatianToEnglish,
        ["te"] = DravidianToEnglish, ["ta"] = DravidianToEnglish, ["gu"] = "opus-mt-inc-en",
        ["kn"] = ManyToEnglish, ["my"] = ManyToEnglish, ["ms"] = ManyToEnglish, ["sw"] = ManyToEnglish,
        ["am"] = ManyToEnglish
    };

    private static readonly Dictionary<string, string> FromEnglish = new(StringComparer.OrdinalIgnoreCase)
    {
        ["pt"] = "opus-mt-tc-big-en-pt", ["tr"] = "opus-mt-tc-big-en-tr", ["ko"] = "opus-mt-tc-big-en-ko",
        ["ja"] = "opus-tatoeba-en-ja", ["pl"] = "opus-mt-en-sla", ["no"] = "opus-mt-tc-big-en-gmq",
        ["hr"] = EnglishToSouthSlavic, ["sr"] = EnglishToSouthSlavic,
        ["bn"] = EnglishToIndic, ["pa"] = EnglishToIndic, ["gu"] = EnglishToIndic,
        ["te"] = EnglishToDravidian, ["ta"] = EnglishToDravidian, ["kn"] = EnglishToDravidian,
        ["th"] = EnglishToMany, ["ms"] = EnglishToMany, ["am"] = EnglishToMany,
        ["fa"] = EnglishToManyLarge
    };

    /// <summary>English pairs for which OPUS-MT has no model of usable quality.</summary>
    private static readonly HashSet<(string Source, string Target)> Unavailable =
        [("fa", PivotLanguage), (PivotLanguage, "my")];

    /// <summary>False when it is known that no usable model exists for the pair.</summary>
    public static bool IsOffered(string source, string target)
    {
        return source != target && !Unavailable.Contains((source, target));
    }

    /// <summary>Repository name for a pair of model codes, e.g. ("en", "pl") → "opus-mt-en-sla".</summary>
    public static string RepositoryFor(string source, string target)
    {
        string? repository = null;
        if (target == PivotLanguage) ToEnglish.TryGetValue(source, out repository);
        else if (source == PivotLanguage) FromEnglish.TryGetValue(target, out repository);
        return repository ?? $"{DefaultPrefix}{source}-{target}";
    }

    /// <summary>Approximate download size of the pair's model.</summary>
    public static double EstimateGigabytes(string source, string target)
    {
        var repository = RepositoryFor(source, target);
        if (repository.StartsWith(LargestPrefix, StringComparison.Ordinal)) return LargestGigabytes;
        return repository.StartsWith(LargePrefix, StringComparison.Ordinal) ? LargeGigabytes : DefaultGigabytes;
    }
}
