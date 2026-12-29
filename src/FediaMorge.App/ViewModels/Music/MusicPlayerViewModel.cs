// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Runtime.InteropServices;
using Windows.Media.Core;
using Windows.Media.Playback;
using FediaMorge.App.Enums;
using FediaMorge.App.Helpers.Diagnostics;
using FediaMorge.App.Services;
using FediaMorge.Music.Helpers.Playlists;
using Microsoft.UI.Dispatching;

namespace FediaMorge.App.ViewModels.Music;

/// <summary>
///     The music and internet radio player (AIMP-style): playlists with shuffle and repeat, saved radio stations,
///     volume/balance, "now playing" details with cover art, and Windows media keys. Built on the Windows
///     <see cref="MediaPlayer" />, so every codec installed in Windows (MP3, FLAC, AAC, Opus, Vorbis, WMA…) plays.
/// </summary>
public sealed partial class MusicPlayerViewModel : ObservableObject
{
    private const double RestartThresholdSeconds = 3; // "Previous" restarts the track when it has played this long
    private static readonly TimeSpan TickInterval = TimeSpan.FromMilliseconds(250);
    private readonly PlaybackOrder _order = new();

    private readonly AppServices _services;
    private readonly MusicPlayerSettings _settings;
    private readonly DispatcherQueueTimer _tickTimer;
    private int _consecutiveFailures;
    private bool _isInitialized;
    private bool _isLiveStream;
    private int _playbackGeneration; // results of superseded track loads are ignored
    private MusicSource _source = MusicSource.None;

    /// <summary>Creates the player; call <see cref="InitializeAsync" /> before showing it.</summary>
    public MusicPlayerViewModel(AppServices services)
    {
        _services = services;
        _settings = services.Settings.Current.Music;
        RestorePreferences();

        Player.MediaOpened += (_, _) => RunOnUiThread(OnMediaOpened);
        Player.MediaEnded += (_, _) => RunOnUiThread(() => RunSafely(() => PlayNextAsync(true)));
        Player.MediaFailed += (player, failure) =>
            RunOnUiThread(() => RunSafely(() => OnMediaFailedAsync(failure.ErrorMessage)));
        Player.PlaybackSession.PlaybackStateChanged +=
            (session, _) => IsPlaying = session.PlaybackState == MediaPlaybackState.Playing;
        ConfigureMediaKeys();

        PlayPauseCommand = new RelayCommand(() => RunSafely(TogglePlayPauseAsync));
        NextCommand = new RelayCommand(() => RunSafely(() => PlayNextAsync(false)));
        PreviousCommand = new RelayCommand(() => RunSafely(PlayPreviousAsync));
        ToggleShuffleCommand = new RelayCommand(() => IsShuffleEnabled = !IsShuffleEnabled);
        CycleRepeatCommand = new RelayCommand(CycleRepeatMode);
        ToggleMuteCommand = new RelayCommand(() => IsMuted = !IsMuted);
        DismissErrorCommand = new RelayCommand(() => ErrorMessage = null);
        ShowMiniPlayerCommand = new RelayCommand(() => MiniPlayerRequested?.Invoke(this, EventArgs.Empty));
        InitializePlaylistCommands();
        InitializeGenerator();

        _tickTimer = DispatcherQueue.GetForCurrentThread().CreateGuardedTimer(TickInterval, OnTick);
    }

    /// <summary>The Windows media player (audio only; no video surface is attached).</summary>
    public MediaPlayer Player { get; } = new() { AutoPlay = true, AudioCategory = MediaPlayerAudioCategory.Media };

    public RelayCommand PlayPauseCommand { get; }

    public RelayCommand NextCommand { get; }

    public RelayCommand PreviousCommand { get; }

    public RelayCommand ToggleShuffleCommand { get; }

    public RelayCommand CycleRepeatCommand { get; }

    public RelayCommand ToggleMuteCommand { get; }

    public RelayCommand DismissErrorCommand { get; }

    /// <summary>Switches to the compact always-on-top player.</summary>
    public RelayCommand ShowMiniPlayerCommand { get; }

    /// <summary>Raised when the user asks for the mini player (the main window opens it).</summary>
    public event EventHandler? MiniPlayerRequested;

    /// <summary>Loads the saved playlists and radio stations (once).</summary>
    public async Task InitializeAsync()
    {
        if (_isInitialized) return;
        _isInitialized = true;
        await LoadLibraryAsync();
        await LoadStationsAsync();
    }

    /// <summary>Pauses playback (used when a video starts playing).</summary>
    public void Pause()
    {
        Player.Pause();
    }

    /// <summary>
    ///     Stops playback and frees the Windows media player for good (the app is closing). A player still playing while
    ///     WinUI tears the windows down makes the process end with a fail-fast instead of exiting normally.
    /// </summary>
    public void Shutdown()
    {
        Stop();
        Player.Dispose();
    }

    /// <summary>Stops playback and releases the stream.</summary>
    public void Stop()
    {
        _playbackGeneration++;
        StopMetadataWatch();
        _tickTimer.Stop();
        Player.Pause();
        Player.Source = null;
        PositionSeconds = 0;
        DurationSeconds = 0;
        IsPlaying = false;
    }

