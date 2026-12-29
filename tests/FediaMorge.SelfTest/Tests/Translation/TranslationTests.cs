// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Diagnostics;
using FediaMorge.SelfTest.Helpers;
using FediaMorge.Translation.Helpers;
using FediaMorge.Translation.Services;

namespace FediaMorge.SelfTest.Tests.Translation;

/// <summary>End-to-end checks of the pure C# translation engine against a real OPUS-MT model.</summary>
internal static class TranslationTests
{
    private const string ModelVariable = "FEDIAMORGE_TEST_MODEL";

    [SelfTest]
    public static async Task TokenizerSplitsIntoKnownPieces()
    {
        var directory = RequireModel();
        var model = await SentencePieceModel.LoadAsync(Path.Combine(directory, "source.spm"), CancellationToken.None);
        var pieces = new SentencePieceTokenizer(model).Encode("Hello world");
        Console.WriteLine("      pieces: " + string.Join(" | ", pieces));
        Check.That(pieces.Count >= 2, "expected at least two pieces");
        Check.That(pieces[0].StartsWith(SentencePieceTokenizer.WordBoundary),
            "first piece should start with the word boundary");
    }

    [SelfTest]
    public static async Task TranslatesEnglishToGerman()
    {
        var directory = RequireModel();
        var info = new TranslationModelInfo("en", "de", directory, 0);
        var stopwatch = Stopwatch.StartNew();
        using var translator = await MarianTranslator.LoadAsync(info, [], CancellationToken.None);
        Console.WriteLine($"      model loaded in {stopwatch.ElapsedMilliseconds} ms");

        foreach (var sentence in new[] { "Hello, how are you?", "The weather is nice today.", "I love this movie." })
        {
            stopwatch.Restart();
            var german = await translator.TranslateAsync(sentence);
            Console.WriteLine($"      \"{sentence}\" → \"{german}\" ({stopwatch.ElapsedMilliseconds} ms)");
            Check.That(german.Length > 0 && german != sentence, "translation should be non-empty and different");
        }
    }

    [SelfTest]
    public static async Task TranslatesSubtitleCuesKeepingTimestampsAndLayout()
    {
        var service = CreateServiceForTestModel();
        SubtitleCue[] cues =
        [
            new(TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(3), "- Where are you going?\n- Home."),
            new(TimeSpan.FromSeconds(4), TimeSpan.FromSeconds(6.5), "<i>The weather is nice\ntoday.</i>")
        ];

        var translated = await service.TranslateCuesAsync(cues, "en", "de");
        foreach (var cue in translated)
            Console.WriteLine($"      {cue.Start}–{cue.End}: {cue.Text.Replace('\n', '/')}");
        Check.Equal(cues[0].Start, translated[0].Start, "start kept");
        Check.Equal(cues[1].End, translated[1].End, "end kept");
        Check.That(translated[0].Text.StartsWith("- ") && translated[0].Text.Contains("\n- "), "dialogue layout kept");
        Check.That(translated[1].Text.StartsWith("<i>") && translated[1].Text.EndsWith("</i>"), "italics kept");
    }

    [SelfTest]
    public static async Task RealTimeSessionTranslatesAroundPlaybackPosition()
    {
        var service = CreateServiceForTestModel();
        var cues = Enumerable.Range(0, 6)
            .Select(index => new SubtitleCue(TimeSpan.FromSeconds(index * 2), TimeSpan.FromSeconds(index * 2 + 1.5),
                $"This is sentence number {index + 1}."))
            .ToList();

        using var session = service.StartSession(cues, "en", "de");
        session.UpdatePosition(TimeSpan.FromSeconds(8.5)); // viewer jumped to cue 5
        var deadline = DateTime.UtcNow.AddSeconds(60);
        while (!session.IsCompleted && DateTime.UtcNow < deadline) await Task.Delay(50);

        var text = session.GetTextAt(TimeSpan.FromSeconds(8.5), out var pending);
        Console.WriteLine($"      at 8.5 s: {text}");
        Check.That(session.IsCompleted, "all cues translated");
        Check.That(!pending && text is not null && text != cues[4].Text, "visible cue is translated");
    }

    private static LocalTranslationService CreateServiceForTestModel()
    {
        var modelDirectory = RequireModel();
        TestServices.Settings.Current.TranslationModelsDirectory = Path.GetDirectoryName(modelDirectory);
        return new LocalTranslationService(TestServices.Models);
    }

    private static string RequireModel()
    {
        var directory = Environment.GetEnvironmentVariable(ModelVariable);
        if (string.IsNullOrEmpty(directory) || !Directory.Exists(directory))
            throw new SelfTestSkippedException($"set {ModelVariable} to an OPUS-MT model folder");
        return directory;
    }
}
