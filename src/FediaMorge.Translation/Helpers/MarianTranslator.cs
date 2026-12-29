// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Translation.Helpers;

/// <summary>
///     Offline translation with an OPUS-MT model: SentencePiece tokenization → Marian transformer → greedy decoding.
///     One instance translates one sentence at a time (calls are serialized).
/// </summary>
internal sealed class MarianTranslator : ITextTranslator
{
    private const int MaximumSourceTokens = 500;
    private static readonly string[] CheckpointFileNames = ["model.safetensors", "pytorch_model.bin"];
    private readonly SemaphoreSlim _inferenceLock = new(1, 1);

    private readonly MarianModel _model;
    private readonly int? _targetLanguageTokenId;
    private readonly SentencePieceTokenizer _tokenizer;
    private readonly MarianVocabulary _vocabulary;

    private MarianTranslator(TranslationModelInfo info, MarianModel model, SentencePieceTokenizer tokenizer,
        MarianVocabulary vocabulary, int? targetLanguageTokenId)
    {
        SourceLanguage = info.SourceLanguage;
        TargetLanguage = info.TargetLanguage;
        _model = model;
        _tokenizer = tokenizer;
        _vocabulary = vocabulary;
        _targetLanguageTokenId = targetLanguageTokenId;
    }

    /// <inheritdoc />
    public string SourceLanguage { get; }

    /// <inheritdoc />
    public string TargetLanguage { get; }

    /// <inheritdoc />
    public async Task<string> TranslateAsync(string text, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(text)) return text;
        await _inferenceLock.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            return await Task.Run(() => Translate(text, cancellationToken), cancellationToken).ConfigureAwait(false);
        }
        finally
        {
            _inferenceLock.Release();
        }
    }

    /// <inheritdoc />
    public void Dispose()
    {
        _inferenceLock.Dispose();
    }

    /// <summary>Loads a model folder; <paramref name="targetLanguageTokens" /> selects the language of multilingual models.</summary>
    public static async Task<MarianTranslator> LoadAsync(TranslationModelInfo info,
        IEnumerable<string> targetLanguageTokens, CancellationToken cancellationToken)
    {
        var directory = info.DirectoryPath;
        var checkpoint = CheckpointFileNames.Select(name => Path.Combine(directory, name)).FirstOrDefault(File.Exists)
                         ?? throw new FileNotFoundException(
                             "No model weights (model.safetensors or pytorch_model.bin) found.", directory);

        var model = await MarianModel.LoadAsync(directory, checkpoint, cancellationToken).ConfigureAwait(false);
        var sourcePieces = await SentencePieceModel.LoadAsync(Path.Combine(directory, "source.spm"), cancellationToken)
            .ConfigureAwait(false);
        var vocabulary = await MarianVocabulary.LoadAsync(directory, sourcePieces, cancellationToken)
            .ConfigureAwait(false);
        var targetToken = vocabulary.HasTargetLanguageTokens
            ? vocabulary.FindTargetLanguageToken(targetLanguageTokens)
            : null;
        return new MarianTranslator(info, model, new SentencePieceTokenizer(sourcePieces), vocabulary, targetToken);
    }

    private string Translate(string text, CancellationToken cancellationToken)
    {
        var sourceIds = ToSourceIds(text);
        var targetIds = GreedyDecoder.Decode(_model, sourceIds, cancellationToken);
        var pieces = targetIds
            .Where(id => id != _vocabulary.UnknownId)
            .Select(_vocabulary.ToTargetPiece)
            .OfType<string>()
            .Where(piece => !MarianVocabulary.IsTargetLanguageToken(piece));
        return SentencePieceTokenizer.Decode(pieces);
    }

    /// <summary>[optional target-language token] + piece ids + end-of-sentence.</summary>
    private int[] ToSourceIds(string text)
    {
        var ids = new List<int>();
        if (_targetLanguageTokenId is { } languageToken) ids.Add(languageToken);
        ids.AddRange(_tokenizer.Encode(text).Take(MaximumSourceTokens).Select(_vocabulary.ToSourceId));
        ids.Add(_model.Config.EndOfSentenceTokenId);
        return ids.ToArray();
    }
}
