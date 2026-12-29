// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Collections.ObjectModel;
using FediaMorge.Desktop.Models;
using FediaMorge.Music.Models;

namespace FediaMorge.Desktop.ViewModels;

/// <summary>The saved playlists: choosing, creating, renaming, deleting, importing and exporting.</summary>
public sealed partial class PlaylistViewModel
{
    private static readonly TimeSpan SaveDelay = TimeSpan.FromMilliseconds(700);
    private readonly TaskCompletionSource _hasLoaded = new();
    private readonly List<Playlist> _playlists = [];
    private CancellationTokenSource? _pendingSave;

    /// <summary>The playlist that shows.</summary>
    public Playlist ActivePlaylist { get; private set; } = new();

    /// <summary>The saved playlists, by name.</summary>
    public ObservableCollection<ChoiceOption<Playlist>> Playlists { get; } = [];

    /// <summary>The chosen playlist; choosing another one shows its tracks.</summary>
    public ChoiceOption<Playlist>? SelectedPlaylist
    {
        get => Playlists.FirstOrDefault(choice => choice.Value == ActivePlaylist);
        set
        {
            if (value is not null && value.Value != ActivePlaylist) Show(value.Value);
        }
    }

    /// <summary>The formats of playlist files, the native one first.</summary>
    public IReadOnlyList<SaveFormat> FileFormats => _services.PlaylistFiles.Formats
        .Select(format => new SaveFormat(format.DisplayName, format.Extensions)).ToList();

    /// <summary>Creates an empty playlist and shows it.</summary>
    public Task CreateAsync(string name)
    {
        return AddToLibraryAsync(new Playlist { Name = name.Trim() });
    }

    /// <summary>Gives the playlist that shows another name.</summary>
    public async Task RenameAsync(string name)
    {
        ActivePlaylist.Name = name.Trim();
        await _services.PlaylistLibrary.SaveAsync(ActivePlaylist);
        RefreshPlaylists();
    }

    /// <summary>Deletes the playlist that shows; one always remains.</summary>
    public async Task DeleteAsync()
    {
        CancelPendingSave();
        _services.PlaylistLibrary.Delete(ActivePlaylist.Id);
        _playlists.Remove(ActivePlaylist);
        if (_playlists.Count == 0) await AddToLibraryAsync(CreateFirst());
        else Show(_playlists[0]);
    }

    /// <summary>Reads a playlist file as a new playlist.</summary>
    public async Task ImportAsync(string path)
    {
        var imported = await _services.PlaylistFiles.ImportAsync(path);
        await AddToLibraryAsync(new Playlist { Name = imported.Name, Entries = imported.Entries });
        await ReadMissingTagsAsync(Tracks.ToList());
    }

    /// <summary>Writes the playlist that shows; the ending of the file chooses the format.</summary>
    public Task ExportAsync(string path)
    {
        return _services.PlaylistFiles.ExportAsync(ActivePlaylist, path);
    }

    /// <summary>Saves a change that still waits, when the program ends.</summary>
    public void Close()
    {
        if (!CancelPendingSave()) return;
        var playlist = ActivePlaylist;
        Task.Run(() => _services.PlaylistLibrary.SaveAsync(playlist)).GetAwaiter().GetResult();
    }

    /// <summary>Creates the texts again after the language changed.</summary>
    public void RefreshTexts()
    {
        OnPropertyChanged(nameof(RepeatText));
        OnPropertyChanged(nameof(Summary));
    }

    private async Task LoadLibraryAsync()
    {
        try
        {
            _playlists.AddRange(await _services.PlaylistLibrary.LoadAllAsync());
            if (_playlists.Count == 0) await AddToLibraryAsync(CreateFirst());
            else Show(_playlists.Find(playlist => playlist.Id == _settings.ActivePlaylistId) ?? _playlists[0]);
        }
        finally
        {
            _hasLoaded.SetResult();
        }
    }

    private Playlist CreateFirst()
    {
        return new Playlist { Name = _services.Localization.Get("Music_DefaultPlaylistName") };
    }

    private async Task AddToLibraryAsync(Playlist playlist)
    {
        await _services.PlaylistLibrary.SaveAsync(playlist);
        _playlists.Add(playlist);
        Show(playlist);
    }

    /// <summary>Shows a playlist; a track of another one that is playing goes on.</summary>
    private void Show(Playlist playlist)
    {
        Close();
        ActivePlaylist = playlist;
        _settings.ActivePlaylistId = playlist.Id;
        _services.Settings.ScheduleSave();
        SetCurrent(null);
        Tracks.Clear();
        foreach (var entry in playlist.Entries) Tracks.Add(new PlaylistEntryViewModel(entry));
        _order.Reset(Tracks.Count, -1);
        SearchText = string.Empty;
        NotifyTracks();
        RefreshPlaylists();
    }

    private void RefreshPlaylists()
    {
        Playlists.Clear();
        foreach (var playlist in _playlists.OrderBy(playlist => playlist.Name, StringComparer.CurrentCultureIgnoreCase))
            Playlists.Add(new ChoiceOption<Playlist>(playlist, playlist.Name));
        OnPropertyChanged(nameof(SelectedPlaylist));
    }

    /// <summary>Saves shortly after the last change, so that adding 500 files saves once.</summary>
    private void ScheduleSave()
    {
        CancelPendingSave();
        _pendingSave = new CancellationTokenSource();
        _services.ReportFailure(SaveLaterAsync(ActivePlaylist, _pendingSave.Token));
    }

    private bool CancelPendingSave()
    {
        if (_pendingSave is null) return false;
        _pendingSave.Cancel();
        _pendingSave = null;
        return true;
    }

    private async Task SaveLaterAsync(Playlist playlist, CancellationToken cancellationToken)
    {
        try
        {
            await Task.Delay(SaveDelay, cancellationToken);
            _pendingSave = null;
            await _services.PlaylistLibrary.SaveAsync(playlist, CancellationToken.None);
        }
        catch (OperationCanceledException)
        {
            // A newer change saves again.
        }
    }
}
