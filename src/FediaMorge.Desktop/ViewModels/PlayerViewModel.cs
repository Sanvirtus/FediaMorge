// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using Avalonia.Media.Imaging;
using Avalonia.Threading;
using FediaMorge.Desktop.Interfaces;
using FediaMorge.Desktop.Models;
using FediaMorge.Desktop.Services;
using FediaMorge.Presentation.Helpers;

namespace FediaMorge.Desktop.ViewModels;

/// <summary>The player at the bottom of the window, for songs of the generator, playlists and radio alike.</summary>
public sealed class PlayerViewModel : ObservableObject
{
    private const double RestartThresholdSeconds = 3; // "previous" restarts a song that has played longer
    private const double FullVolume = 100;
    private static readonly TimeSpan TickInterval = TimeSpan.FromMilliseconds(250);

    private readonly DesktopServices _services;
    private readonly DispatcherTimer _timer = new() { Interval = TickInterval };
    private Bitmap? _cover;
    private bool _hasStopped = true;
    private PlaybackItem? _item;
    private IPlaybackOwner? _owner;

    /// <summary>Creates the player.</summary>
    public PlayerViewModel(DesktopServices services)
    {
        _services = services;
        PlayPauseCommand = new RelayCommand(PlayOrPause);
        NextCommand = new RelayCommand(() => (_owner ?? FirstOwner)?.PlayNext(false));
        PreviousCommand = new RelayCommand(PlayPrevious);
        services.Player.Volume = Volume / FullVolume;
        services.Player.Finished += (_, _) => Dispatcher.UIThread.Post(OnFinished);
        services.Player.Failed += (_, failure) => Dispatcher.UIThread.Post(() => OnFailed(failure));
        _timer.Tick += (_, _) => NotifyPosition();
    }

    /// <summary>What the play button starts when nothing was played yet.</summary>
    public IPlaybackOwner? FirstOwner { get; set; }

    public RelayCommand PlayPauseCommand { get; }

    public RelayCommand NextCommand { get; }

    public RelayCommand PreviousCommand { get; }

    public string Title => _item?.Title ?? "Fedia Morge";

    public string Details => _item?.Details ?? string.Empty;

    /// <summary>The cover, or null for the icon.</summary>
    public Bitmap? Cover
    {
        get => _cover;
        private set => SetProperty(ref _cover, value);
    }

    public bool IsPlaying => _services.Player.IsPlaying;

    /// <summary>False for a live stream, which has no other place to go to.</summary>
    public bool CanSeek => _item?.Duration is not null;

    public double DurationSeconds => _item?.Duration?.TotalSeconds ?? 1;

    /// <summary>The playing position; setting it seeks.</summary>
    public double PositionSeconds
    {
        get => !CanSeek ? 0 : _hasStopped ? DurationSeconds : _services.Player.Position.TotalSeconds;
        set
        {
            if (_item is null || !CanSeek || Math.Abs(value - PositionSeconds) < TickInterval.TotalSeconds) return;
            if (_hasStopped) Start();
            _services.Player.Seek(TimeSpan.FromSeconds(value));
            NotifyPosition();
        }
    }

    /// <summary>"01:05 / 03:12", or just the time that a live stream has played.</summary>
    public string TimeText => _item switch
    {
        null => string.Empty,
        { Duration: { } duration } => $"{DisplayFormatter.Time(TimeSpan.FromSeconds(PositionSeconds))} / " +
                                      DisplayFormatter.Time(duration),
        _ => DisplayFormatter.Time(_services.Player.Position)
    };

    /// <summary>0 to 100.</summary>
    public double Volume
    {
        get => _services.Settings.Current.Music.Volume;
        set
        {
            _services.Settings.Current.Music.Volume = value;
            _services.Player.Volume = value / FullVolume;
            _services.Settings.ScheduleSave();
            OnPropertyChanged();
        }
    }

    /// <summary>Raised before something starts to play.</summary>
    public event EventHandler? Starting;

    /// <summary>Plays <paramref name="item" />; <paramref name="owner" /> is asked for the next one.</summary>
    public void Play(IPlaybackOwner owner, PlaybackItem item)
    {
        _owner = owner;
        Cover = null;
        ShowTexts(item);
        Start();
    }

    /// <summary>Shows changed texts of what is playing.</summary>
    public void ShowTexts(PlaybackItem item)
    {
        _item = item;
        OnPropertyChanged(nameof(Title));
        OnPropertyChanged(nameof(Details));
        OnPropertyChanged(nameof(CanSeek));
        OnPropertyChanged(nameof(DurationSeconds));
        NotifyPosition();
    }

    /// <summary>Shows a cover; a picture that cannot be read is left out.</summary>
    public void ShowCover(byte[]? picture)
    {
        Cover = null;
        if (picture is null) return;
        try
        {
            Cover = new Bitmap(new MemoryStream(picture));
        }
        catch (Exception exception) when (exception is ArgumentException or InvalidOperationException)
        {
            // Some files carry a damaged cover.
        }
    }

    /// <summary>Pauses, for example because a video starts.</summary>
    public void Pause()
    {
        if (!IsPlaying) return;
        if (CanSeek) _services.Player.Pause();
        else StopLiveStream();
        NotifyPlaying();
    }

    /// <summary>Stops everything when the program ends.</summary>
    public void Close()
    {
        _timer.Stop();
    }

    private void PlayOrPause()
    {
        if (_item is null) FirstOwner?.PlayNext(false);
        else if (IsPlaying) Pause();
        else if (_hasStopped) Start();
        else
        {
            Starting?.Invoke(this, EventArgs.Empty);
            _services.Player.Resume();
        }

        NotifyPlaying();
    }

    private void PlayPrevious()
    {
        var restarts = CanSeek && PositionSeconds > RestartThresholdSeconds;
        if (!restarts && _owner?.PlayPrevious() == true) return;
        if (_item is not null) Start();
    }

    private void Start()
    {
        Starting?.Invoke(this, EventArgs.Empty);
        _hasStopped = false;
        _services.Player.Play(_item!.Open());
        NotifyPlaying();
    }

    /// <summary>A paused live stream would go on where it was; closed, it starts again with what is on air.</summary>
    private void StopLiveStream()
    {
        _services.Player.Stop();
        _hasStopped = true;
    }

    private void OnFinished()
    {
        if (IsPlaying) return; // something else was started at the last moment
        _hasStopped = true;
        NotifyPlaying();
        _owner?.PlayNext(true);
    }

    private void OnFailed(AudioOutputException failure)
    {
        if (IsPlaying) return;
        _hasStopped = true;
        NotifyPlaying();
        var reason = (failure.InnerException ?? failure).Message;
        _services.ShowError(_services.Localization.Format("Music_PlaybackFailed", Title, reason));
    }

    private void NotifyPlaying()
    {
        if (IsPlaying) _timer.Start();
        else _timer.Stop();
        OnPropertyChanged(nameof(IsPlaying));
        NotifyPosition();
    }

    private void NotifyPosition()
    {
        OnPropertyChanged(nameof(PositionSeconds));
        OnPropertyChanged(nameof(TimeText));
    }
}
