// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Globalization;

namespace FediaMorge.Common.Helpers;

/// <summary>Normalizes the many ways containers and file names spell a language ("eng", "ger", "en-US", "pt-BR").</summary>
public static class LanguageCodes
{
    private const int TwoLetterCodeLength = 2;
    private const int ThreeLetterCodeLength = 3;

    // ISO 639-2/B ("bibliographic") codes differ from the 639-2/T codes .NET knows about.
    private static readonly Dictionary<string, string> BibliographicCodes = new(StringComparer.OrdinalIgnoreCase)
    {
        ["alb"] = "sq", ["arm"] = "hy", ["baq"] = "eu", ["bur"] = "my", ["chi"] = "zh", ["cze"] = "cs",
        ["dut"] = "nl", ["fre"] = "fr", ["geo"] = "ka", ["ger"] = "de", ["gre"] = "el", ["ice"] = "is",
        ["mac"] = "mk", ["mao"] = "mi", ["may"] = "ms", ["per"] = "fa", ["rum"] = "ro", ["slo"] = "sk",
        ["tib"] = "bo", ["wel"] = "cy", ["scc"] = "sr", ["scr"] = "hr", ["fil"] = "tl", ["nob"] = "no", ["nor"] = "no"
    };

    // Codes meaning "undetermined", "multiple" or "no linguistic content".
    private static readonly HashSet<string> NonLanguageCodes = new(StringComparer.OrdinalIgnoreCase)
        { "und", "mul", "zxx" };

    private static readonly Lazy<Dictionary<string, string>> ThreeLetterToTwoLetter = new(BuildThreeLetterMap);

    /// <summary>Returns a lowercase ISO 639-1 code ("en") for <paramref name="code" />, or null when unknown or undefined.</summary>
    public static string? Normalize(string? code)
    {
        if (string.IsNullOrWhiteSpace(code)) return null;
        var cleaned = code.Trim().Replace('_', '-');
        if (NonLanguageCodes.Contains(cleaned)) return null;

        var primarySubtag = cleaned.Split('-')[0];
        if (primarySubtag.Length == TwoLetterCodeLength && primarySubtag.All(char.IsAsciiLetter))
            return primarySubtag.ToLowerInvariant();
        if (primarySubtag.Length != ThreeLetterCodeLength) return null;

        if (BibliographicCodes.TryGetValue(primarySubtag, out var twoLetterCode)) return twoLetterCode;
        return ThreeLetterToTwoLetter.Value.TryGetValue(primarySubtag, out twoLetterCode) ? twoLetterCode : null;
    }

    /// <summary>ISO 639-2/T three-letter code for an ISO 639-1 code, e.g. "de" → "deu".</summary>
    public static string ToThreeLetter(string code)
    {
        try
        {
            return CultureInfo.GetCultureInfo(code).ThreeLetterISOLanguageName;
        }
        catch (CultureNotFoundException)
        {
            return code;
        }
    }

    private static Dictionary<string, string> BuildThreeLetterMap()
    {
        var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var culture in CultureInfo.GetCultures(CultureTypes.NeutralCultures))
        {
            var threeLetterCode = culture.ThreeLetterISOLanguageName;
            var twoLetterCode = culture.TwoLetterISOLanguageName;
            if (threeLetterCode.Length == ThreeLetterCodeLength && twoLetterCode.Length == TwoLetterCodeLength)
                map.TryAdd(threeLetterCode, twoLetterCode);
        }

        return map;
    }
}