    private async Task TogglePlayPauseAsync()
    {
        if (Player.Source is null)
        {
            await StartFromSelectionAsync();
            return;
        }

        if (IsPlaying) Player.Pause();
        else Player.Play();
    }

    /// <summary>Nothing loaded yet: play the current/first track, the first station, or the generator's last genre.</summary>
    private async Task StartFromSelectionAsync()
    {
        if (SelectedTabIndex == GeneratorTabIndex)
        {
            await PlayNewGeneratedAsync(FindGenreCard(_settings.GeneratorGenreId));
            return;
        }

        if (SelectedTabIndex == RadioTabIndex && Stations.Count > 0)
        {
            await PlayStationAsync(_currentStation ?? Stations[0]);
            return;
        }

        if (Tracks.Count > 0) await PlayTrackAtAsync(Math.Max(_order.CurrentIndex, 0));
    }

    /// <summary>Plays <paramref name="entry" />; stream addresses that point to .pls/.m3u files are resolved first.</summary>
    private async Task PlayEntryAsync(PlaylistEntry entry, MusicSource source)
    {
        var generation = ++_playbackGeneration;
        StopMetadataWatch();
        _source = source;
        SetCurrentGenre(null);
        _isLiveStream = entry.Kind == PlaylistEntryKind.Stream;
        ErrorMessage = null;
        ShowNowPlaying(entry);
        try
        {
            var address = entry.Kind == PlaylistEntryKind.Stream
                ? await _services.StreamAddresses.ResolveAsync(new Uri(entry.Location))
                : new Uri(entry.Location);
            if (generation != _playbackGeneration) return;

            var item = new MediaPlaybackItem(MediaSource.CreateFromUri(address));
            Player.Source = item;
            Player.Play();
            _tickTimer.Start();
            if (entry.Kind == PlaylistEntryKind.Stream) StartMetadataWatch(address, item);
            else await LoadFileDetailsAsync(entry, item, generation);
        }
        catch (Exception exception) when (exception is HttpRequestException or UriFormatException or IOException
                                              or COMException or TaskCanceledException)
        {
            await OnMediaFailedAsync(exception.Message);
        }
    }

    private async Task PlayNextAsync(bool isTrackFinished)
    {
        if (_source == MusicSource.Generator)
        {
            await PlayNextGeneratedAsync();
            return;
        }

        if (_source == MusicSource.Radio)
        {
            if (!isTrackFinished) await PlayAdjacentStationAsync(1);
            return;
        }

        var index = _order.Next(isTrackFinished);
        if (index is null) Stop();
        else await PlayTrackAtAsync(index.Value);
    }

    private async Task PlayPreviousAsync()
    {
        if (_source == MusicSource.Generator)
        {
            await PlayPreviousGeneratedAsync();
            return;
        }

        if (_source == MusicSource.Radio)
        {
            await PlayAdjacentStationAsync(-1);
            return;
        }

        if (PositionSeconds > RestartThresholdSeconds && Player.Source is not null)
        {
            Player.PlaybackSession.Position = TimeSpan.Zero;
            return;
        }

        if (_order.Previous() is { } index) await PlayTrackAtAsync(index);
    }

    private void OnMediaOpened()
    {
        _consecutiveFailures = 0;
        var duration = Player.PlaybackSession.NaturalDuration;
        DurationSeconds =
            !_isLiveStream && duration > TimeSpan.Zero ? duration.TotalSeconds : 0; // radio reports bogus lengths
    }

    /// <summary>Shows the error; in a playlist, skips to the next track unless every track has failed in a row.</summary>
    private async Task OnMediaFailedAsync(string reason)
    {
        ErrorMessage = _services.Localization.Format("Music_PlaybackFailed", NowPlayingTitle, reason);
        IsPlaying = false;
        if (_source != MusicSource.Playlist || ++_consecutiveFailures >= Tracks.Count) return;
        await PlayNextAsync(true);
    }

    /// <summary>Polls the position: MediaPlayer events arrive on worker threads and would flood the UI.</summary>
    private void OnTick()
    {
        _isUpdatingPosition = true;
        PositionSeconds = Player.PlaybackSession.Position.TotalSeconds;
        _isUpdatingPosition = false;
    }

    /// <summary>
    ///     Runs player work started by a button, a media key or a player event. Nothing awaits these calls, so any
    ///     unexpected failure is shown in the player's info bar instead of disappearing silently.
    /// </summary>
    private async void RunSafely(Func<Task> action)
    {
        try
        {
            await action();
        }
        catch (Exception exception)
        {
            DiagnosticLog.WriteError("music player", exception);
            ErrorMessage = exception.Message;
        }
    }

    /// <summary>Lets the keyboard media keys and the Windows media flyout control the player.</summary>
    private void ConfigureMediaKeys()
    {
        Player.CommandManager.NextBehavior.EnablingRule = MediaCommandEnablingRule.Always;
        Player.CommandManager.PreviousBehavior.EnablingRule = MediaCommandEnablingRule.Always;
        Player.CommandManager.NextReceived += (manager, args) =>
        {
            args.Handled = true;
            RunOnUiThread(() => RunSafely(() => PlayNextAsync(false)));
        };
        Player.CommandManager.PreviousReceived += (manager, args) =>
        {
            args.Handled = true;
            RunOnUiThread(() => RunSafely(PlayPreviousAsync));
        };
    }
}
