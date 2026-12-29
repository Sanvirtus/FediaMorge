// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Translation.Interfaces;

/// <summary>Manages the offline OPUS-MT translation models on disk.</summary>
public interface ITranslationModelManager
{
    /// <summary>Folder that holds one sub-folder per model (<c>opus-mt-{src}-{tgt}</c>).</summary>
    string ModelsDirectory { get; }

    /// <summary>Raised after a model was downloaded or deleted.</summary>
    event EventHandler? ModelsChanged;

    /// <summary>All complete models in <see cref="ModelsDirectory" />.</summary>
    IReadOnlyList<TranslationModelInfo> GetInstalledModels();

    /// <summary>Direct model, or a two-step route through English; null when no installed models connect the languages.</summary>
    TranslationRoute? FindRoute(string sourceLanguage, string targetLanguage);

    /// <summary>False when it is known that OPUS-MT has no usable model for exactly this pair.</summary>
    bool IsOffered(string sourceLanguage, string targetLanguage);

    /// <summary>Approximate download size of the pairs; a model that serves several of them counts once.</summary>
    double EstimateDownloadGigabytes(IEnumerable<(string Source, string Target)> pairs);

    /// <summary>
    ///     Downloads the OPUS-MT model for a language pair, or reuses the files of an installed model that
    ///     also serves this pair.
    /// </summary>
    Task<TranslationModelInfo> DownloadAsync(
        string sourceLanguage,
        string targetLanguage,
        IProgress<double>? progress = null,
        CancellationToken cancellationToken = default);

    /// <summary>Deletes an installed model.</summary>
    Task DeleteAsync(TranslationModelInfo model, CancellationToken cancellationToken = default);
}
