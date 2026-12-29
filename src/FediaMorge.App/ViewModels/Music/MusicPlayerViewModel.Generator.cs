// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using Windows.Media.Core;
using Windows.Media.Playback;
using FediaMorge.App.Enums;
using FediaMorge.App.Helpers.Music;
using FediaMorge.App.Models;
using FediaMorge.Music.Models.Generation;

namespace FediaMorge.App.ViewModels.Music;

/// <summary>
///     The music generator tab: pick a genre and an original song is composed and synthesized live. Next writes a new
///     song in the same genre, Previous walks back through the songs already heard (each is kept as its seed).
/// </summary>
public sealed partial class MusicPlayerViewModel
{
    private const int GeneratorTabIndex = 2;
    private const int CoverPixels = 512;
    private const int ListedInstruments = 4;

    private readonly List<GeneratedSongInfo> _generatedHistory = [];
    private GenreCardViewModel? _currentGenre;
    private int _generatedIndex = -1;
    private GeneratedSongInfo? _generatedSong;
    private string? _generatorStatus;
    private bool _isSavingSong;

    /// <summary>The gallery: genres on their category shelves.</summary>
    public IReadOnlyList<GenreGroupViewModel> GenreGroups { get; private set; } = [];

    public RelayCommand SurpriseMeCommand { get; private set; } = null!;

    public RelayCommand NewSongCommand { get; private set; } = null!;

    /// <summary>The song on the generator's stand (playing or last played), or null.</summary>
    public GeneratedSongInfo? GeneratedSong
    {
        get => _generatedSong;
        private set
        {
            if (!SetProperty(ref _generatedSong, value)) return;
            OnPropertyChanged(nameof(HasGeneratedSong));
            OnPropertyChanged(nameof(GeneratedSongTitle));
            OnPropertyChanged(nameof(GeneratedSongDetails));
        }
    }

    public bool HasGeneratedSong => GeneratedSong is not null;

    public string GeneratedSongTitle => GeneratedSong?.Title ?? string.Empty;

    /// <summary>"Techno · 126 BPM · F minor · Acid bass, Sub bass, Drums".</summary>
    public string GeneratedSongDetails => GeneratedSong is not { } song
        ? string.Empty
        : JoinDetails(GenreName(song.Genre),
            _services.Localization.Format("Generator_Bpm", song.BeatsPerMinute), song.Key,
            string.Join(", ", song.Instruments.Take(ListedInstruments))) ?? string.Empty;

    /// <summary>Progress of saving the song, or its result.</summary>
    public string? GeneratorStatus
    {
        get => _generatorStatus;
        private set => SetProperty(ref _generatorStatus, value);
    }

    public bool IsSavingSong
    {
        get => _isSavingSong;
        private set => SetProperty(ref _isSavingSong, value);
    }

    /// <summary>The formats for the save dialog, the one used last first (the dialog preselects it).</summary>
    public IReadOnlyList<FileTypeChoice> SaveFileTypes => _services.MusicGenerator.SaveFormats
        .OrderByDescending(format => format.Id == _settings.GeneratorSaveFormat)
        .Select(format => new FileTypeChoice(format.DisplayName, new[] { format.Extension }))
        .ToList();

    /// <summary>A file name for saving the current song.</summary>
    public string SuggestedSongName =>
        GeneratedSong is { } song ? $"{song.Title} ({GenreName(song.Genre)})" : "Fedia Morge";

    /// <summary>Plays a new song in a random genre.</summary>
    public Task SurpriseMeAsync()
    {
        IsMixPlaying = false;
        var cards = GenreGroups.SelectMany(group => group.Genres).ToList();
        return PlayNewGeneratedAsync(cards[Random.Shared.Next(cards.Count)]);
    }

    /// <summary>Renders the current song and saves it in the format that matches the file extension.</summary>
    public async Task SaveGeneratedSongAsync(string path)
    {
        if (GeneratedSong is not { } song || IsSavingSong) return;
        var extension = Path.GetExtension(path);
        var format = _services.MusicGenerator.SaveFormats.FirstOrDefault(candidate =>
                         string.Equals(candidate.Extension, extension, StringComparison.OrdinalIgnoreCase)) ??
                     _services.MusicGenerator.SaveFormats[^1];
        _settings.GeneratorSaveFormat = format.Id;
        IsSavingSong = true;
        try
        {
            var progress = new Progress<double>(done =>
                GeneratorStatus = _services.Localization.Format("Generator_Saving", done));
            await _services.MusicGenerator.SaveAsync(song, path, format, progress);
            GeneratorStatus = _services.Localization.Format("Generator_Saved", Path.GetFileName(path));
        }
        finally
        {
            IsSavingSong = false;
        }
    }

