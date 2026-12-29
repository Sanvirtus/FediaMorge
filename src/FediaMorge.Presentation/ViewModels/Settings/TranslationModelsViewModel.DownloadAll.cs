// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Common.Helpers;

namespace FediaMorge.Presentation.ViewModels.Settings;

/// <summary>
///     "Download all": the models between English and every supported language, both ways. Translation between any
///     two other languages goes through English, so these cover every pair.
/// </summary>
public sealed partial class TranslationModelsViewModel
{
    private const double Percent = 100;

    private CancellationTokenSource? _downloadCancellation;

    /// <summary>Stops the running download (single or all).</summary>
    public RelayCommand CancelDownloadCommand { get; }

    public bool CanDownload => !IsDownloading;

    /// <summary>The English pairs that are not installed yet, in language order.</summary>
    public IReadOnlyList<(string Source, string Target)> MissingPairs()
    {
        var installed = _services.TranslationModels.GetInstalledModels()
            .Select(model => (model.SourceLanguage, model.TargetLanguage)).ToHashSet();
        return SupportedLanguages.All.Select(language => language.ModelCode).Distinct()
            .Where(code => code != EnglishCode)
            .SelectMany(code => new[] { (code, EnglishCode), (EnglishCode, code) })
            .Where(pair => !installed.Contains(pair) && _services.TranslationModels.IsOffered(pair.Item1, pair.Item2))
            .ToList();
    }

    /// <summary>"Download 96 language models, about 28.8 GB?" for the confirmation.</summary>
    public string DownloadAllQuestion(IReadOnlyList<(string Source, string Target)> pairs)
    {
        var gigabytes = _services.TranslationModels.EstimateDownloadGigabytes(pairs);
        return _services.Localization.Format("Settings_DownloadAll_Question", pairs.Count, gigabytes.ToString("0.#"));
    }

    /// <summary>Downloads <paramref name="pairs" /> one after another; pairs OPUS-MT does not offer are skipped.</summary>
    public async Task DownloadAllAsync(IReadOnlyList<(string Source, string Target)> pairs)
    {
        using var cancellation = BeginDownload();
        var downloaded = 0;
        try
        {
            for (var index = 0; index < pairs.Count; index++)
            {
                if (await TryDownloadPairAsync(pairs, index, cancellation.Token))
                    downloaded++;
            }

            StatusText = _services.Localization.Format("Settings_DownloadAll_Completed", downloaded,
                pairs.Count - downloaded);
        }
        catch (OperationCanceledException)
        {
            StatusText = _services.Localization.Format("Settings_DownloadAll_Cancelled", downloaded);
        }
        catch (Exception exception)
        {
            ReportError(exception);
        }
        finally
        {
            EndDownload();
        }
    }

    /// <summary>Downloads one pair of a list, showing the progress of the whole list; false when it is not offered.</summary>
    private async Task<bool> TryDownloadPairAsync(IReadOnlyList<(string Source, string Target)> pairs, int index,
        CancellationToken cancellationToken)
    {
        var (source, target) = pairs[index];
        StatusText = pairs.Count == 1
            ? _services.Localization.Format("Settings_Downloading", source, target)
            : _services.Localization.Format("Settings_DownloadingAll", index + 1, pairs.Count, source, target);
        var progress = new Progress<double>(fraction =>
            DownloadProgress = (index + fraction) / pairs.Count * Percent);
        try
        {
            await _services.TranslationModels.DownloadAsync(source, target, progress, cancellationToken);
            return true;
        }
        catch (ConversionException)
        {
            return false;
        }
    }

    /// <summary>
    ///     Makes one language pair work: the direct model, or else the two models that translate through English.
    ///     Returns how many models were downloaded and how many are not offered.
    /// </summary>
    private async Task<(int Downloaded, int Unavailable)> DownloadRouteAsync(string source, string target,
        CancellationToken cancellationToken)
    {
        if (await TryDownloadPairAsync(new[] { (source, target) }, 0, cancellationToken)) return (1, 0);
        if (source == target || source == EnglishCode || target == EnglishCode) return (0, 1);

        var installed = _services.TranslationModels.GetInstalledModels()
            .Select(model => (model.SourceLanguage, model.TargetLanguage)).ToHashSet();
        var steps = new[] { (source, EnglishCode), (EnglishCode, target) }.Where(step => !installed.Contains(step))
            .ToList();
        var unavailable = steps.Count(step => !_services.TranslationModels.IsOffered(step.Item1, step.Item2));
        if (unavailable > 0) return (0, unavailable); // half a route is of no use

        var downloaded = 0;
        for (var index = 0; index < steps.Count; index++)
        {
            if (await TryDownloadPairAsync(steps, index, cancellationToken))
                downloaded++;
        }

        return (downloaded, steps.Count - downloaded);
    }

    private CancellationTokenSource BeginDownload()
    {
        _downloadCancellation = new CancellationTokenSource();
        IsDownloading = true;
        return _downloadCancellation;
    }

    private void EndDownload()
    {
        _downloadCancellation = null;
        IsDownloading = false;
        DownloadProgress = 0;
    }
}
