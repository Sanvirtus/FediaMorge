// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Desktop.Helpers;
using FediaMorge.Desktop.Models;

namespace FediaMorge.Desktop.ViewModels;

/// <summary>Composing songs for the player, and the songs already heard.</summary>
public sealed partial class GeneratorViewModel
{
    private const int CoverPixels = 256;
    private readonly List<GeneratedSongInfo> _history = [];
    private int _historyIndex = -1;
    private int _request;
    private GeneratedSongInfo? _song;

    /// <summary>The last song that was played, or null before the first one.</summary>
    public GeneratedSongInfo? Song
    {
        get => _song;
        private set
        {
            if (!SetProperty(ref _song, value)) return;
            OnPropertyChanged(nameof(HasSong));
            OnPropertyChanged(nameof(CanSave));
        }
    }

    public bool HasSong => Song is not null;

    /// <summary>Forward through songs already heard, then a new one.</summary>
    public void PlayNext(bool hasFinished)
    {
        if (_historyIndex + 1 < _history.Count) PlaySong(_history[++_historyIndex]);
        else PlayNewSong(NextGenre());
    }

    /// <inheritdoc />
    public bool PlayPrevious()
    {
        if (_historyIndex <= 0) return false;
        PlaySong(_history[--_historyIndex]);
        return true;
    }

    private void PlayNewSong(MusicGenre genre)
    {
        _services.ReportFailure(ComposeAndPlayAsync(genre, ++_request));
    }

    private async Task ComposeAndPlayAsync(MusicGenre genre, int request)
    {
        var generator = _services.MusicGenerator;
        var song = await Task.Run(() => generator.Describe(genre.Id, generator.NewSeed()));
        if (request != _request) return; // something else was started meanwhile
        _history.RemoveRange(_historyIndex + 1, _history.Count - _historyIndex - 1);
        _history.Add(song);
        _historyIndex = _history.Count - 1;
        PlaySong(song);
    }

    private void PlaySong(GeneratedSongInfo song)
    {
        Song = song;
        SaveStatus = null;
        _settings.GeneratorGenreId = song.Genre.Id;
        _services.Settings.ScheduleSave();
        _player.Play(this, CreateItem(song));
        foreach (var card in Cards) card.IsCurrent = card.Genre.Id == song.Genre.Id;
        _services.ReportFailure(ShowCoverAsync(song, ++_request));
    }

    /// <summary>"Techno · 126 BPM · F minor" below the title.</summary>
    private PlaybackItem CreateItem(GeneratedSongInfo song)
    {
        var details = string.Join(" · ", GenreName(song.Genre),
            _services.Localization.Format("Generator_Bpm", song.BeatsPerMinute), song.Key);
        return new PlaybackItem(song.Title, details, song.Duration,
            () => new GeneratedSongSource(_services.MusicGenerator, song));
    }

    private async Task ShowCoverAsync(GeneratedSongInfo song, int request)
    {
        var picture = await Task.Run(() => _services.MusicGenerator.PaintCover(song, CoverPixels));
        if (request == _request) _player.ShowCover(picture);
    }

    /// <summary>Another page has started to play: no answer that is still on its way may replace it.</summary>
    private void OnPlayerStarting(object? sender, EventArgs args)
    {
        _request++;
    }
}
