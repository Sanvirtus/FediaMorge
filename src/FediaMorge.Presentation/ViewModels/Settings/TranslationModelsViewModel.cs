// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Collections.ObjectModel;
using FediaMorge.Common.Helpers;

namespace FediaMorge.Presentation.ViewModels.Settings;

/// <summary>Settings section for offline translation models: list, download and delete.</summary>
public sealed partial class TranslationModelsViewModel : ObservableObject
{
    private const string EnglishCode = "en";

    private readonly IPresentationServices _services;
    private double _downloadProgress;
    private int _downloadSourceIndex;
    private int _downloadTargetIndex;
    private bool _isDownloading;
    private string? _statusText;

    /// <summary>Creates the section.</summary>
    public TranslationModelsViewModel(IPresentationServices services)
    {
        _services = services;
        Languages = SupportedLanguages.All
            .Select(language => new ChoiceOption<string>(language.ModelCode, language.DisplayName)).ToList();
        _downloadSourceIndex = Languages.ToList().FindIndex(option => option.Value == EnglishCode);
        _downloadTargetIndex = Math.Max(0, Languages.ToList().FindIndex(option => option.Value == "de"));
        DownloadCommand = new AsyncRelayCommand(DownloadAsync, ReportError, () => !IsDownloading);
        CancelDownloadCommand = new RelayCommand(() => _downloadCancellation?.Cancel());
        services.TranslationModels.ModelsChanged += (_, _) => RunOnUiThread(Refresh);
        Refresh();
    }

    public IReadOnlyList<ChoiceOption<string>> Languages { get; }

    public ObservableCollection<InstalledModelViewModel> InstalledModels { get; } = [];

    public AsyncRelayCommand DownloadCommand { get; }

    public string ModelsDirectory => _services.TranslationModels.ModelsDirectory;

    public bool HasNoModels => InstalledModels.Count == 0;

    public int DownloadSourceIndex
    {
        get => _downloadSourceIndex;
        set => SetProperty(ref _downloadSourceIndex, value);
    }

    public int DownloadTargetIndex
    {
        get => _downloadTargetIndex;
        set => SetProperty(ref _downloadTargetIndex, value);
    }

    /// <summary>0–100.</summary>
    public double DownloadProgress
    {
        get => _downloadProgress;
        private set => SetProperty(ref _downloadProgress, value);
    }

    public bool IsDownloading
    {
        get => _isDownloading;
        private set
        {
            if (SetProperty(ref _isDownloading, value)) RunOnUiThread(DownloadCommand.NotifyCanExecuteChanged);
            OnPropertyChanged(nameof(CanDownload));
        }
    }

    public string? StatusText
    {
        get => _statusText;
        private set => SetProperty(ref _statusText, value);
    }

    /// <summary>Re-reads the models folder.</summary>
    public void Refresh()
    {
        InstalledModels.Clear();
        foreach (var model in _services.TranslationModels.GetInstalledModels())
        {
            InstalledModels.Add(new InstalledModelViewModel(model,
                item => _services.TranslationModels.DeleteAsync(item), ReportError));
        }

        OnPropertyChanged(nameof(HasNoModels));
        OnPropertyChanged(nameof(ModelsDirectory));
    }

    private async Task DownloadAsync()
    {
        var source = Languages[DownloadSourceIndex].Value;
        var target = Languages[DownloadTargetIndex].Value;
        using var cancellation = BeginDownload();
        try
        {
            var (downloaded, unavailable) = await DownloadRouteAsync(source, target, cancellation.Token);
            StatusText = unavailable == 0
                ? _services.Localization.Format("Settings_DownloadCompleted", source, target)
                : _services.Localization.Format("Settings_DownloadAll_Completed", downloaded, unavailable);
        }
        catch (OperationCanceledException)
        {
            StatusText = _services.Localization.Get("Settings_DownloadCancelled");
        }
        finally
        {
            EndDownload();
        }
    }

    private void ReportError(Exception exception)
    {
        StatusText = exception.Message;
    }
}
