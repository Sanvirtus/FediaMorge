// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Collections.ObjectModel;
using FediaMorge.App.Helpers.Diagnostics;
using FediaMorge.App.Models;

namespace FediaMorge.App.ViewModels.Music;

/// <summary>The saved playlists: switching, creating, renaming, deleting, importing and exporting them.</summary>
public sealed partial class MusicPlayerViewModel
{
    private static readonly TimeSpan PlaylistSaveDelay = TimeSpan.FromMilliseconds(700);

    private readonly List<Playlist> _playlists = [];
    private CancellationTokenSource? _pendingPlaylistSave;
    private int _selectedPlaylistIndex = -1;

    /// <summary>The saved playlists, by name (for the playlist picker).</summary>
    public ObservableCollection<ChoiceOption<Guid>> PlaylistChoices { get; } = [];

    /// <summary>The selected playlist; choosing another one shows its tracks.</summary>
    public int SelectedPlaylistIndex
    {
        get => _selectedPlaylistIndex;
        set
        {
            if (value < 0 || value >= _playlists.Count || !SetProperty(ref _selectedPlaylistIndex, value)) return;
            ShowPlaylist(_playlists[value]);
        }
    }

    /// <summary>Name of the active playlist (suggested file name when exporting).</summary>
    public string ActivePlaylistName => ActivePlaylist.Name;

    /// <summary>The active playlist as it is now (for exporting).</summary>
    public Playlist ActivePlaylist { get; private set; } = new();

    /// <summary>Save-dialog choices for exporting, the native format first.</summary>
    public IReadOnlyList<FileTypeChoice> ExportFileTypes =>
        _services.PlaylistFiles.Formats.Select(format => new FileTypeChoice(format.DisplayName, format.Extensions))
            .ToList();

    /// <summary>Creates an empty playlist and switches to it.</summary>
    public async Task CreatePlaylistAsync(string name)
    {
        var playlist = new Playlist { Name = name.Trim() };
        await _services.PlaylistLibrary.SaveAsync(playlist);
        AddToLibrary(playlist);
    }

    /// <summary>Renames the active playlist.</summary>
    public async Task RenameActivePlaylistAsync(string name)
    {
        ActivePlaylist.Name = name.Trim();
        await _services.PlaylistLibrary.SaveAsync(ActivePlaylist);
        RefreshPlaylistChoices();
        OnPropertyChanged(nameof(ActivePlaylistName));
    }

    /// <summary>Deletes the active playlist; the library always keeps at least one (empty) playlist.</summary>
    public async Task DeleteActivePlaylistAsync()
    {
        _services.PlaylistLibrary.Delete(ActivePlaylist.Id);
        _playlists.Remove(ActivePlaylist);
        if (_playlists.Count == 0)
        {
            var replacement = new Playlist { Name = _services.Localization.Get("Music_DefaultPlaylistName") };
            await _services.PlaylistLibrary.SaveAsync(replacement);
            _playlists.Add(replacement);
        }

        _selectedPlaylistIndex = -1;
        RefreshPlaylistChoices();
        SelectedPlaylistIndex = 0;
    }

    /// <summary>Imports a .m3u/.m3u8/.pls/.fmplaylist file as a new saved playlist and shows it.</summary>
    public async Task ImportPlaylistAsync(string path, bool play)
    {
        var imported = await _services.PlaylistFiles.ImportAsync(path);
        var playlist = new Playlist
        {
            Name = imported.Name, Entries = imported.Entries
        }; // a new identity: never overwrite another saved playlist
        await _services.PlaylistLibrary.SaveAsync(playlist);
        AddToLibrary(playlist);
        if (play && Tracks.Count > 0) await PlayTrackAtAsync(0);
        await ReadMissingTagsAsync(Tracks.ToList());
    }

    /// <summary>Writes the active playlist to <paramref name="path" /> in the format its extension names.</summary>
    public Task ExportActivePlaylistAsync(string path)
    {
        return _services.PlaylistFiles.ExportAsync(ActivePlaylist, path);
    }

