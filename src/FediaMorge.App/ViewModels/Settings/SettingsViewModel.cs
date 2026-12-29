// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Runtime.CompilerServices;
using FediaMorge.App.Helpers;
using FediaMorge.App.Helpers.Diagnostics;
using FediaMorge.App.Services;
using FediaMorge.Common.Helpers;
using FediaMorge.Common.Services;

namespace FediaMorge.App.ViewModels.Settings;

/// <summary>Settings page. Every change is applied and saved immediately (no "Save" button).</summary>
public sealed partial class SettingsViewModel : ObservableObject
{
    private static readonly AppTheme[] ThemeOrder = [AppTheme.System, AppTheme.Light, AppTheme.Dark];
    private readonly AppServices _services;
    private string? _shellStatus;

    /// <summary>Creates the view model from the current settings.</summary>
    public SettingsViewModel(AppServices services)
    {
        _services = services;
        var settings = services.Settings.Current;
        Languages = SupportedLanguages.All
            .Select(language => new ChoiceOption<string>(language.Code, language.DisplayName)).ToList();
        Themes = ThemeOrder
            .Select(theme => new ChoiceOption<AppTheme>(theme, services.Localization.Get($"Theme_{theme}"))).ToList();
        ImageFormats = services.Images.GetAvailableTargets()
            .Select(format =>
                new FormatToggleViewModel(format, settings.ShellImageFormats.Contains(format.Id),
                    OnShellFormatsChanged)).ToList();
        VideoFormats = MediaFormats.VideoTargets
            .Select(format =>
                new FormatToggleViewModel(format, settings.ShellVideoFormats.Contains(format.Id),
                    OnShellFormatsChanged)).ToList();
        AudioFormats = MediaFormats.AudioTargets
            .Select(format =>
                new FormatToggleViewModel(format, settings.ShellAudioFormats.Contains(format.Id),
                    OnShellFormatsChanged)).ToList();
        TranslationModels = new TranslationModelsViewModel(services);
    }

    public IReadOnlyList<ChoiceOption<string>> Languages { get; }

    public IReadOnlyList<ChoiceOption<AppTheme>> Themes { get; }

    public IReadOnlyList<FormatToggleViewModel> ImageFormats { get; }

    public IReadOnlyList<FormatToggleViewModel> VideoFormats { get; }

    public IReadOnlyList<FormatToggleViewModel> AudioFormats { get; }

    public TranslationModelsViewModel TranslationModels { get; }

    /// <summary>"FediaMorge 0.1.0".</summary>
    public string VersionText =>
        $"{ProductInfo.DisplayName} {ProductInfo.Version}";

    /// <summary>"Author: Sanvirtus".</summary>
    public string AuthorText => LocalizationService.Instance.Format("Settings_Author", ProductInfo.AuthorName);

    public Uri AuthorProfile => ProductInfo.AuthorProfile;

    public Uri SourceRepository => ProductInfo.SourceRepository;

    public Uri LicenseText => ProductInfo.LicenseText;

    /// <summary>Result of the last Explorer-menu update (errors are shown here).</summary>
    public string? ShellStatus
    {
        get => _shellStatus;
        private set => SetProperty(ref _shellStatus, value);
    }

    private AppSettings Settings => _services.Settings.Current;

    private void Save(Action<AppSettings> change)
    {
        _services.Settings.UpdateAsync(change).ReportFailure();
    }

    private void OnShellFormatsChanged()
    {
        Save(settings =>
        {
            settings.ShellImageFormats = ImageFormats.Where(toggle => toggle.IsEnabled)
                .Select(toggle => toggle.Format.Id).ToList();
            settings.ShellVideoFormats = VideoFormats.Where(toggle => toggle.IsEnabled)
                .Select(toggle => toggle.Format.Id).ToList();
            settings.ShellAudioFormats = AudioFormats.Where(toggle => toggle.IsEnabled)
                .Select(toggle => toggle.Format.Id).ToList();
        });
        ApplyShellMenu();
    }

    /// <summary>Saves a changed Explorer-menu option and rewrites the menu.</summary>
    private void SetShellOption(bool value, bool current, Action<AppSettings> change,
        [CallerMemberName] string? property = null)
    {
        if (value == current) return;
        change(Settings);
        Save(_ => { });
        ApplyShellMenu();
        OnPropertyChanged(property);
    }

    /// <summary>Writes the Explorer menu; registry problems are reported instead of thrown.</summary>
    private void ApplyShellMenu()
    {
        try
        {
            _services.ShellMenu.Apply();
            ShellStatus = null;
        }
        catch (Exception exception)
        {
            ShellStatus = exception.Message;
        }
    }
}
