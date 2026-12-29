// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Common.Helpers;
using FediaMorge.Translation.Helpers;

namespace FediaMorge.Translation.Services;

/// <summary>
///     Offline translation built on FediaMorge's own Marian transformer implementation. Loaded models are cached;
///     language pairs without a direct model are translated through English.
/// </summary>
public sealed class LocalTranslationService(ITranslationModelManager models) : ILocalTranslationService, IDisposable
{
    private const int MaximumCachedModels = 3; // an OPUS-MT model needs roughly 0.3 to 1.4 GB of RAM
    private const string SerbianModelCode = "sr"; // the app offers Serbian in Latin script
    private readonly Lock _cacheLock = new();

    private readonly Dictionary<string, Task<MarianTranslator>> _loadedModels = new(StringComparer.OrdinalIgnoreCase);

    /// <inheritdoc />
    public void Dispose()
    {
        lock (_cacheLock)
        {
            foreach (var loading in _loadedModels.Values.Where(task => task.IsCompletedSuccessfully))
                loading.Result.Dispose();
            _loadedModels.Clear();
        }
    }

    /// <inheritdoc />
    public bool CanTranslate(string sourceLanguage, string targetLanguage)
    {
        return models.FindRoute(sourceLanguage, targetLanguage) is not null;
    }

    /// <inheritdoc />
    public async Task<string> TranslateAsync(string text, string sourceLanguage, string targetLanguage,
        CancellationToken cancellationToken = default)
    {
        var route = models.FindRoute(sourceLanguage, targetLanguage)
                    ?? throw new ConversionException(
                        $"No offline translation model for {sourceLanguage} → {targetLanguage} is installed.");

        var current = text;
        foreach (var step in route.Steps)
        {
            // Only the last step produces the final language; the one before it translates into English.
            var stepLanguage = step == route.Steps[^1] ? route.TargetLanguage : step.TargetLanguage;
            var translator = await GetTranslatorAsync(step, stepLanguage, cancellationToken)
                .ConfigureAwait(false);
            current = await translator.TranslateAsync(current, cancellationToken).ConfigureAwait(false);
        }

        return TranslationModelManager.ToModelCode(targetLanguage) == SerbianModelCode
            ? SerbianTransliterator.ToLatin(current)
            : current;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<SubtitleCue>> TranslateCuesAsync(
        IReadOnlyList<SubtitleCue> cues,
        string sourceLanguage,
        string targetLanguage,
        IProgress<double>? progress = null,
        CancellationToken cancellationToken = default)
    {
        var cueTranslator = CreateCueTranslator(sourceLanguage, targetLanguage);
        var translated = new List<SubtitleCue>(cues.Count);
        for (var cueIndex = 0; cueIndex < cues.Count; cueIndex++)
        {
            var text = await cueTranslator.TranslateAsync(cues[cueIndex].Text, cancellationToken).ConfigureAwait(false);
            translated.Add(cues[cueIndex] with { Text = text }); // timestamps are kept exactly
            progress?.Report((double)(cueIndex + 1) / cues.Count);
        }

        return translated;
    }

    /// <inheritdoc />
    public ISubtitleTranslationSession StartSession(IReadOnlyList<SubtitleCue> cues, string sourceLanguage,
        string targetLanguage)
    {
        return new SubtitleTranslationSession(cues, CreateCueTranslator(sourceLanguage, targetLanguage));
    }

    private SubtitleCueTranslator CreateCueTranslator(string sourceLanguage, string targetLanguage)
    {
        return new SubtitleCueTranslator((text, cancellationToken) =>
            TranslateAsync(text, sourceLanguage, targetLanguage, cancellationToken));
    }

    /// <summary>
    ///     Loads a model once; concurrent callers share the same loading task. Loading is not tied to any caller's
    ///     cancellation token, so one cancelled request cannot leave a cancelled task in the cache.
    /// </summary>
    private async Task<MarianTranslator> GetTranslatorAsync(TranslationModelInfo model, string finalTargetLanguage,
        CancellationToken cancellationToken)
    {
        var cacheKey = $"{model.DirectoryPath}|{finalTargetLanguage}";
        Task<MarianTranslator> loading;
        lock (_cacheLock)
        {
            if (!_loadedModels.TryGetValue(cacheKey, out loading!) || loading.IsFaulted)
            {
                EvictIfFull();
                loading = MarianTranslator.LoadAsync(model, TargetTokenCandidates(finalTargetLanguage),
                    CancellationToken.None);
                _loadedModels[cacheKey] = loading;
            }
        }

        return await loading.WaitAsync(cancellationToken).ConfigureAwait(false);
    }

    private void EvictIfFull()
    {
        if (_loadedModels.Count < MaximumCachedModels) return;
        var (oldestKey, oldestTask) = _loadedModels.First();
        _loadedModels.Remove(oldestKey);
        if (oldestTask.IsCompletedSuccessfully) oldestTask.Result.Dispose();
    }

    /// <summary>
    ///     Language tokens multilingual models may expect, most specific first (">>cmn_Hant&lt;&lt;", ">>deu&lt;&lt;",
    ///     ">>de&lt;&lt;").
    /// </summary>
    private static IEnumerable<string> TargetTokenCandidates(string targetLanguage)
    {
        var language = SupportedLanguages.Find(targetLanguage);
        var modelCode = language?.ModelCode ?? targetLanguage;
        var explicitTokens = language?.TargetTokens ?? [];
        return explicitTokens.Concat([$">>{LanguageCodes.ToThreeLetter(modelCode)}<<", $">>{modelCode}<<"]);
    }
}