    private void InitializeGenerator()
    {
        SurpriseMeCommand = new RelayCommand(() => RunSafely(SurpriseMeAsync));
        NewSongCommand = new RelayCommand(() => RunSafely(() => PlayNewGeneratedAsync(NextGenre())));
        GenreGroups = _services.MusicGenerator.Genres
            .GroupBy(genre => genre.Category)
            .Select(group => new GenreGroupViewModel(_services.Localization.Get($"GenreCategory_{group.Key}"),
                group.Select(genre => new GenreCardViewModel(genre, GenreName(genre), PlayGenre, OnMixChanged))
                    .ToList()))
            .ToList();
        InitializeMix();
    }

    /// <summary>A click on a genre card leaves the mix and plays that genre.</summary>
    private void PlayGenre(GenreCardViewModel card)
    {
        IsMixPlaying = false;
        RunSafely(() => PlayNewGeneratedAsync(card));
    }

    /// <summary>The genre for the next new song: a random one from the mix while it plays, else the current one.</summary>
    private GenreCardViewModel? NextGenre()
    {
        return IsMixPlaying ? PickMixGenre() : _currentGenre ?? FindGenreCard(_settings.GeneratorGenreId);
    }

    private string GenreName(MusicGenre genre)
    {
        return _services.Localization.Get($"Genre_{genre.Id}");
    }

    private GenreCardViewModel? FindGenreCard(string? genreId)
    {
        return GenreGroups.SelectMany(group => group.Genres).FirstOrDefault(card => card.Genre.Id == genreId);
    }

    /// <summary>Composes a fresh song in <paramref name="card" />'s genre (or a random one) and plays it.</summary>
    private async Task PlayNewGeneratedAsync(GenreCardViewModel? card)
    {
        if (card is null)
        {
            await SurpriseMeAsync();
            return;
        }

        var generator = _services.MusicGenerator;
        var seed = generator.NewSeed();
        var song = await Task.Run(() => generator.Describe(card.Genre.Id, seed));
        _generatedHistory.RemoveRange(_generatedIndex + 1, _generatedHistory.Count - _generatedIndex - 1);
        _generatedHistory.Add(song);
        _generatedIndex = _generatedHistory.Count - 1;
        await PlayGeneratedAsync(song);
    }

    /// <summary>Next: forward through songs already heard, then new songs in the same genre.</summary>
    private Task PlayNextGeneratedAsync()
    {
        if (_generatedIndex + 1 < _generatedHistory.Count)
            return PlayGeneratedAsync(_generatedHistory[++_generatedIndex]);
        return PlayNewGeneratedAsync(NextGenre());
    }

    private async Task PlayPreviousGeneratedAsync()
    {
        if (PositionSeconds > RestartThresholdSeconds || _generatedIndex <= 0)
        {
            Player.PlaybackSession.Position = TimeSpan.Zero;
            return;
        }

        await PlayGeneratedAsync(_generatedHistory[--_generatedIndex]);
    }

    private async Task PlayGeneratedAsync(GeneratedSongInfo song)
    {
        var generation = ++_playbackGeneration;
        StopMetadataWatch();
        _source = MusicSource.Generator;
        _isLiveStream = false;
        ErrorMessage = null;
        GeneratorStatus = null;
        SetCurrentTrack(null);
        SetCurrentStation(null);
        SetCurrentGenre(FindGenreCard(song.Genre.Id));
        GeneratedSong = song;
        NowPlayingTitle = song.Title;
        NowPlayingArtist = GenreName(song.Genre);
        NowPlayingDetails = JoinDetails(_services.Localization.Format("Generator_Bpm", song.BeatsPerMinute), song.Key);
        OnAirText = null;

        var item = new MediaPlaybackItem(MediaSource.CreateFromMediaStreamSource(
            GeneratedSongStream.CreateSource(_services.MusicGenerator, song)));
        Player.Source = item;
        Player.Play();
        _tickTimer.Start();
        var cover = await Task.Run(() => _services.MusicGenerator.PaintCover(song, CoverPixels));
        if (generation != _playbackGeneration) return;
        CoverImage = await CreateImageAsync(cover);
        await ApplySystemDisplayAsync(item, cover);
    }

    private void SetCurrentGenre(GenreCardViewModel? card)
    {
        if (_currentGenre is not null) _currentGenre.IsCurrent = false;
        _currentGenre = card;
        if (card is null) return;
        card.IsCurrent = true;
        _settings.GeneratorGenreId = card.Genre.Id;
        _services.Settings.ScheduleSave();
    }
}
