// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Text.RegularExpressions;
using FediaMorge.Music.Helpers.Generation;
using FediaMorge.Music.Helpers.Generation.Composition;
using FediaMorge.Music.Models.Generation;
using FediaMorge.SelfTest.Helpers;

namespace FediaMorge.SelfTest.Tests.Music;

/// <summary>Every generator style is readable, complete, and described in the document.</summary>
internal static partial class MusicStyleTests
{
    private const string DocumentPath = "docs/MUSIC-GENERATOR.md";
    private const int MinimumHooks = 3;
    private const string BassTokens = "RAOU53L4267-.";
    private const string CompingTokens = "XxRBO5123456789-.";
    private const string WobbleDigits = "012346";

    [SelfTest]
    public static void EveryGrooveFillAndProgressionParses()
    {
        ForEveryStyle((style, name) =>
        {
            foreach (var text in style.Grooves.Select(groove => groove.Pattern).Concat(style.FillPatterns))
            {
                foreach (var bar in PatternBars.Split(text))
                foreach (var (piece, steps) in new DrumPattern(bar).Rows)
                    Check.That(style.BarTicks % steps.Length == 0, $"{name}: {piece} row '{steps}' divides the bar");
            }

            foreach (var template in style.Progressions)
            {
                _ = new Progression(template, style, [0, 2, 4, 5, 7, 9, 11], MusicEngineConstants.OctaveSemitones * 4,
                    new Random(1));
            }
        });
    }

    [SelfTest]
    public static void EveryPhraseParses()
    {
        ForEveryStyle((style, name) =>
        {
            var hooks = style.Melody.Hooks.Select(text => HookParser.Parse(text, style.BarTicks)).ToList();
            foreach (var text in style.Melody.Licks.Concat(style.Riffs)) _ = HookParser.Parse(text, style.BarTicks);
            var singsTheme = style.Lead.Length > 0 && !style.AcidLead;
            Check.That(!singsTheme || hooks.Count >= MinimumHooks, $"{name} has {hooks.Count} hooks");
            Check.That(hooks.Select(hook => hook.Bars).Distinct().Count() <= 1, $"{name}: hooks of one length");
        });
    }

    [SelfTest]
    public static void EveryRhythmPatternUsesKnownTokens()
    {
        ForEveryStyle((style, name) =>
        {
            CheckTokens(style.BassPatterns, BassTokens, style.BarTicks, $"{name} bass");
            CheckTokens(style.CompingPatterns, CompingTokens, style.BarTicks, $"{name} comping");
            foreach (var wobble in style.WobblePatterns)
                Check.That(wobble.All(WobbleDigits.Contains), $"{name} wobble '{wobble}'");
        });
    }

    [SelfTest]
    public static void TheDocumentListsExactlyTheProgramsGenres()
    {
        var folder = new DirectoryInfo(AppContext.BaseDirectory);
        while (folder is not null && !File.Exists(Path.Combine(folder.FullName, DocumentPath))) folder = folder.Parent;
        Check.That(folder is not null, $"{DocumentPath} exists");
        var rows = GenreRow().Matches(File.ReadAllText(Path.Combine(folder!.FullName, DocumentPath)))
            .ToDictionary(match => match.Groups["id"].Value, match => int.Parse(match.Groups["styles"].Value));
        foreach (var genre in GenreCatalog.All)
        {
            Check.That(rows.Remove(genre.Id, out var styles), $"{genre.Id} is in {DocumentPath}");
            Check.Equal(genre.Variants.Count, styles, $"number of styles of {genre.Id} in {DocumentPath}");
        }

        Check.Equal("", string.Join(", ", rows.Keys), $"genres only in {DocumentPath}");
    }

    private static void CheckTokens(string[] patterns, string allowed, int barTicks, string name)
    {
        foreach (var bar in patterns.SelectMany(PatternBars.Split))
        {
            Check.That(bar.All(allowed.Contains), $"{name} '{bar}' uses known tokens");
            Check.That(barTicks % bar.Length == 0, $"{name} '{bar}' divides the bar");
        }
    }

    private static void ForEveryStyle(Action<MusicStyle, string> check)
    {
        foreach (var genre in GenreCatalog.All)
        {
            for (var index = 0; index < genre.Variants.Count; index++)
                check(genre.Variants[index], $"{genre.Id}[{index}]");
        }
    }

    /// <summary>A table row such as <c>| `techno` | Techno | 2 | ... |</c>.</summary>
    [GeneratedRegex(@"^\| `(?<id>[\w-]+)` \|[^|]+\| (?<styles>\d+) \|", RegexOptions.Multiline)]
    private static partial Regex GenreRow();
}
