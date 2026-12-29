// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using Avalonia;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using FediaMorge.Audio.Services;
using FediaMorge.Desktop.Helpers;
using FediaMorge.Desktop.Services;
using FediaMorge.FFmpeg.Services;
using FediaMorge.Media.Models;
using FediaMorge.Presentation.Helpers;

namespace FediaMorge.Desktop.ViewModels;

/// <summary>
///     The video player. The sound is the clock: it plays on a player of its own, and the pictures follow the time
///     that is heard. Tracks and subtitles are in the other part.
/// </summary>
public sealed partial class VideoViewModel : ObservableObject
{
    private const double FullVolume = 100;
    private const double SkipSeconds = 10;
    private static readonly double[] SpeedValues = [0.5, 0.75, 1, 1.25, 1.5, 1.75, 2, 2.5, 3];
    private static readonly TimeSpan PictureInterval = TimeSpan.FromMilliseconds(10);
    private static readonly TimeSpan SeekDelay = TimeSpan.FromMilliseconds(120); // dragging the slider seeks once

    private readonly PcmPlayer _player = new(PcmDeviceFactory.Open);
    private readonly DispatcherTimer _seekTimer = new() { Interval = SeekDelay };
    private readonly DesktopServices _services;
    private readonly DispatcherTimer _timer;
    private bool _hasEnded;
    private MediaInfo? _media;
    private WriteableBitmap? _picture;
    private VideoFrameReader? _reader;
    private int _request;
    private TimeSpan? _seekTarget;
    private long _shownSecond = -1;

    /// <summary>Creates an empty player.</summary>
    public VideoViewModel(DesktopServices services)
    {
        _services = services;
        Speeds = SpeedValues.Select(speed => new ChoiceOption<double>(speed, $"{speed:0.##}×")).ToList();
        Translation = new SubtitleTranslationViewModel(services, _ => { });
        PlayPauseCommand = new RelayCommand(PlayOrPause);
        SkipBackCommand = new RelayCommand(() => PositionSeconds -= SkipSeconds);
        SkipForwardCommand = new RelayCommand(() => PositionSeconds += SkipSeconds);
        _player.Volume = Volume / FullVolume;
        _player.Finished += (_, _) => Dispatcher.UIThread.Post(OnFinished);
        _player.Failed += (_, failure) => Dispatcher.UIThread.Post(() => OnFailed(failure));
        _timer = new DispatcherTimer(PictureInterval, DispatcherPriority.Render, (_, _) => OnTick());
        _timer.Stop();
        _seekTimer.Tick += (_, _) => FinishSeek();
    }

    public RelayCommand PlayPauseCommand { get; }

    public RelayCommand SkipBackCommand { get; }

    public RelayCommand SkipForwardCommand { get; }

    /// <summary>The open file, or null.</summary>
    public string? FilePath => _media?.Path;

    public string FileName => Path.GetFileName(FilePath) ?? string.Empty;

    /// <summary>The picture on the screen; its contents change while the video plays.</summary>
    public WriteableBitmap? Picture
    {
        get => _picture;
        private set => SetProperty(ref _picture, value);
    }

    public bool IsPlaying => _player.IsPlaying;

    public double DurationSeconds => Math.Max(1, _media?.Duration.TotalSeconds ?? 1);

    /// <summary>The playing position; setting it seeks.</summary>
    public double PositionSeconds
    {
        get => Position.TotalSeconds;
        set
        {
            var target = TimeSpan.FromSeconds(Math.Clamp(value, 0, DurationSeconds));
            if (_media is null || Math.Abs((target - Position).TotalSeconds) < 1) return;
            _seekTarget = target;
            _seekTimer.Stop();
            _seekTimer.Start();
            NotifyPosition();
        }
    }

    /// <summary>"01:05 / 03:12".</summary>
    public string TimeText => _media is null
        ? string.Empty
        : $"{DisplayFormatter.Time(Position)} / {DisplayFormatter.Time(_media.Duration)}";

    /// <summary>0 to 100.</summary>
    public double Volume
    {
        get => _services.Settings.Current.PlayerVolume;
        set
        {
            _services.Settings.Current.PlayerVolume = value;
            _player.Volume = value / FullVolume;
            _services.Settings.ScheduleSave();
            OnPropertyChanged();
        }
    }

    public IReadOnlyList<ChoiceOption<double>> Speeds { get; }

    /// <summary>The chosen speed; it is kept for the next video.</summary>
    public ChoiceOption<double>? SelectedSpeed
    {
        get => Speeds.FirstOrDefault(speed => Math.Abs(speed.Value - _services.Settings.Current.PlaybackSpeed) < 0.01)
               ?? Speeds.First(speed => speed.Value == 1);
        set
        {
            if (value is null || value == SelectedSpeed) return;
            _services.Settings.Current.PlaybackSpeed = value.Value;
            _services.Settings.ScheduleSave();
            OnPropertyChanged();
            Restart();
        }
    }

