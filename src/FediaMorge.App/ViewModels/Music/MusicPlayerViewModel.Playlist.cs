// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Collections.ObjectModel;
using System.Collections.Specialized;
using FediaMorge.App.Enums;
using FediaMorge.Common.Helpers;

namespace FediaMorge.App.ViewModels.Music;

/// <summary>The tracks of the active playlist: adding, removing, reordering, searching and playing them.</summary>
public sealed partial class MusicPlayerViewModel
{
    private const int PlaylistTabIndex = 0;
    private const int RadioTabIndex = 1;

    private readonly ObservableCollection<PlaylistEntryViewModel> _filteredTracks = [];
    private PlaylistEntryViewModel? _currentTrack;
    private bool _isSyncingTracks;
    private string _searchText = string.Empty;
    private int _selectedTabIndex;

    /// <summary>Every track of the active playlist, in playing order (drag and drop reorders it).</summary>
    public ObservableCollection<PlaylistEntryViewModel> Tracks { get; } = [];

    /// <summary>The tracks shown: all of them, or those matching <see cref="SearchText" />.</summary>
    public ObservableCollection<PlaylistEntryViewModel> DisplayedTracks => IsFiltering ? _filteredTracks : Tracks;

    /// <summary>Reordering only makes sense on the complete, unfiltered list.</summary>
    public bool IsReorderEnabled => !IsFiltering;

    public RelayCommand ClearPlaylistCommand { get; private set; } = null!;

    /// <summary>Instant search over title, artist, album, genre and file name.</summary>
    public string SearchText
    {
        get => _searchText;
        set
        {
            if (!SetProperty(ref _searchText, value)) return;
            RefreshFilter();
            OnPropertyChanged(nameof(DisplayedTracks));
            OnPropertyChanged(nameof(IsReorderEnabled));
        }
    }

    /// <summary>0 = playlist, 1 = radio, 2 = generator.</summary>
    public int SelectedTabIndex
    {
        get => _selectedTabIndex;
        set
        {
            if (!SetProperty(ref _selectedTabIndex, value)) return;
            _settings.SelectedTabIndex = value;
            _services.Settings.ScheduleSave();
        }
    }

    /// <summary>"42 tracks · 2:51:07".</summary>
    public string PlaylistSummary
    {
        get
        {
            var totalSeconds = Tracks.Sum(track => track.Entry.DurationSeconds ?? 0);
            return _services.Localization.Format("Music_PlaylistSummary", Tracks.Count,
                DisplayFormatter.Time(TimeSpan.FromSeconds(totalSeconds)));
        }
    }

    /// <summary>Shows the "drop music here" hint.</summary>
    public bool IsPlaylistEmpty => Tracks.Count == 0;

    private bool IsFiltering => !string.IsNullOrWhiteSpace(SearchText);

    /// <summary>Plays a track of the list (double-click or Enter).</summary>
    public Task PlayTrackAsync(PlaylistEntryViewModel track)
    {
        return PlayTrackAtAsync(Tracks.IndexOf(track));
    }

    /// <summary>
    ///     Adds audio files, whole folders (recursively) and playlist files to the active playlist, then reads their
    ///     tags in the background. With <paramref name="playFirst" />, the first added track starts playing.
    /// </summary>
    public async Task AddFilesAsync(IEnumerable<string> paths, bool playFirst)
    {
        var entries = new List<PlaylistEntry>();
        foreach (var path in paths) entries.AddRange(await ExpandAsync(path));
        if (entries.Count == 0) return;

        var firstIndex = Tracks.Count;
        var added = entries.Select(entry => new PlaylistEntryViewModel(entry)).ToList();
        AddTracks(added);
        if (playFirst) await PlayTrackAtAsync(firstIndex);
        await ReadMissingTagsAsync(added);
    }

    /// <summary>Adds an internet stream (radio station or remote file) to the playlist.</summary>
    public async Task AddStreamAsync(string address, string? title, bool play)
    {
        var track = new PlaylistEntryViewModel(new PlaylistEntry
            { Location = address.Trim(), Title = string.IsNullOrWhiteSpace(title) ? null : title.Trim() });
        AddTracks(new[] { track });
        if (play) await PlayTrackAsync(track);
    }

