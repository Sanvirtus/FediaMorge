// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.App.ViewModels.VideoPlayer;

/// <summary>Bindable properties of the video player (kept separate to keep each file focused).</summary>
public sealed partial class VideoPlayerViewModel
{
    public bool IsPlaying
    {
        get => _isPlaying;
        private set
        {
            if (SetProperty(ref _isPlaying, value)) OnPropertyChanged(nameof(PlayPauseGlyph));
        }
    }

    /// <summary>Segoe Fluent Icons glyph: Pause while playing, Play otherwise.</summary>
    public string PlayPauseGlyph => IsPlaying ? "" : "";

    /// <summary>Playback position; setting it from the UI (slider) seeks.</summary>
    public double PositionSeconds
    {
        get => _positionSeconds;
        set
        {
            if (!SetProperty(ref _positionSeconds, value) || _isUpdatingPosition) return;
            Player.PlaybackSession.Position = TimeSpan.FromSeconds(value);
        }
    }

    public double DurationSeconds
    {
        get => _durationSeconds;
        private set
        {
            if (SetProperty(ref _durationSeconds, value)) OnPropertyChanged(nameof(TimeText));
        }
    }

    /// <summary>"01:02 / 45:10".</summary>
    public string TimeText =>
        $"{DisplayFormatter.Time(TimeSpan.FromSeconds(PositionSeconds))} / {DisplayFormatter.Time(TimeSpan.FromSeconds(DurationSeconds))}";

    /// <summary>Volume 0–100; remembered between sessions.</summary>
    public double Volume
    {
        get => _volume;
        set
        {
            if (!SetProperty(ref _volume, value)) return;
            Player.Volume = value / PercentScale;
            _settings.Current.PlayerVolume = value;
            _settings.ScheduleSave();
        }
    }

    /// <summary>Mute state; remembered between sessions.</summary>
    public bool IsMuted
    {
        get => _isMuted;
        set
        {
            if (!SetProperty(ref _isMuted, value)) return;
            Player.IsMuted = value;
            OnPropertyChanged(nameof(VolumeGlyph));
            _settings.Current.PlayerMuted = value;
            _settings.ScheduleSave();
        }
    }

    /// <summary>Segoe Fluent Icons glyph: Mute or Volume.</summary>
    public string VolumeGlyph => IsMuted ? "" : "";

    /// <summary>Index into <see cref="Speeds" />.</summary>
    public int SelectedSpeedIndex
    {
        get => _selectedSpeedIndex;
        set
        {
            if (value < 0 || !SetProperty(ref _selectedSpeedIndex, value)) return;
            Player.PlaybackSession.PlaybackRate = Speeds[value].Value;
            _settings.Current.PlaybackSpeed = Speeds[value].Value;
            _settings.ScheduleSave();
        }
    }

    /// <summary>Index into <see cref="AudioTracks" />.</summary>
    public int SelectedAudioIndex
    {
        get => _selectedAudioIndex;
        set
        {
            if (value < 0 || !SetProperty(ref _selectedAudioIndex, value) || _playbackItem is null ||
                value >= AudioTracks.Count) return;
            _playbackItem.AudioTracks.SelectedIndex = AudioTracks[value].Value;
        }
    }

    /// <summary>Index into <see cref="SubtitleTracks" /> (0 = off).</summary>
    public int SelectedSubtitleIndex
    {
        get => _selectedSubtitleIndex;
        set
        {
            if (value < 0 || !SetProperty(ref _selectedSubtitleIndex, value)) return;
            ApplySubtitleSelection(Translation.IsActive);
        }
    }

    /// <summary>Applies the volume, mute state and speed the user had last time.</summary>
    private void RestorePlaybackPreferences()
    {
        var settings = _settings.Current;
        _volume = Math.Clamp(settings.PlayerVolume, 0, PercentScale);
        _isMuted = settings.PlayerMuted;
        Player.Volume = _volume / PercentScale;
        Player.IsMuted = _isMuted;

        // Pick the offered speed closest to the saved one (the list may change between versions).
        var closestSpeed = SpeedValues.MinBy(speed => Math.Abs(speed - settings.PlaybackSpeed));
        _selectedSpeedIndex = Array.IndexOf(SpeedValues, closestSpeed);
    }
}