    private TimeSpan Position =>
        _seekTarget ?? (_hasEnded && _media is not null ? _media.Duration : _player.HeardPosition);

    /// <summary>Raised when <see cref="Picture" /> has new contents.</summary>
    public event EventHandler? PictureChanged;

    /// <summary>Raised when the video starts to play.</summary>
    public event EventHandler? Starting;

    /// <summary>Opens a video and plays it.</summary>
    public async Task OpenAsync(string path)
    {
        Close();
        var request = _request;
        var media = await _services.Videos.InspectAsync(path);
        if (request != _request) return; // closed, or another one was opened
        if (media.Video is null)
            throw new ConversionException(_services.Localization.Format("Main_UnsupportedFile",
                Path.GetFileName(path)));
        _media = media;
        ShowTracks();
        OnPropertyChanged(nameof(FileName));
        OnPropertyChanged(nameof(DurationSeconds));
        StartAt(TimeSpan.Zero, false);
        await LoadSubtitlesAsync(request);
    }

    /// <summary>Stops and releases the video.</summary>
    public void Close()
    {
        _request++;
        _timer.Stop();
        _seekTimer.Stop();
        _seekTarget = null;
        _player.Stop();
        _reader?.Dispose();
        _reader = null;
        _media = null;
        Picture = null;
        CloseSubtitles();
        OnPropertyChanged(nameof(FileName));
        NotifyPlaying();
    }

    /// <summary>Pauses, for example because music starts or another page shows.</summary>
    public void Pause()
    {
        if (!IsPlaying) return;
        _player.Pause();
        NotifyPlaying();
    }

    private void PlayOrPause()
    {
        if (_media is null) return;
        if (IsPlaying) _player.Pause();
        else if (_hasEnded) StartAt(TimeSpan.Zero, false);
        else
        {
            Starting?.Invoke(this, EventArgs.Empty);
            _player.Resume();
        }

        NotifyPlaying();
    }

    /// <summary>Opens sound and pictures at <paramref name="time" />.</summary>
    private void StartAt(TimeSpan time, bool isPaused)
    {
        if (_media?.Video is not { } video) return;
        if (!isPaused) Starting?.Invoke(this, EventArgs.Empty);
        _hasEnded = false;
        _seekTarget = null;
        _reader?.Dispose();
        _reader = new VideoFrameReader(_media.Path, video, time);
        if (Picture?.PixelSize != new PixelSize(_reader.Width, _reader.Height))
            Picture = BitmapFactory.CreateForVideo(_reader.Width, _reader.Height);

        var speed = SelectedSpeed!.Value;
        IPcmSource sound = SelectedAudioTrack is { } track
            ? new FFmpegPcmSource(_media.Path, _media.Duration, track.Value, speed, true)
            : new SilentPcmSource(_media.Duration, speed);
        sound.Seek((long)(time.TotalSeconds * sound.SampleRate));
        _player.Play(sound, isPaused);
        _timer.Start();
        NotifyPlaying();
    }

    /// <summary>Opens the video again at the same place, after another track or speed was chosen.</summary>
    private void Restart()
    {
        if (_media is not null && !_hasEnded) StartAt(Position, !IsPlaying);
    }

    private void FinishSeek()
    {
        _seekTimer.Stop();
        if (_seekTarget is { } target) StartAt(target, !IsPlaying && !_hasEnded);
    }

    private void OnTick()
    {
        var time = IsPlaying ? _player.HeardPosition : _player.Position;
        if (_reader?.TakeFrameFor(time) is { } frame && Picture is not null)
        {
            BitmapFactory.Fill(Picture, frame.Pixels);
            _reader.GiveBack(frame);
            PictureChanged?.Invoke(this, EventArgs.Empty);
        }

        ShowSubtitlesAt(time);
        if ((long)time.TotalSeconds == _shownSecond) return;
        _shownSecond = (long)time.TotalSeconds;
        NotifyPosition();
    }

    private void OnFinished()
    {
        if (IsPlaying || _media is null) return;
        _hasEnded = true;
        NotifyPlaying();
    }

    private void OnFailed(AudioOutputException failure)
    {
        if (_media is null) return;
        _hasEnded = true;
        NotifyPlaying();
        _services.ShowError(_services.Localization.Format("Music_PlaybackFailed", FileName,
            (failure.InnerException ?? failure).Message));
    }

    private void NotifyPlaying()
    {
        OnPropertyChanged(nameof(IsPlaying));
        NotifyPosition();
    }

    private void NotifyPosition()
    {
        OnPropertyChanged(nameof(PositionSeconds));
        OnPropertyChanged(nameof(TimeText));
    }
}
