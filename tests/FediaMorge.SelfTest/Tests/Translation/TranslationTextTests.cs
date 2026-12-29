// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Common.Helpers;
using FediaMorge.SelfTest.Helpers;
using FediaMorge.Translation.Helpers;

namespace FediaMorge.SelfTest.Tests.Translation;

/// <summary>Text handling around the translation models; needs no downloaded model.</summary>
internal static class TranslationTextTests
{
    private const string EnglishCode = "en";

    [SelfTest]
    public static void SplitsSentencesButNotAbbreviations()
    {
        CheckSentences("Where are you going? I need your help.", "Where are you going?", "I need your help.");
        CheckSentences("Mr. Smith left. He was tired.", "Mr. Smith left.", "He was tired.");
        CheckSentences("Well... I don't know.", "Well... I don't know.");
        CheckSentences("It costs 3.50 dollars.", "It costs 3.50 dollars.");
        CheckSentences("Куда ты идёшь? Мне нужна помощь!", "Куда ты идёшь?", "Мне нужна помощь!");
        CheckSentences("どこに行くの？助けて。", "どこに行くの？", "助けて。");
        CheckSentences("Πού πας; Χρειάζομαι βοήθεια.", "Πού πας;", "Χρειάζομαι βοήθεια.");
        CheckSentences("No", "No");
    }

    [SelfTest]
    public static async Task CuesAreTranslatedSentenceBySentence()
    {
        var sentences = new List<string>();
        var translator = new SubtitleCueTranslator((sentence, _) =>
        {
            sentences.Add(sentence);
            return Task.FromResult(sentence.ToUpperInvariant());
        });
        var text = await translator.TranslateAsync("Go away! I mean\nit.", CancellationToken.None);
        Check.Equal("GO AWAY! I MEAN IT.", text, "sentences are joined again");
        Check.Equal(2, sentences.Count, "each sentence is translated on its own");
    }

    [SelfTest]
    public static void SerbianIsWrittenInLatin()
    {
        Check.Equal("Treba mi tvoja pomoć, Ljubice!", SerbianTransliterator.ToLatin("Треба ми твоја помоћ, Љубице!"),
            "Cyrillic becomes Latin");
    }

    [SelfTest]
    public static void BytePiecesBecomeCharacters()
    {
        string[] pieces = ["▁", "<0xE8>", "<0xAD>", "<0xA6>", "<0xE5><0xAF>", "<0x9F>", "▁OK"];
        Check.Equal("警察 OK", SentencePieceTokenizer.Decode(pieces),
            "bytes are joined to characters");
    }

    [SelfTest]
    public static void EveryLanguageHasAModel()
    {
        var missing = SupportedLanguages.All.Select(language => language.ModelCode).Distinct()
            .Where(code => code != EnglishCode)
            .SelectMany(code => new[] { (Source: code, Target: EnglishCode), (Source: EnglishCode, Target: code) })
            .Where(pair => !OpusModelCatalog.IsOffered(pair.Source, pair.Target)).ToList();
        var missingNames = missing.Select(pair => $"{pair.Source}-{pair.Target}").Order(StringComparer.Ordinal);
        Check.Equal("en-my fa-en", string.Join(' ', missingNames),
            "only the known gaps remain");
        Check.Equal("opus-mt-en-de", OpusModelCatalog.RepositoryFor(EnglishCode, "de"), "default name");
        Check.Equal("opus-mt-en-sla", OpusModelCatalog.RepositoryFor(EnglishCode, "pl"), "listed name");
    }

    private static void CheckSentences(string text, params string[] expected)
    {
        Check.Equal(string.Join(" | ", expected), string.Join(" | ", SentenceSplitter.Split(text)), text);
    }
}