    /// <summary>Loads the library and opens the playlist used last (creating a first playlist on the first run).</summary>
    private async Task LoadLibraryAsync()
    {
        _playlists.AddRange(await _services.PlaylistLibrary.LoadAllAsync());
        if (_playlists.Count == 0)
        {
            var first = new Playlist { Name = _services.Localization.Get("Music_DefaultPlaylistName") };
            await _services.PlaylistLibrary.SaveAsync(first);
            _playlists.Add(first);
        }

        RefreshPlaylistChoices();
        var lastIndex = _playlists.FindIndex(playlist => playlist.Id == _settings.ActivePlaylistId);
        SelectedPlaylistIndex = Math.Max(lastIndex, 0);
    }

    private void AddToLibrary(Playlist playlist)
    {
        _playlists.Add(playlist);
        _playlists.Sort((first, second) =>
            string.Compare(first.Name, second.Name, StringComparison.CurrentCultureIgnoreCase));
        _selectedPlaylistIndex = -1;
        RefreshPlaylistChoices();
        SelectedPlaylistIndex = _playlists.IndexOf(playlist);
    }

    private void RefreshPlaylistChoices()
    {
        var selected = _selectedPlaylistIndex;
        PlaylistChoices.Clear();
        foreach (var playlist in _playlists) PlaylistChoices.Add(new ChoiceOption<Guid>(playlist.Id, playlist.Name));
        _selectedPlaylistIndex = -1;
        if (selected >= 0 && selected < _playlists.Count) SelectedPlaylistIndex = selected;
    }

    /// <summary>Shows <paramref name="playlist" />; a track that is playing from another list keeps playing.</summary>
    private void ShowPlaylist(Playlist playlist)
    {
        FlushPendingPlaylistSave();
        ActivePlaylist = playlist;
        _settings.ActivePlaylistId = playlist.Id;
        _services.Settings.ScheduleSave();

        SetCurrentTrack(null);
        _isSyncingTracks = true;
        Tracks.Clear();
        foreach (var entry in playlist.Entries) Tracks.Add(new PlaylistEntryViewModel(entry));
        _isSyncingTracks = false;

        _order.Reset(Tracks.Count, -1);
        SearchText = string.Empty;
        RefreshFilter();
        OnPropertyChanged(nameof(ActivePlaylistName));
        OnPropertyChanged(nameof(PlaylistSummary));
        OnPropertyChanged(nameof(IsPlaylistEmpty));
        ClearPlaylistCommand.NotifyCanExecuteChanged();
    }

    /// <summary>Saves the active playlist shortly after the last change (adding 500 files saves once).</summary>
    private void SchedulePlaylistSave()
    {
        _pendingPlaylistSave?.Cancel();
        var pending = new CancellationTokenSource();
        _pendingPlaylistSave = pending;
        SavePlaylistLaterAsync(ActivePlaylist, pending.Token).ReportFailure();
    }

    private async Task SavePlaylistLaterAsync(Playlist playlist, CancellationToken cancellationToken)
    {
        try
        {
            await Task.Delay(PlaylistSaveDelay, cancellationToken);
            await _services.PlaylistLibrary.SaveAsync(playlist, cancellationToken);
        }
        catch (Exception exception) when (exception is OperationCanceledException or IOException
                                              or UnauthorizedAccessException)
        {
            // Cancelled by a newer change (which saves again), or the disk is busy: the next change retries.
        }
    }

    /// <summary>Saves a pending change right away (before switching playlists or closing).</summary>
    public void FlushPendingPlaylistSave()
    {
        if (_pendingPlaylistSave is null) return;
        _pendingPlaylistSave.Cancel();
        _pendingPlaylistSave = null;
        var playlist = ActivePlaylist;
        Task.Run(() => _services.PlaylistLibrary.SaveAsync(playlist)).GetAwaiter().GetResult();
    }
}
