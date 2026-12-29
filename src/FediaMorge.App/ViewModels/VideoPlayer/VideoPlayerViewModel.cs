// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Collections.ObjectModel;
using Windows.Media.Core;
using Windows.Media.Playback;
using FediaMorge.App.Helpers.Diagnostics;
using FediaMorge.App.Services;
using FediaMorge.Common.Services;
using FediaMorge.Subtitles.Services;
using Microsoft.UI.Dispatching;

namespace FediaMorge.App.ViewModels.VideoPlayer;

/// <summary>
///     The video player, built on the Windows <see cref="MediaPlayer" /> (Media Foundation): playback, seeking, speed,
///     volume, audio-track and subtitle-track switching. Real-time translation lives in <see cref="Translation" />.
/// </summary>
public sealed partial class VideoPlayerViewModel : ObservableObject
{
    private const int NoSubtitles = -1;
    private const double SkipSeconds = 10;

    private const double PercentScale = 100.0;
    private static readonly TimeSpan TickInterval = TimeSpan.FromMilliseconds(200);
    private static readonly double[] SpeedValues = [0.5, 0.75, 1.0, 1.25, 1.5, 1.75, 2.0, 2.5, 3.0];

    private readonly ISettingsService _settings;
    private readonly DispatcherQueueTimer _tickTimer;
    private double _durationSeconds;
    private bool _isMuted;
    private bool _isPlaying;
    private bool _isUpdatingPosition;
    private MediaPlaybackItem? _playbackItem;
    private double _positionSeconds;
    private int _selectedAudioIndex = -1;
    private int _selectedSpeedIndex;
    private int _selectedSubtitleIndex = -1;
    private double _volume;

    /// <summary>Creates the player.</summary>
    public VideoPlayerViewModel(AppServices services)
    {
        Speeds = SpeedValues.Select(speed => new ChoiceOption<double>(speed, $"{speed:0.##}×")).ToList();
        _settings = services.Settings;
        RestorePlaybackPreferences();
        Translation = new SubtitleTranslationViewModel(services, suppressed => ApplySubtitleSelection(suppressed));

        Player.MediaOpened += (_, _) => RunOnUiThread(OnMediaOpened);
        Player.PlaybackSession.PlaybackStateChanged +=
            (session, _) => IsPlaying = session.PlaybackState == MediaPlaybackState.Playing;
        PlayPauseCommand = new RelayCommand(TogglePlayPause);
        SkipBackCommand = new RelayCommand(() => SeekBy(-SkipSeconds));
        SkipForwardCommand = new RelayCommand(() => SeekBy(SkipSeconds));
        ToggleMuteCommand = new RelayCommand(() => IsMuted = !IsMuted);

        _tickTimer = DispatcherQueue.GetForCurrentThread().CreateGuardedTimer(TickInterval, OnTick);
    }

    /// <summary>The Windows media player rendered by the view's MediaPlayerElement.</summary>
    public MediaPlayer Player { get; } = new() { AutoPlay = true };

    public SubtitleTranslationViewModel Translation { get; }

    public IReadOnlyList<ChoiceOption<double>> Speeds { get; }

    public ObservableCollection<ChoiceOption<int>> AudioTracks { get; } = [];

    public ObservableCollection<ChoiceOption<int>> SubtitleTracks { get; } = [];

    public RelayCommand PlayPauseCommand { get; }

    public RelayCommand SkipBackCommand { get; }

    public RelayCommand SkipForwardCommand { get; }

    public RelayCommand ToggleMuteCommand { get; }

    /// <summary>Opens a video; side-car subtitles (movie.en.srt) are attached automatically.</summary>
    public async Task OpenAsync(string path)
    {
        Close();
        var source = MediaSource.CreateFromUri(new Uri(path));
        foreach (var sideCar in SubtitleSourceService.FindSideCarFiles(path).Where(file =>
                     !file.EndsWith(".ass", StringComparison.OrdinalIgnoreCase) &&
                     !file.EndsWith(".ssa", StringComparison.OrdinalIgnoreCase)))
            source.ExternalTimedTextSources.Add(TimedTextSource.CreateFromUri(new Uri(sideCar)));

        _playbackItem = new MediaPlaybackItem(source);
        _playbackItem.AudioTracksChanged += (_, _) => RunOnUiThread(RefreshAudioTracks);
        _playbackItem.TimedMetadataTracksChanged += (_, _) => RunOnUiThread(RefreshSubtitleTracks);
        Player.Source = _playbackItem;
        _tickTimer.Start();
        await Translation.LoadSourcesAsync(path);
    }

