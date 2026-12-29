// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Common.Helpers;
using FediaMorge.Translation.Helpers;

namespace FediaMorge.Translation.Services;

/// <summary>
///     Manages OPUS-MT models on disk. Each model lives in <c>&lt;ModelsDirectory&gt;/opus-mt-{src}-{tgt}</c> and
///     contains config.json, vocab.json, source.spm, target.spm and model weights.
/// </summary>
public sealed class TranslationModelManager(ISettingsService settings, HttpClient httpClient) : ITranslationModelManager
{
    private const string FolderPrefix = "opus-mt-";
    private const string PivotLanguage = "en";
    private const string PairRepository = "opus-mt-{src}-{tgt}"; // the part of the address the catalog can replace
    private static readonly string[] RequiredFiles = ["config.json", "vocab.json", "source.spm", "target.spm"];
    private static readonly string[] WeightFiles = ["model.safetensors", "pytorch_model.bin"];

    /// <inheritdoc />
    public string ModelsDirectory =>
        string.IsNullOrWhiteSpace(settings.Current.TranslationModelsDirectory)
            ? AppPaths.DefaultModelsDirectory
            : settings.Current.TranslationModelsDirectory;

    /// <inheritdoc />
    public event EventHandler? ModelsChanged;

    /// <inheritdoc />
    public IReadOnlyList<TranslationModelInfo> GetInstalledModels()
    {
        if (!Directory.Exists(ModelsDirectory)) return [];
        return Directory.EnumerateDirectories(ModelsDirectory, FolderPrefix + "*")
            .Select(TryDescribe)
            .OfType<TranslationModelInfo>()
            .OrderBy(model => model.DisplayName, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    /// <inheritdoc />
    public TranslationRoute? FindRoute(string sourceLanguage, string targetLanguage)
    {
        var source = ToModelCode(sourceLanguage);
        var target = ToModelCode(targetLanguage);
        if (source == target) return null;

        var installed = GetInstalledModels();
        var direct = Find(installed, source, target);
        if (direct is not null) return new TranslationRoute([direct], targetLanguage);

        // No direct model: pivot through English (e.g. de → en → ja).
        var first = Find(installed, source, PivotLanguage);
        var second = Find(installed, PivotLanguage, target);
        return first is not null && second is not null ? new TranslationRoute([first, second], targetLanguage) : null;
    }

    /// <inheritdoc />
    public async Task<TranslationModelInfo> DownloadAsync(string sourceLanguage, string targetLanguage,
        IProgress<double>? progress = null, CancellationToken cancellationToken = default)
    {
        var (source, target) = (ToModelCode(sourceLanguage), ToModelCode(targetLanguage));
        var finalDirectory = Path.Combine(ModelsDirectory, $"{FolderPrefix}{source}-{target}");
        var stagingDirectory = finalDirectory + ".download";
        if (!OpusModelCatalog.IsOffered(source, target))
            throw new ConversionException($"OPUS-MT offers no usable model for {source} → {target}.");

        // Leftovers may be links to another model's files, which must not be overwritten.
        if (Directory.Exists(stagingDirectory)) Directory.Delete(stagingDirectory, true);
        try
        {
            if (FindInstalledTwin(source, target) is { } twin)
                await ShareModelAsync(twin.DirectoryPath, stagingDirectory, cancellationToken).ConfigureAwait(false);
            else
            {
                await new ModelFileDownloader(httpClient, BuildBaseUrl(source, target), stagingDirectory)
                    .DownloadAsync(RequiredFiles, WeightFiles, progress, cancellationToken).ConfigureAwait(false);
            }
        }
        catch
        {
            // A cancelled or failed download leaves no half-written folder behind.
            if (Directory.Exists(stagingDirectory)) Directory.Delete(stagingDirectory, true);
            throw;
        }

        if (Directory.Exists(finalDirectory)) Directory.Delete(finalDirectory, true);
        Directory.Move(stagingDirectory, finalDirectory);
        ModelsChanged?.Invoke(this, EventArgs.Empty);
        return TryDescribe(finalDirectory) ?? throw new ConversionException("The downloaded model is incomplete.");
    }

    /// <inheritdoc />
    public async Task DeleteAsync(TranslationModelInfo model, CancellationToken cancellationToken = default)
    {
        await Task.Run(() => Directory.Delete(model.DirectoryPath, true), cancellationToken).ConfigureAwait(false);
        ModelsChanged?.Invoke(this, EventArgs.Empty);
    }

    /// <inheritdoc />
    public bool IsOffered(string sourceLanguage, string targetLanguage)
    {
        return OpusModelCatalog.IsOffered(ToModelCode(sourceLanguage), ToModelCode(targetLanguage));
    }

    /// <inheritdoc />
    public double EstimateDownloadGigabytes(IEnumerable<(string Source, string Target)> pairs)
    {
        return pairs.Select(pair => (Source: ToModelCode(pair.Source), Target: ToModelCode(pair.Target)))
            .Where(pair => FindInstalledTwin(pair.Source, pair.Target) is null)
            .DistinctBy(pair => OpusModelCatalog.RepositoryFor(pair.Source, pair.Target))
            .Sum(pair => OpusModelCatalog.EstimateGigabytes(pair.Source, pair.Target));
    }

    /// <summary>Maps a UI culture ("zh-Hans", "nb") to the OPUS-MT language code ("zh", "no").</summary>
    public static string ToModelCode(string language)
    {
        return SupportedLanguages.Find(language)?.ModelCode ?? language.ToLowerInvariant();
    }

    private string BuildBaseUrl(string source, string target)
    {
        return settings.Current.ModelDownloadUrlTemplate
            .Replace(PairRepository, OpusModelCatalog.RepositoryFor(source, target))
            .Replace("{src}", source).Replace("{tgt}", target);
    }

    /// <summary>An installed model that is the same download, because one model serves several languages.</summary>
    private TranslationModelInfo? FindInstalledTwin(string source, string target)
    {
        var repository = OpusModelCatalog.RepositoryFor(source, target);
        return GetInstalledModels().FirstOrDefault(model =>
            (model.SourceLanguage, model.TargetLanguage) != (source, target) &&
            OpusModelCatalog.RepositoryFor(model.SourceLanguage, model.TargetLanguage) == repository);
    }

    private static Task ShareModelAsync(string sourceDirectory, string targetDirectory,
        CancellationToken cancellationToken)
    {
        return Task.Run(() =>
        {
            Directory.CreateDirectory(targetDirectory);
            foreach (var file in Directory.EnumerateFiles(sourceDirectory))
            {
                cancellationToken.ThrowIfCancellationRequested();
                ShareFile(file, Path.Combine(targetDirectory, Path.GetFileName(file)));
            }
        }, cancellationToken);
    }

    /// <summary>Links the file, so it takes no extra space; copies it on drives without hard links (exFAT).</summary>
    private static void ShareFile(string sourcePath, string targetPath)
    {
        try
        {
            File.CreateHardLink(targetPath, sourcePath);
        }
        catch (IOException)
        {
            File.Copy(sourcePath, targetPath, true);
        }
    }

    private static TranslationModelInfo? Find(IReadOnlyList<TranslationModelInfo> installed, string source,
        string target)
    {
        return installed.FirstOrDefault(model =>
            string.Equals(model.SourceLanguage, source, StringComparison.OrdinalIgnoreCase) &&
            string.Equals(model.TargetLanguage, target, StringComparison.OrdinalIgnoreCase));
    }

    private static TranslationModelInfo? TryDescribe(string directory)
    {
        var languagePair = Path.GetFileName(directory)[FolderPrefix.Length..].Split('-', 2);
        var isComplete = languagePair.Length == 2
                         && RequiredFiles.All(file => File.Exists(Path.Combine(directory, file)))
                         && WeightFiles.Any(file => File.Exists(Path.Combine(directory, file)));
        if (!isComplete) return null;

        var size = new DirectoryInfo(directory).EnumerateFiles().Sum(file => file.Length);
        return new TranslationModelInfo(languagePair[0], languagePair[1], directory, size);
    }
}
