// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using Microsoft.UI.Xaml.Media;

namespace FediaMorge.App.ViewModels.Music;

/// <summary>Bindable player state; user preferences are remembered in the settings.</summary>
public sealed partial class MusicPlayerViewModel
{
    private const double PercentScale = 100.0;
    private const string PlayGlyph = "";
    private const string PauseGlyph = "";
    private const string RepeatAllGlyph = "";
    private const string RepeatOneGlyph = "";
    private const string VolumeGlyph = "";
    private const string MutedGlyph = "";
    private double _balance;
    private double _durationSeconds;
    private string? _errorMessage;
    private bool _isMuted;
    private bool _isPlaying;
    private bool _isShuffleEnabled;
    private bool _isUpdatingPosition;
    private double _positionSeconds;
    private RepeatMode _repeatMode;

    private double _volume;

    /// <summary>0–100.</summary>
    public double Volume
    {
        get => _volume;
        set
        {
            if (!SetProperty(ref _volume, value)) return;
            Player.Volume = value / PercentScale;
            _settings.Volume = value;
            _services.Settings.ScheduleSave();
        }
    }

    public bool IsMuted
    {
        get => _isMuted;
        set
        {
            if (!SetProperty(ref _isMuted, value)) return;
            Player.IsMuted = value;
            _settings.IsMuted = value;
            _services.Settings.ScheduleSave();
            OnPropertyChanged(nameof(MuteGlyph));
        }
    }

    /// <summary>-1 (left) … 0 (center) … 1 (right).</summary>
    public double Balance
    {
        get => _balance;
        set
        {
            if (!SetProperty(ref _balance, value)) return;
            Player.AudioBalance = value;
            _settings.Balance = value;
            _services.Settings.ScheduleSave();
        }
    }

    public bool IsShuffleEnabled
    {
        get => _isShuffleEnabled;
        set
        {
            if (!SetProperty(ref _isShuffleEnabled, value)) return;
            _order.SetShuffle(value);
            _settings.IsShuffleEnabled = value;
            _services.Settings.ScheduleSave();
        }
    }

    public RepeatMode RepeatMode
    {
        get => _repeatMode;
        private set
        {
            if (!SetProperty(ref _repeatMode, value)) return;
            _order.RepeatMode = value;
            _settings.RepeatMode = value;
            _services.Settings.ScheduleSave();
            OnPropertyChanged(nameof(RepeatGlyph));
            OnPropertyChanged(nameof(RepeatLabel));
            OnPropertyChanged(nameof(IsRepeatEnabled));
        }
    }

    public string RepeatGlyph => RepeatMode == RepeatMode.One ? RepeatOneGlyph : RepeatAllGlyph;

    /// <summary>Highlights the repeat button unless repeat is off.</summary>
    public bool IsRepeatEnabled => RepeatMode != RepeatMode.Off;

    public string RepeatLabel => _services.Localization.Get(RepeatMode switch
    {
        RepeatMode.Off => "Music_RepeatOff",
        RepeatMode.One => "Music_RepeatOne",
        _ => "Music_RepeatAll"
    });

    public string MuteGlyph => IsMuted ? MutedGlyph : VolumeGlyph;

    public bool IsPlaying
    {
        get => _isPlaying;
        private set
        {
            if (SetProperty(ref _isPlaying, value)) OnPropertyChanged(nameof(PlayPauseGlyph));
        }
    }

    public string PlayPauseGlyph => IsPlaying ? PauseGlyph : PlayGlyph;

    /// <summary>Playback position; setting it from the seek bar seeks.</summary>
    public double PositionSeconds
    {
        get => _positionSeconds;
        set
        {
            if (!SetProperty(ref _positionSeconds, value)) return;
            if (!_isUpdatingPosition && CanSeek) Player.PlaybackSession.Position = TimeSpan.FromSeconds(value);
            OnPropertyChanged(nameof(TimeText));
            OnPropertyChanged(nameof(SeekValue));
        }
    }

    /// <summary>Track length; 0 for live radio.</summary>
    public double DurationSeconds
    {
        get => _durationSeconds;
        private set
        {
            if (!SetProperty(ref _durationSeconds, value)) return;
            OnPropertyChanged(nameof(TimeText));
            OnPropertyChanged(nameof(CanSeek));
            OnPropertyChanged(nameof(SeekMaximum));
            OnPropertyChanged(nameof(SeekValue));
        }
    }

    /// <summary>The seek bar position: the playback position for files, held at the start for live radio.</summary>
    public double SeekValue
    {
        get => CanSeek ? PositionSeconds : 0;
        set
        {
            if (CanSeek) PositionSeconds = value;
        }
    }

    /// <summary>Live streams cannot be seeked.</summary>
    public bool CanSeek => DurationSeconds > 0;

    /// <summary>The seek bar's maximum (a non-zero value keeps the slider valid while nothing is loaded).</summary>
    public double SeekMaximum => Math.Max(DurationSeconds, 1);

    /// <summary>"01:23 / 04:56", or just the elapsed time for live radio.</summary>
    public string TimeText
    {
        get
        {
            var elapsed = DisplayFormatter.Time(TimeSpan.FromSeconds(PositionSeconds));
            return CanSeek ? $"{elapsed} / {DisplayFormatter.Time(TimeSpan.FromSeconds(DurationSeconds))}" : elapsed;
        }
    }

    /// <summary>A playback problem shown in an info bar; null when there is none.</summary>
    public string? ErrorMessage
    {
        get => _errorMessage;
        set
        {
            if (SetProperty(ref _errorMessage, value)) OnPropertyChanged(nameof(HasError));
        }
    }

    public bool HasError => !string.IsNullOrEmpty(ErrorMessage);

    /// <summary>The cover art of the current track, or null.</summary>
    public ImageSource? CoverImage
    {
        get => _coverImage;
        private set
        {
            if (SetProperty(ref _coverImage, value)) OnPropertyChanged(nameof(HasCover));
        }
    }

    public bool HasCover => CoverImage is not null;

    private void RestorePreferences()
    {
        _volume = Math.Clamp(_settings.Volume, 0, PercentScale);
        _isMuted = _settings.IsMuted;
        _balance = Math.Clamp(_settings.Balance, -1, 1);
        _isShuffleEnabled = _settings.IsShuffleEnabled;
        _repeatMode = _settings.RepeatMode;
        _selectedTabIndex = _settings.SelectedTabIndex;
        Player.Volume = _volume / PercentScale;
        Player.IsMuted = _isMuted;
        Player.AudioBalance = _balance;
        _order.RepeatMode = _repeatMode;
        _order.SetShuffle(_isShuffleEnabled);
    }

    private void CycleRepeatMode()
    {
        RepeatMode = RepeatMode switch
        {
            RepeatMode.All => RepeatMode.One,
            RepeatMode.One => RepeatMode.Off,
            _ => RepeatMode.All
        };
    }
}
