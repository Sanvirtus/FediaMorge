// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Common.Helpers;

namespace FediaMorge.Presentation.ViewModels.Conversion;

/// <summary>The conversion window: input, target format, track selection, subtitle translation and progress.</summary>
public sealed partial class ConversionViewModel : ObservableObject
{
    private readonly IPresentationServices _services;
    private CancellationTokenSource? _cancellation;
    private MediaKind _inputKind = MediaKind.Unknown;
    private string? _inputPath;
    private ConversionResult? _lastResult;
    private string? _outputPath;

    /// <summary>Creates the view model with the user's last choices.</summary>
    public ConversionViewModel(IPresentationServices services)
    {
        _services = services;
        var settings = services.Settings.Current;
        _quality = settings.ImageQuality;
        _preferStreamCopy = settings.PreferStreamCopy;
        _useHardwareAcceleration = settings.UseHardwareAcceleration;
        _isTranslationEnabled = settings.TranslateSubtitlesOnConvert;
        TranslationLanguages = SupportedLanguages.All
            .Select(language => new ChoiceOption<string>(language.Code, language.DisplayName)).ToList();
        _translationTargetIndex = Math.Max(0,
            TranslationLanguages.ToList().FindIndex(option => option.Value == settings.PreferredTranslationLanguage));

        StartCommand = new AsyncRelayCommand(StartAsync, ReportError, () => CanStart);
        CancelCommand = new RelayCommand(() => _cancellation?.Cancel(), () => IsRunning);
        OpenFolderCommand = new RelayCommand(() => services.RevealFile(_lastResult!.OutputPath),
            () => _lastResult is not null);
        PauseResumeCommand = new RelayCommand(TogglePause, () => IsRunning && IsVideo);
        _progressRefreshTimer = CreateProgressRefreshTimer();
    }

    public AsyncRelayCommand StartCommand { get; }

    public RelayCommand CancelCommand { get; }

    public RelayCommand OpenFolderCommand { get; }

    public RelayCommand PauseResumeCommand { get; }

    public TrackSectionViewModel AudioSection { get; } = new();

    public TrackSectionViewModel SubtitleSection { get; } = new();

    public IReadOnlyList<ChoiceOption<string>> TranslationLanguages { get; }

    /// <summary>Loads an input file: available targets (last used one preselected) and, for videos, the tracks.</summary>
    public async Task LoadInputAsync(string path)
    {
        InputPath = path;
        OutputPath = null; // never write over the result of the file before
        AudioSection.SetTracks([]);
        SubtitleSection.SetTracks([]);
        _inputKind = MediaFormats.DetectKind(path);
        var targets = _inputKind == MediaKind.Image
            ? _services.Images.GetAvailableTargets()
            : MediaFormats.TargetsFor(_inputKind);
        Targets = targets.Where(format =>
            !MediaFormats.IsSameFormat(Path.GetExtension(path), format) || _inputKind == MediaKind.Video).ToList();

        var lastTargetId = _inputKind == MediaKind.Image
            ? _services.Settings.Current.LastImageTargetFormat
            : _services.Settings.Current.LastVideoTargetFormat;
        var lastTargetIndex = Targets.ToList().FindIndex(format => format.Id == lastTargetId);
        SelectedTargetIndex = Targets.Count == 0 ? -1 : Math.Max(0, lastTargetIndex);

        OnPropertyChanged(nameof(IsImage));
        OnPropertyChanged(nameof(IsVideo));
        if (_inputKind is MediaKind.Video or MediaKind.Audio) await LoadTracksAsync(path);
    }

    private async Task LoadTracksAsync(string path)
    {
        StatusText = _services.Localization.Get("Convert_Probing");
        try
        {
            var media = await _services.Videos.InspectAsync(path);
            AudioSection.SetTracks(
                media.Audio.Select(track => new SelectableTrackViewModel(track.Id, track.Describe())));
            SubtitleSection.SetTracks(media.Subtitles.Select(track =>
                new SelectableTrackViewModel(track.Id, track.Describe())));
            SubtitleTracks = media.Subtitles;
            TranslationSourceIndex = media.Subtitles.Count > 0 ? 0 : -1;
            StatusText = null;
        }
        catch (Exception exception)
        {
            ReportError(exception);
        }
    }

    private async Task StartAsync()
    {
        var target = Targets[SelectedTargetIndex];
        OutputPath ??= OutputPathHelper.GetConvertedPath(InputPath!, target.Extension);
        _cancellation = new CancellationTokenSource();
        _lastResult = null;
        BeginProgress();
        StatusText = _services.Localization.Get("Convert_Running");
        Warnings = null;
        try
        {
            var progress = new Progress<ConversionProgress>(report => UpdateProgress(report.Fraction ?? 0));
            _lastResult = await ConvertAsync(target, progress, _cancellation.Token);
            StatusText = _services.Localization.Format("Convert_Completed", Path.GetFileName(_lastResult.OutputPath));
            Warnings = _lastResult.Warnings.Count > 0 ? string.Join(Environment.NewLine, _lastResult.Warnings) : null;
            UpdateProgress(1);
        }
        catch (OperationCanceledException)
        {
            StatusText = _services.Localization.Get("Convert_Cancelled");
            ResetProgress();
        }
        finally
        {
            EndProgress();
            OpenFolderCommand.NotifyCanExecuteChanged();
        }
    }

    private Task<ConversionResult> ConvertAsync(MediaFormat target, IProgress<ConversionProgress> progress,
        CancellationToken cancellationToken)
    {
        if (_inputKind == MediaKind.Image)
        {
            return _services.Images.ConvertAsync(InputPath!, target, OutputPath,
                new ImageConversionOptions { Quality = (int)Quality }, progress, cancellationToken);
        }

        var options = new VideoConversionOptions
        {
            InputPath = InputPath!,
            Target = target,
            OutputPath = OutputPath,
            Audio = AudioSection.ToSelection(),
            Subtitles = SubtitleSection.ToSelection(),
            Translation = BuildTranslationRequest(),
            PreferStreamCopy = PreferStreamCopy,
            UseHardwareAcceleration = UseHardwareAcceleration,
            PauseSignal = _pauseSignal
        };
        return _services.Videos.ConvertAsync(options, progress, cancellationToken);
    }

    private SubtitleTranslationRequest? BuildTranslationRequest()
    {
        if (!IsTranslationEnabled || TranslationSourceIndex < 0 ||
            TranslationSourceIndex >= SubtitleTracks.Count) return null;
        var source = SubtitleTracks[TranslationSourceIndex];
        var sourceLanguage = source.Language ?? _services.Settings.Current.DefaultSubtitleLanguage;
        return new SubtitleTranslationRequest(source.Id, sourceLanguage,
            TranslationLanguages[TranslationTargetIndex].Value);
    }

    private void ReportError(Exception exception)
    {
        StatusText = _services.Localization.Format("Convert_Failed", exception.Message);
        ResetProgress();
        EndProgress();
    }
}
