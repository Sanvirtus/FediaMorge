// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Collections.Concurrent;
using FediaMorge.Subtitles.Helpers;

namespace FediaMorge.Translation.Helpers;

/// <summary>
///     Translates cue text while keeping subtitle layout: dialogue lines are translated per speaker, wrapped lines are
///     joined first and re-wrapped afterwards. Identical segments (common in subtitles) are translated only once.
/// </summary>
internal sealed class SubtitleCueTranslator(Func<string, CancellationToken, Task<string>> translateText)
{
    private readonly ConcurrentDictionary<string, string> _memory = new(StringComparer.Ordinal);

    /// <summary>Returns the translated cue text.</summary>
    public async Task<string> TranslateAsync(string cueText, CancellationToken cancellationToken)
    {
        var prepared = SubtitleTextProcessor.Prepare(cueText);
        var translatedSegments = new List<string>(prepared.Segments.Count);
        foreach (var segment in prepared.Segments)
        {
            var translatedSentences = new List<string>();
            foreach (var sentence in SentenceSplitter.Split(segment))
            {
                translatedSentences.Add(await TranslateSentenceAsync(sentence, cancellationToken)
                    .ConfigureAwait(false));
            }

            translatedSegments.Add(string.Join(' ', translatedSentences));
        }

        return SubtitleTextProcessor.Restore(prepared, translatedSegments);
    }

    private async Task<string> TranslateSentenceAsync(string sentence, CancellationToken cancellationToken)
    {
        if (_memory.TryGetValue(sentence, out var translated)) return translated;
        translated = await translateText(sentence, cancellationToken).ConfigureAwait(false);
        _memory[sentence] = translated;
        return translated;
    }
}
