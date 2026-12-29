// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Text.Json;

namespace FediaMorge.Translation.Helpers;

/// <summary>
///     Maps SentencePiece pieces to model token ids (vocab.json) and back. OPUS-MT models usually share one
///     vocabulary; models with separate vocabularies ship an extra target_vocab.json.
/// </summary>
internal sealed class MarianVocabulary
{
    private const string UnknownToken = "<unk>";
    private const string TargetTokenPrefix = ">>";
    private const string TargetTokenSuffix = "<<";

    private readonly Dictionary<string, int> _sourceIds;
    private readonly string[] _targetPieces;

    private MarianVocabulary(Dictionary<string, int> sourceIds, Dictionary<string, int> targetIds)
    {
        _sourceIds = sourceIds;
        _targetPieces = new string[targetIds.Values.Max() + 1];
        foreach (var (piece, id) in targetIds) _targetPieces[id] = piece;
        UnknownId = sourceIds.GetValueOrDefault(UnknownToken, 1);
    }

    /// <summary>Id of the unknown token.</summary>
    public int UnknownId { get; }

    /// <summary>True when the vocabulary contains language tokens like "&gt;&gt;fra&lt;&lt;" (multilingual model).</summary>
    public bool HasTargetLanguageTokens => _sourceIds.Keys.Any(IsTargetLanguageToken);

    /// <summary>Loads vocab.json (and target_vocab.json when present) from a model folder.</summary>
    /// <remarks>
    ///     English → Korean was published with the target vocabulary only. Its source ids are the piece numbers of
    ///     source.spm, which is used when the vocabulary does not know most source pieces.
    /// </remarks>
    public static async Task<MarianVocabulary> LoadAsync(string modelDirectory, SentencePieceModel sourceModel,
        CancellationToken cancellationToken)
    {
        var sourceIds = await ReadVocabularyAsync(Path.Combine(modelDirectory, "vocab.json"), cancellationToken)
            .ConfigureAwait(false);
        var targetPath = Path.Combine(modelDirectory, "target_vocab.json");
        var targetIds = File.Exists(targetPath)
            ? await ReadVocabularyAsync(targetPath, cancellationToken).ConfigureAwait(false)
            : sourceIds;
        if (sourceModel.Pieces.Count(sourceIds.ContainsKey) * 2 < sourceModel.Pieces.Count)
        {
            sourceIds = sourceModel.Pieces.Index().DistinctBy(piece => piece.Item)
                .ToDictionary(piece => piece.Item, piece => piece.Index);
        }

        return new MarianVocabulary(sourceIds, targetIds);
    }

    /// <summary>Source-side id of a piece (unknown pieces map to &lt;unk&gt;).</summary>
    public int ToSourceId(string piece)
    {
        return _sourceIds.GetValueOrDefault(piece, UnknownId);
    }

    /// <summary>Target-side piece of an id.</summary>
    public string? ToTargetPiece(int id)
    {
        return id >= 0 && id < _targetPieces.Length ? _targetPieces[id] : null;
    }

    /// <summary>Returns the first candidate token that exists in the vocabulary.</summary>
    public int? FindTargetLanguageToken(IEnumerable<string> candidates)
    {
        foreach (var candidate in candidates)
        {
            if (_sourceIds.TryGetValue(candidate, out var id))
                return id;
        }

        return null;
    }

    /// <summary>True for tokens like "&gt;&gt;deu&lt;&lt;".</summary>
    public static bool IsTargetLanguageToken(string piece)
    {
        return piece.StartsWith(TargetTokenPrefix, StringComparison.Ordinal) &&
               piece.EndsWith(TargetTokenSuffix, StringComparison.Ordinal);
    }

    private static async Task<Dictionary<string, int>> ReadVocabularyAsync(string path,
        CancellationToken cancellationToken)
    {
        var stream = File.OpenRead(path);
        await using var streamScope = stream.ConfigureAwait(false); // never resume on the caller's (UI) thread
        return await JsonSerializer
                   .DeserializeAsync<Dictionary<string, int>>(stream, cancellationToken: cancellationToken)
                   .ConfigureAwait(false)
               ?? throw new InvalidDataException($"{Path.GetFileName(path)} is empty.");
    }
}