    /// <summary>Removes the given tracks; removing the playing track keeps it playing until it ends.</summary>
    public void RemoveTracks(IReadOnlyList<PlaylistEntryViewModel> tracks)
    {
        _isSyncingTracks = true;
        foreach (var track in tracks) Tracks.Remove(track);
        _isSyncingTracks = false;
        SyncEntriesFromTracks();
    }

    private void InitializePlaylistCommands()
    {
        Tracks.CollectionChanged += OnTracksChanged;
        ClearPlaylistCommand = new RelayCommand(() => RemoveTracks(Tracks.ToList()), () => Tracks.Count > 0);
    }

    private async Task PlayTrackAtAsync(int index)
    {
        if (index < 0 || index >= Tracks.Count) return;
        SetCurrentTrack(Tracks[index]);
        SetCurrentStation(null);
        _order.MoveTo(index);
        await PlayEntryAsync(Tracks[index].Entry, MusicSource.Playlist);
    }

    private void SetCurrentTrack(PlaylistEntryViewModel? track)
    {
        if (_currentTrack is not null) _currentTrack.IsCurrent = false;
        _currentTrack = track;
        if (track is not null) track.IsCurrent = true;
    }

    private void AddTracks(IReadOnlyList<PlaylistEntryViewModel> tracks)
    {
        _isSyncingTracks = true;
        foreach (var track in tracks) Tracks.Add(track);
        _isSyncingTracks = false;
        SyncEntriesFromTracks();
    }

    /// <summary>Drag-and-drop reordering arrives as a remove followed by an add.</summary>
    private void OnTracksChanged(object? sender, NotifyCollectionChangedEventArgs args)
    {
        if (!_isSyncingTracks) SyncEntriesFromTracks();
    }

    /// <summary>Copies the visible order back into the playlist and saves it.</summary>
    private void SyncEntriesFromTracks()
    {
        ActivePlaylist.Entries.Clear();
        ActivePlaylist.Entries.AddRange(Tracks.Select(track => track.Entry));
        _order.Reset(Tracks.Count, _currentTrack is null ? -1 : Tracks.IndexOf(_currentTrack));
        RefreshFilter();
        OnPropertyChanged(nameof(PlaylistSummary));
        OnPropertyChanged(nameof(IsPlaylistEmpty));
        ClearPlaylistCommand.NotifyCanExecuteChanged();
        SchedulePlaylistSave();
    }

    private void RefreshFilter()
    {
        _filteredTracks.Clear();
        if (!IsFiltering) return;
        foreach (var track in Tracks.Where(track => track.Matches(SearchText))) _filteredTracks.Add(track);
    }

    /// <summary>A folder becomes all audio files below it (sorted), a playlist file its entries, an audio file itself.</summary>
    private async Task<IReadOnlyList<PlaylistEntry>> ExpandAsync(string path)
    {
        if (Directory.Exists(path))
        {
            var files = await Task.Run(() => Directory.EnumerateFiles(path, "*", SearchOption.AllDirectories)
                .Where(file => MediaFormats.AudioInputExtensions.Contains(Path.GetExtension(file)))
                .Order(StringComparer.CurrentCultureIgnoreCase)
                .ToList());
            return files.Select(file => new PlaylistEntry { Location = file }).ToList();
        }

        if (_services.PlaylistFiles.FindFormat(path) is not null)
            return (await _services.PlaylistFiles.ImportAsync(path)).Entries;
        return MediaFormats.AudioInputExtensions.Contains(Path.GetExtension(path))
            ? new[] { new PlaylistEntry { Location = path } }
            : Array.Empty<PlaylistEntry>();
    }

    /// <summary>Fills in title, artist, album and duration for files added without them.</summary>
    private async Task ReadMissingTagsAsync(IReadOnlyList<PlaylistEntryViewModel> tracks)
    {
        foreach (var track in tracks.Where(track =>
                     track.Entry.Kind == PlaylistEntryKind.File && track.Entry.Title is null))
        {
            var tags = await _services.AudioTags.ReadAsync(track.Entry.Location);
            track.Entry = track.Entry with
            {
                Title = tags.Title,
                Artist = tags.Artist,
                Album = tags.Album,
                Genre = tags.Genre,
                DurationSeconds = tags.DurationSeconds ?? track.Entry.DurationSeconds
            };
        }

        SyncEntriesFromTracks();
    }
}
