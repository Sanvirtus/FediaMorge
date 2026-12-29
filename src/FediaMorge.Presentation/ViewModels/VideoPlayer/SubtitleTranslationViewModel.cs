// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Collections.ObjectModel;
using FediaMorge.Common.Helpers;
using FediaMorge.Subtitles.Helpers;

namespace FediaMorge.Presentation.ViewModels.VideoPlayer;

/// <summary>
///     Real-time offline subtitle translation in the player. The selected source track is translated in the background
///     (cues near the playback position first) and shown as an overlay in sync with playback, while the platform
///     subtitles are hidden. The translation can be saved as an .srt file.
/// </summary>
public sealed class SubtitleTranslationViewModel : ObservableObject
{
    private readonly IPresentationServices _services;
    private readonly Action<bool> _suppressPlatformSubtitles;
    private CancellationTokenSource? _loading;
    private string? _overlayText;
    private int _selectedSourceIndex = -1;
    private int _selectedTargetIndex;
    private ISubtitleTranslationSession? _session;
    private string? _statusText;
    private string? _videoPath;

    /// <summary>Creates the view model.</summary>
    public SubtitleTranslationViewModel(IPresentationServices services, Action<bool> suppressPlatformSubtitles)
    {
        _services = services;
        _suppressPlatformSubtitles = suppressPlatformSubtitles;
        var offOption = new ChoiceOption<string?>(null, services.Localization.Get("Player_TranslationOff"));
        TargetLanguages = (ChoiceOption<string?>[])
        [
            offOption,
            .. SupportedLanguages.All.Select(language => new ChoiceOption<string?>(language.Code, language.DisplayName))
        ];
        SaveCommand = new AsyncRelayCommand(SaveAsync, exception => StatusText = exception.Message,
            () => _session is not null);

        // Remember the last chosen language: it is applied automatically to the next video.
        _selectedTargetIndex = Math.Max(0,
            TargetLanguages.ToList()
                .FindIndex(option => option.Value == services.Settings.Current.PreferredTranslationLanguage));
    }

    /// <summary>The chosen target language code, or null when translation is off.</summary>
    private string? TargetLanguageCode => TargetLanguages.ElementAtOrDefault(_selectedTargetIndex)?.Value;

    /// <summary>The chosen subtitle track to translate from.</summary>
    private SubtitleTrackInfo? SourceTrack => _selectedSourceIndex >= 0 && _selectedSourceIndex < SourceTracks.Count
        ? SourceTracks[_selectedSourceIndex].Value
        : null;

    /// <summary>Set by the view: shows a save dialog and returns the chosen path (null when cancelled).</summary>
    public Func<string, Task<string?>>? PickSavePathAsync { get; set; }

    public IReadOnlyList<ChoiceOption<string?>> TargetLanguages { get; }

    public ObservableCollection<ChoiceOption<SubtitleTrackInfo?>> SourceTracks { get; } = [];

    public AsyncRelayCommand SaveCommand { get; }

    public bool IsActive => _session is not null;

    public bool HasSourceTracks => SourceTracks.Count > 0;

    /// <summary>Index into <see cref="TargetLanguages" /> (0 = off).</summary>
    public int SelectedTargetIndex
    {
        get => _selectedTargetIndex;
        set
        {
            if (value < 0 || !SetProperty(ref _selectedTargetIndex, value)) return;
            OnPropertyChanged(nameof(IsTranslationRequested));
            _services.Settings.Current.PreferredTranslationLanguage = TargetLanguageCode;
            _services.Settings.ScheduleSave();
            _services.ReportFailure(RestartAsync());
        }
    }

    /// <summary>Index into <see cref="SourceTracks" />.</summary>
    public int SelectedSourceIndex
    {
        get => _selectedSourceIndex;
        set
        {
            if (value >= 0 && SetProperty(ref _selectedSourceIndex, value) && TargetLanguageCode is not null)
                _services.ReportFailure(RestartAsync());
        }
    }

    /// <summary>True when the user picked a target language (shows the "translate from" picker).</summary>
    public bool IsTranslationRequested => TargetLanguageCode is not null;

    /// <summary>Translated text currently on screen.</summary>
    public string? OverlayText
    {
        get => _overlayText;
        private set => SetProperty(ref _overlayText, value);
    }

