// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Common.Helpers;
using FediaMorge.Desktop.Helpers;
using FediaMorge.Desktop.Services;

namespace FediaMorge.Desktop.ViewModels;

/// <summary>Language, theme, skin and translation models, and who made this.</summary>
public sealed class SettingsViewModel : ObservableObject
{
    private const string RepositoryAddress = "https://github.com/Sanvirtus/FediaMorge";
    private readonly DesktopServices _services;

    /// <summary>Creates the page state.</summary>
    public SettingsViewModel(DesktopServices services)
    {
        _services = services;
        TranslationModels = new TranslationModelsViewModel(services);
        Skins = services.Skins.LoadAll().Select(skin => new SkinOptionViewModel(skin)).ToList();
        OpenRepositoryCommand = new RelayCommand(() => FileManager.Open(RepositoryAddress));
        OpenSkinFolderCommand = new RelayCommand(() =>
        {
            Directory.CreateDirectory(services.Skins.UserSkinsDirectory);
            services.OpenFolder(services.Skins.UserSkinsDirectory);
        });
    }

    /// <summary>Downloads and removes translation models.</summary>
    public TranslationModelsViewModel TranslationModels { get; }

    public RelayCommand OpenRepositoryCommand { get; }

    public RelayCommand OpenSkinFolderCommand { get; }

    public IReadOnlyList<LanguageInfo> Languages => SupportedLanguages.All;

    public IReadOnlyList<SkinOptionViewModel> Skins { get; }

    /// <summary>The names of <see cref="AppTheme" />, in its order.</summary>
    public IReadOnlyList<string> Themes => Enum.GetValues<AppTheme>()
        .Select(theme => _services.Localization.Get(theme == AppTheme.System ? "Theme_SystemAnyOs" : $"Theme_{theme}"))
        .ToList();

    public string Version => $"Fedia Morge {typeof(SettingsViewModel).Assembly.GetName().Version?.ToString(3)}";

    public LanguageInfo? SelectedLanguage
    {
        get => Languages.FirstOrDefault(language => language.Code == _services.Settings.Current.UiLanguage);
        set
        {
            if (value is null || value.Code == _services.Settings.Current.UiLanguage) return;
            _services.Settings.Current.UiLanguage = value.Code;
            _services.Settings.ScheduleSave();
            _services.Localization.SetLanguage(value.Code);
        }
    }

    /// <summary>The language of subtitles that do not say which one they are in.</summary>
    public LanguageInfo? SubtitleLanguage
    {
        get =>
            Languages.FirstOrDefault(language => language.Code == _services.Settings.Current.DefaultSubtitleLanguage);
        set
        {
            if (value is null) return;
            _services.Settings.Current.DefaultSubtitleLanguage = value.Code;
            _services.Settings.ScheduleSave();
        }
    }

    public int SelectedThemeIndex
    {
        get => (int)_services.Settings.Current.Theme;
        set
        {
            if (value < 0 || value == SelectedThemeIndex) return;
            _services.Settings.Current.Theme = (AppTheme)value;
            _services.ChangeAppearance();
        }
    }

    public SkinOptionViewModel? SelectedSkin
    {
        get => Skins.FirstOrDefault(skin => skin.Id == _services.Settings.Current.SkinId) ?? Skins[0];
        set
        {
            if (value is null || value.Id == _services.Settings.Current.SkinId) return;
            _services.Settings.Current.SkinId = value.Id;
            _services.ChangeAppearance();
            OnPropertyChanged();
        }
    }
}
