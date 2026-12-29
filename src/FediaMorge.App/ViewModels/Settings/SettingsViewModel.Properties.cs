// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Translation.Services;

namespace FediaMorge.App.ViewModels.Settings;

/// <summary>Bindable setting values; each setter saves immediately.</summary>
public sealed partial class SettingsViewModel
{
    public int SelectedLanguageIndex
    {
        get => Math.Max(0, Languages.ToList().FindIndex(option => option.Value == Settings.UiLanguage));
        set
        {
            if (value < 0 || value >= Languages.Count || Languages[value].Value == Settings.UiLanguage) return;
            var code = Languages[value].Value;
            Save(settings => settings.UiLanguage = code);
            _services.Localization.SetLanguage(code); // windows rebuild themselves on LanguageChanged
            ApplyShellMenu(); // menu captions are localized too
        }
    }

    public int SelectedThemeIndex
    {
        get => Array.IndexOf(ThemeOrder, Settings.Theme);
        set
        {
            if (value < 0 || value >= ThemeOrder.Length || ThemeOrder[value] == Settings.Theme) return;
            Save(settings => settings.Theme = ThemeOrder[value]);
            OnPropertyChanged();
        }
    }

    public bool IsShellIntegrationEnabled
    {
        get => Settings.ShellIntegrationEnabled;
        set
        {
            if (value == Settings.ShellIntegrationEnabled) return;
            Settings.ShellIntegrationEnabled = value;
            Save(_ => { });
            ApplyShellMenu();
            OnPropertyChanged();
        }
    }

    /// <summary>"Open in Fedia Morge" and "Extract here" on archives.</summary>
    public bool ShellArchiveVerbs
    {
        get => Settings.ShellArchiveVerbs;
        set => SetShellOption(value, Settings.ShellArchiveVerbs, settings => settings.ShellArchiveVerbs = value);
    }

    /// <summary>"Add to archive" on every file and folder.</summary>
    public bool ShellCompressVerb
    {
        get => Settings.ShellCompressVerb;
        set => SetShellOption(value, Settings.ShellCompressVerb, settings => settings.ShellCompressVerb = value);
    }

    public double ImageQuality
    {
        get => Settings.ImageQuality;
        set
        {
            if ((int)value == Settings.ImageQuality) return;
            Save(settings => settings.ImageQuality = (int)value);
            OnPropertyChanged();
        }
    }

    /// <summary>Hide the window to the notification area when it is minimized (music keeps playing).</summary>
    public bool MinimizeToTray
    {
        get => Settings.Music.MinimizeToTray;
        set
        {
            if (value == Settings.Music.MinimizeToTray) return;
            Save(settings => settings.Music.MinimizeToTray = value);
            OnPropertyChanged();
        }
    }

    public bool PreferStreamCopy
    {
        get => Settings.PreferStreamCopy;
        set
        {
            if (value == Settings.PreferStreamCopy) return;
            Save(settings => settings.PreferStreamCopy = value);
            OnPropertyChanged();
        }
    }

    public bool UseHardwareAcceleration
    {
        get => Settings.UseHardwareAcceleration;
        set
        {
            if (value == Settings.UseHardwareAcceleration) return;
            Save(settings => settings.UseHardwareAcceleration = value);
            OnPropertyChanged();
        }
    }

    public double MaxParallelJobs
    {
        get => Settings.MaxParallelBackgroundJobs;
        set
        {
            var jobs = (int)Math.Clamp(value, 1, Environment.ProcessorCount);
            if (jobs == Settings.MaxParallelBackgroundJobs) return;
            Save(settings => settings.MaxParallelBackgroundJobs = jobs);
            OnPropertyChanged();
        }
    }

    /// <summary>Language assumed for subtitles without a language tag.</summary>
    public int DefaultSubtitleLanguageIndex
    {
        get => Math.Max(0,
            Languages.ToList().FindIndex(option =>
                TranslationModelManagerCode(option.Value) == Settings.DefaultSubtitleLanguage));
        set
        {
            if (value < 0 || value >= Languages.Count) return;
            var code = TranslationModelManagerCode(Languages[value].Value);
            Save(settings => settings.DefaultSubtitleLanguage = code);
        }
    }

    private static string TranslationModelManagerCode(string cultureCode)
    {
        return TranslationModelManager.ToModelCode(cultureCode);
    }
}
