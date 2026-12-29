// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Collections.ObjectModel;
using FediaMorge.Common.Helpers;
using FediaMorge.Desktop.Interfaces;
using FediaMorge.Desktop.Models;
using FediaMorge.Desktop.Services;
using FediaMorge.Music.Enums;
using FediaMorge.Music.Helpers.Playlists;
using FediaMorge.Music.Models;
using FediaMorge.Presentation.Helpers;

namespace FediaMorge.Desktop.ViewModels;

/// <summary>The tracks of the chosen playlist: playing, adding, removing, searching. The library is the other part.</summary>
public sealed partial class PlaylistViewModel : ObservableObject, IPlaybackOwner
{
    private readonly PlaybackOrder _order = new();
    private readonly PlayerViewModel _player;
    private readonly DesktopServices _services;
    private readonly MusicPlayerSettings _settings;
    private PlaylistEntryViewModel? _current;
    private int _failedInRow;
    private int _request;
    private string _searchText = string.Empty;

    /// <summary>Creates the page and loads the saved playlists.</summary>
    public PlaylistViewModel(DesktopServices services, PlayerViewModel player)
    {
        _services = services;
        _player = player;
        _settings = services.Settings.Current.Music;
        _order.RepeatMode = _settings.RepeatMode;
        _order.SetShuffle(_settings.IsShuffleEnabled);
        ClearCommand = new RelayCommand(() => Remove(Tracks.ToList()), () => Tracks.Count > 0);
        RepeatCommand = new RelayCommand(ChangeRepeat);
        player.Starting += OnPlayerStarting;
        services.ReportFailure(LoadLibraryAsync());
    }

    /// <summary>All tracks of the playlist.</summary>
    public ObservableCollection<PlaylistEntryViewModel> Tracks { get; } = [];

    /// <summary>The tracks that match the search.</summary>
    public IReadOnlyList<PlaylistEntryViewModel> DisplayedTracks => string.IsNullOrWhiteSpace(SearchText)
        ? Tracks
        : Tracks.Where(track => track.Matches(SearchText)).ToList();

    public RelayCommand ClearCommand { get; }

    public RelayCommand RepeatCommand { get; }

    public bool IsEmpty => Tracks.Count == 0;

    public string SearchText
    {
        get => _searchText;
        set
        {
            if (SetProperty(ref _searchText, value)) OnPropertyChanged(nameof(DisplayedTracks));
        }
    }

    public bool IsShuffleEnabled
    {
        get => _settings.IsShuffleEnabled;
        set
        {
            _settings.IsShuffleEnabled = value;
            _order.SetShuffle(value);
            _services.Settings.ScheduleSave();
            OnPropertyChanged();
        }
    }

    /// <summary>"Repeat all", "Repeat this track" or "Repeat off".</summary>
    public string RepeatText => _services.Localization.Get($"Music_Repeat{_settings.RepeatMode}");

    /// <summary>"12 tracks · 45:10".</summary>
    public string Summary => _services.Localization.Format("Music_PlaylistSummary", Tracks.Count,
        DisplayFormatter.Time(TimeSpan.FromSeconds(Tracks.Sum(track => track.Entry.DurationSeconds ?? 0))));

    /// <inheritdoc />
    public void PlayNext(bool hasFinished)
    {
        if (hasFinished) _failedInRow = 0;
        if (_order.Next(hasFinished) is { } index) PlayAt(index);
    }

    /// <inheritdoc />
    public bool PlayPrevious()
    {
        if (_order.Previous() is not { } index) return false;
        PlayAt(index);
        return true;
    }

    /// <summary>Plays a track of the list.</summary>
    public void Play(PlaylistEntryViewModel track)
    {
        _failedInRow = 0;
        PlayAt(Tracks.IndexOf(track));
    }

    /// <summary>Adds files, whole folders and the contents of playlist files.</summary>
    public async Task AddAsync(IReadOnlyList<string> paths, bool playsFirst)
    {
        await _hasLoaded.Task;
        var added = new List<PlaylistEntryViewModel>();
        foreach (var path in paths)
            added.AddRange((await ExpandAsync(path)).Select(entry => new PlaylistEntryViewModel(entry)));
        if (added.Count == 0) return;
        foreach (var track in added) Tracks.Add(track);
        OnTracksChanged();
        if (playsFirst) Play(added[0]);
        await ReadMissingTagsAsync(added);
    }

    /// <summary>Adds a web stream.</summary>
    public void AddStream(string address, string title)
    {
        Tracks.Add(new PlaylistEntryViewModel(new PlaylistEntry
            { Location = address.Trim(), Title = string.IsNullOrWhiteSpace(title) ? null : title.Trim() }));
        OnTracksChanged();
    }