    /// <summary>Progress or problem description, e.g. "Translating subtitles… 120 / 1400".</summary>
    public string? StatusText
    {
        get => _statusText;
        private set => SetProperty(ref _statusText, value);
    }

    /// <summary>Finds subtitles for a newly opened video.</summary>
    public async Task LoadSourcesAsync(string videoPath)
    {
        _videoPath = videoPath;
        SourceTracks.Clear();
        foreach (var track in await _services.Subtitles.DiscoverAsync(videoPath))
            SourceTracks.Add(new ChoiceOption<SubtitleTrackInfo?>(track, track.Describe()));

        var defaultTrack = SourceTracks.Select((option, index) => (option, index))
            .FirstOrDefault(entry => entry.option.Value!.IsDefault);
        _selectedSourceIndex = SourceTracks.Count == 0 ? -1 : defaultTrack.option is null ? 0 : defaultTrack.index;
        OnPropertyChanged(nameof(SelectedSourceIndex));
        OnPropertyChanged(nameof(HasSourceTracks));
        if (TargetLanguageCode is not null) await RestartAsync();
    }

    /// <summary>Called by the player several times per second.</summary>
    public void OnPlaybackPosition(TimeSpan position)
    {
        if (_session is null) return;
        _session.UpdatePosition(position);
        var text = _session.GetTextAt(position, out var pending);
        OverlayText = text ?? (pending ? "…" : null);
    }

    /// <summary>Stops translating (when the video closes).</summary>
    public void Reset()
    {
        StopSession();
        _videoPath = null;
        SourceTracks.Clear();
        OnPropertyChanged(nameof(HasSourceTracks));
    }

    private async Task RestartAsync()
    {
        StopSession();
        var target = TargetLanguageCode;
        var source = SourceTrack;
        if (target is null || _videoPath is null) return;
        if (source is null)
        {
            StatusText = _services.Localization.Get("Player_NoSubtitleSource");
            return;
        }

        await StartSessionAsync(_videoPath, source, target);
    }

    private async Task StartSessionAsync(string videoPath, SubtitleTrackInfo source, string target)
    {
        var sourceLanguage = source.Language ?? _services.Settings.Current.DefaultSubtitleLanguage;
        if (!_services.Translation.CanTranslate(sourceLanguage, target))
        {
            StatusText = _services.Localization.Format("Player_ModelMissing", sourceLanguage, target);
            return;
        }

        _loading = new CancellationTokenSource();
        StatusText = _services.Localization.Get("Player_LoadingSubtitles");
        var cues = await _services.Subtitles.LoadAsync(videoPath, source, null, _loading.Token);
        if (_loading.IsCancellationRequested) return;

        _session = _services.Translation.StartSession(cues, sourceLanguage, target);
        _session.Progressed += (_, _) => UpdateProgressStatus();
        _session.Failed += (_, exception) => StatusText = exception.Message;
        _suppressPlatformSubtitles(true);
        OnPropertyChanged(nameof(IsActive));
        RunOnUiThread(SaveCommand.NotifyCanExecuteChanged);
        UpdateProgressStatus();
    }

    private void UpdateProgressStatus()
    {
        if (_session is null) return;
        StatusText = _session.IsCompleted
            ? _services.Localization.Get("Player_TranslationReady")
            : _services.Localization.Format("Player_TranslationProgress", _session.TranslatedCount,
                _session.Cues.Count);
    }

    private void StopSession()
    {
        _loading?.Cancel();
        _session?.Dispose();
        _session = null;
        OverlayText = null;
        StatusText = null;
        _suppressPlatformSubtitles(false);
        OnPropertyChanged(nameof(IsActive));
        SaveCommand.NotifyCanExecuteChanged();
    }

    private async Task SaveAsync()
    {
        if (_session is null || _videoPath is null || PickSavePathAsync is null) return;
        var suggested = OutputPathHelper.GetSideCarPath(_videoPath, TargetLanguageCode ?? "translated");
        var path = await PickSavePathAsync(suggested);
        if (path is null) return;
        await SubtitleWriter.WriteSrtAsync(path, _session.GetTranslatedCues());
        StatusText = _services.Localization.Format("Player_TranslationSaved", Path.GetFileName(path));
    }
}