    /// <summary>Stops playback and releases the current file.</summary>
    public void Close()
    {
        _tickTimer.Stop();
        Player.Pause();
        Player.Source = null;
        _playbackItem = null;
        AudioTracks.Clear();
        SubtitleTracks.Clear();
        Translation.Reset();
        PositionSeconds = 0;
        DurationSeconds = 0;
    }

    private void OnMediaOpened()
    {
        DurationSeconds = Player.PlaybackSession.NaturalDuration.TotalSeconds;
        Player.PlaybackSession.PlaybackRate = Speeds[SelectedSpeedIndex].Value;
        RefreshAudioTracks();
        RefreshSubtitleTracks();
    }

    /// <summary>Polls the position (MediaPlayer events arrive on worker threads) and drives the translation overlay.</summary>
    private void OnTick()
    {
        var position = Player.PlaybackSession.Position;
        _isUpdatingPosition = true;
        PositionSeconds = position.TotalSeconds;
        _isUpdatingPosition = false;
        OnPropertyChanged(nameof(TimeText));
        Translation.OnPlaybackPosition(position);
    }

    private void TogglePlayPause()
    {
        if (Player.PlaybackSession.PlaybackState == MediaPlaybackState.Playing) Player.Pause();
        else Player.Play();
    }

    private void SeekBy(double seconds)
    {
        Player.PlaybackSession.Position =
            TimeSpan.FromSeconds(Math.Clamp(PositionSeconds + seconds, 0, DurationSeconds));
    }

    private void RefreshAudioTracks()
    {
        AudioTracks.Clear();
        if (_playbackItem is null) return;
        for (var trackIndex = 0; trackIndex < _playbackItem.AudioTracks.Count; trackIndex++)
        {
            AudioTracks.Add(new ChoiceOption<int>(trackIndex,
                TrackLabel(_playbackItem.AudioTracks[trackIndex].Label, _playbackItem.AudioTracks[trackIndex].Language,
                    trackIndex)));
        }

        _selectedAudioIndex = AudioTracks.Count == 0
            ? -1
            : Math.Clamp(_playbackItem.AudioTracks.SelectedIndex, 0, AudioTracks.Count - 1);
        OnPropertyChanged(nameof(SelectedAudioIndex));
    }

    private void RefreshSubtitleTracks()
    {
        SubtitleTracks.Clear();
        SubtitleTracks.Add(new ChoiceOption<int>(NoSubtitles, LocalizationService.Instance.Get("Player_SubtitlesOff")));
        if (_playbackItem is null) return;
        for (var trackIndex = 0; trackIndex < _playbackItem.TimedMetadataTracks.Count; trackIndex++)
        {
            var track = _playbackItem.TimedMetadataTracks[trackIndex];
            if (track.TimedMetadataKind is TimedMetadataKind.Subtitle or TimedMetadataKind.Caption)
            {
                SubtitleTracks.Add(new ChoiceOption<int>(trackIndex,
                    TrackLabel(track.Label, track.Language, trackIndex)));
            }
        }

        _selectedSubtitleIndex = SubtitleTracks.Count > 1 ? 1 : 0;
        OnPropertyChanged(nameof(SelectedSubtitleIndex));
        ApplySubtitleSelection(Translation.IsActive);
    }

    /// <summary>Shows the chosen platform subtitle track, or none while the translation overlay is active.</summary>
    private void ApplySubtitleSelection(bool suppressedByTranslation)
    {
        if (_playbackItem is null) return;
        var selected =
            suppressedByTranslation || SelectedSubtitleIndex < 0 || SelectedSubtitleIndex >= SubtitleTracks.Count
                ? NoSubtitles
                : SubtitleTracks[SelectedSubtitleIndex].Value;
        for (var trackIndex = 0; trackIndex < _playbackItem.TimedMetadataTracks.Count; trackIndex++)
        {
            var mode = trackIndex == selected
                ? TimedMetadataTrackPresentationMode.PlatformPresented
                : TimedMetadataTrackPresentationMode.Disabled;
            _playbackItem.TimedMetadataTracks.SetPresentationMode((uint)trackIndex, mode);
        }
    }

    private static string TrackLabel(string? label, string? language, int trackIndex)
    {
        var parts = new[] { label, language }.Where(part => !string.IsNullOrWhiteSpace(part)).Distinct().ToList();
        return parts.Count > 0
            ? string.Join(" · ", parts)
            : LocalizationService.Instance.Format("Player_TrackNumber", trackIndex + 1);
    }
}