    /// <summary>Takes tracks off the list; the files stay.</summary>
    public void Remove(IReadOnlyList<PlaylistEntryViewModel> tracks)
    {
        foreach (var track in tracks) Tracks.Remove(track);
        OnTracksChanged();
    }

    private void ChangeRepeat()
    {
        var modes = Enum.GetValues<RepeatMode>();
        _settings.RepeatMode = modes[(Array.IndexOf(modes, _settings.RepeatMode) + 1) % modes.Length];
        _order.RepeatMode = _settings.RepeatMode;
        _services.Settings.ScheduleSave();
        OnPropertyChanged(nameof(RepeatText));
    }

    private void PlayAt(int index)
    {
        if (index < 0 || index >= Tracks.Count) return;
        _order.MoveTo(index);
        _services.ReportFailure(PlayAsync(Tracks[index], ++_request));
    }

    private async Task PlayAsync(PlaylistEntryViewModel track, int request)
    {
        var isUntitled = track.Entry.Title is null; // a new file plays before its tags are read
        PlaybackItem item;
        try
        {
            item = await _services.Tracks.OpenAsync(track.Entry);
        }
        catch (Exception exception) when (exception is IOException or ConversionException or HttpRequestException)
        {
            if (request == _request) SkipBroken(track, exception);
            return;
        }

        if (request != _request) return; // another track was started meanwhile
        _failedInRow = 0;
        _player.Play(this, item);
        SetCurrent(track);
        request = _request;
        if (track.Entry.Kind != PlaylistEntryKind.File) return;
        var tags = await _services.AudioTags.ReadAsync(track.Entry.Location);
        if (request != _request) return;
        if (isUntitled)
        {
            _player.ShowTexts(item with
            {
                Title = tags.Title ?? item.Title, Details = PlaybackItem.Describe(tags.Artist, tags.Album)
            });
        }

        _player.ShowCover(tags.CoverArt);
    }

    /// <summary>Tells about a file that cannot be played and goes on, but not around a list of broken files for ever.</summary>
    private void SkipBroken(PlaylistEntryViewModel track, Exception exception)
    {
        _services.ShowError(_services.Localization.Format("Music_PlaybackFailed", track.Title, exception.Message));
        if (++_failedInRow < Tracks.Count && _order.Next(false) is { } index) PlayAt(index);
    }

    private void OnPlayerStarting(object? sender, EventArgs args)
    {
        _request++;
        SetCurrent(null);
    }

    private void SetCurrent(PlaylistEntryViewModel? track)
    {
        if (_current is not null) _current.IsCurrent = false;
        _current = track;
        if (track is not null) track.IsCurrent = true;
    }

    private void OnTracksChanged()
    {
        ActivePlaylist.Entries.Clear();
        ActivePlaylist.Entries.AddRange(Tracks.Select(track => track.Entry));
        _order.Reset(Tracks.Count, _current is null ? -1 : Tracks.IndexOf(_current));
        NotifyTracks();
        ScheduleSave();
    }

    private void NotifyTracks()
    {
        OnPropertyChanged(nameof(DisplayedTracks));
        OnPropertyChanged(nameof(Summary));
        OnPropertyChanged(nameof(IsEmpty));
        ClearCommand.NotifyCanExecuteChanged();
    }

    private async Task<IReadOnlyList<PlaylistEntry>> ExpandAsync(string path)
    {
        if (Directory.Exists(path))
        {
            return await Task.Run(() => Directory.EnumerateFiles(path, "*", SearchOption.AllDirectories)
                .Where(file => MediaFormats.DetectKind(file) == MediaKind.Audio)
                .Order(StringComparer.CurrentCultureIgnoreCase)
                .Select(file => new PlaylistEntry { Location = file }).ToList());
        }

        return MediaFormats.DetectKind(path) switch
        {
            MediaKind.Playlist => (await _services.PlaylistFiles.ImportAsync(path)).Entries,
            MediaKind.Audio => [new PlaylistEntry { Location = path }],
            _ => []
        };
    }

    private async Task ReadMissingTagsAsync(IReadOnlyList<PlaylistEntryViewModel> tracks)
    {
        foreach (var track in tracks.Where(track =>
                     track.Entry is { Kind: PlaylistEntryKind.File, Title: null }))
        {
            var tags = await _services.AudioTags.ReadAsync(track.Entry.Location);
            track.Entry = track.Entry with
            {
                Title = tags.Title, Artist = tags.Artist, Album = tags.Album, Genre = tags.Genre,
                DurationSeconds = tags.DurationSeconds ?? track.Entry.DurationSeconds
            };
        }

        OnTracksChanged();
    }
}
