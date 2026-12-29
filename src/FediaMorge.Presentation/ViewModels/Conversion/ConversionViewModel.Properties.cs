// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Runtime.CompilerServices;

namespace FediaMorge.Presentation.ViewModels.Conversion;

/// <summary>Bindable properties of the conversion window. Choices are remembered for next time.</summary>
public sealed partial class ConversionViewModel
{
    private const string WindowsMediaVideoFormatId = "wmv";
    private bool _isTranslationEnabled;
    private bool _preferStreamCopy;
    private double _quality;
    private int _selectedTargetIndex = -1;
    private string? _statusText;
    private IReadOnlyList<SubtitleTrackInfo> _subtitleTracks = [];

    private IReadOnlyList<MediaFormat> _targets = [];
    private int _translationSourceIndex = -1;
    private int _translationTargetIndex;
    private bool _useHardwareAcceleration;
    private string? _warnings;

    public string? InputPath
    {
        get => _inputPath;
        private set
        {
            if (SetProperty(ref _inputPath, value)) StartCommand.NotifyCanExecuteChanged();
        }
    }

    /// <summary>Chosen output file; null = automatic "name_converted.ext" next to the input.</summary>
    public string? OutputPath
    {
        get => _outputPath;
        set => SetProperty(ref _outputPath, value);
    }

    public IReadOnlyList<MediaFormat> Targets
    {
        get => _targets;
        private set => SetProperty(ref _targets, value);
    }

    public int SelectedTargetIndex
    {
        get => _selectedTargetIndex;
        set
        {
            if (!SetProperty(ref _selectedTargetIndex, value)) return;
            OutputPath = null; // the automatic name depends on the target extension
            StartCommand.NotifyCanExecuteChanged();
            OnPropertyChanged(nameof(FormatHint));
            RememberTargetFormat();
        }
    }

    /// <summary>A note about the chosen format (e.g. that WMV encoding is slow), or null.</summary>
    public string? FormatHint =>
        SelectedTargetIndex >= 0 && SelectedTargetIndex < Targets.Count &&
        Targets[SelectedTargetIndex].Id == WindowsMediaVideoFormatId
            ? _services.Localization.Get("Convert_WmvSlowHint")
            : null;

    public bool IsImage => _inputKind == MediaKind.Image;

    public bool IsVideo => _inputKind == MediaKind.Video;

    /// <summary>Lossy image quality 1–100.</summary>
    public double Quality
    {
        get => _quality;
        set => SetAndRemember(ref _quality, value, settings => settings.ImageQuality = (int)value);
    }

    public bool PreferStreamCopy
    {
        get => _preferStreamCopy;
        set => SetAndRemember(ref _preferStreamCopy, value, settings => settings.PreferStreamCopy = value);
    }

    public bool UseHardwareAcceleration
    {
        get => _useHardwareAcceleration;
        set => SetAndRemember(ref _useHardwareAcceleration, value,
            settings => settings.UseHardwareAcceleration = value);
    }

    /// <summary>Text subtitle tracks that can be translated.</summary>
    public IReadOnlyList<SubtitleTrackInfo> SubtitleTracks
    {
        get => _subtitleTracks;
        private set
        {
            if (SetProperty(ref _subtitleTracks, value)) OnPropertyChanged(nameof(HasSubtitleTracks));
        }
    }

    public bool HasSubtitleTracks => SubtitleTracks.Count > 0;

    public bool IsTranslationEnabled
    {
        get => _isTranslationEnabled;
        set => SetAndRemember(ref _isTranslationEnabled, value,
            settings => settings.TranslateSubtitlesOnConvert = value);
    }

    public int TranslationSourceIndex
    {
        get => _translationSourceIndex;
        set => SetProperty(ref _translationSourceIndex, value);
    }

    public int TranslationTargetIndex
    {
        get => _translationTargetIndex;
        set
        {
            if (value < 0 || value >= TranslationLanguages.Count) return;
            SetAndRemember(ref _translationTargetIndex, value,
                settings => settings.PreferredTranslationLanguage = TranslationLanguages[value].Value);
        }
    }

    public string? StatusText
    {
        get => _statusText;
        private set => SetProperty(ref _statusText, value);
    }

    /// <summary>Non-fatal issues of the last conversion, one per line.</summary>
    public string? Warnings
    {
        get => _warnings;
        private set => SetProperty(ref _warnings, value);
    }

    private bool CanStart => !IsRunning && InputPath is not null && SelectedTargetIndex >= 0 &&
                             SelectedTargetIndex < Targets.Count;

    /// <summary>Sets a property and stores the new value in the user settings (saved shortly afterwards).</summary>
    private void SetAndRemember<T>(ref T field, T value, Action<AppSettings> remember,
        [CallerMemberName] string? propertyName = null)
    {
        if (!SetProperty(ref field, value, propertyName)) return;
        remember(_services.Settings.Current);
        _services.Settings.ScheduleSave();
    }

    private void RememberTargetFormat()
    {
        if (SelectedTargetIndex < 0 || SelectedTargetIndex >= Targets.Count) return;
        var formatId = Targets[SelectedTargetIndex].Id;
        if (_inputKind == MediaKind.Image) _services.Settings.Current.LastImageTargetFormat = formatId;
        else _services.Settings.Current.LastVideoTargetFormat = formatId;
        _services.Settings.ScheduleSave();
    }
}
