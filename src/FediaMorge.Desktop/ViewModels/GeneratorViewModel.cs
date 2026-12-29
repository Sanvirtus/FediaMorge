// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Desktop.Interfaces;
using FediaMorge.Desktop.Services;

namespace FediaMorge.Desktop.ViewModels;

/// <summary>The music generator: the genre gallery, the mix, and (in the other parts) the songs.</summary>
public sealed partial class GeneratorViewModel : ObservableObject, IPlaybackOwner
{
    private readonly PlayerViewModel _player;
    private readonly DesktopServices _services;
    private readonly MusicPlayerSettings _settings;
    private bool _isMixPlaying;

    /// <summary>Creates the gallery with the saved mix ticked.</summary>
    public GeneratorViewModel(DesktopServices services, PlayerViewModel player)
    {
        _player = player;
        player.Starting += OnPlayerStarting;
        _services = services;
        _settings = services.Settings.Current.Music;
        SurpriseMeCommand = new RelayCommand(() => PlayGenre(PickRandom(services.MusicGenerator.Genres)));
        NewSongCommand = new RelayCommand(() => PlayNewSong(NextGenre()));
        PlayMixCommand = new RelayCommand(PlayMix, () => HasMix);
        SelectAllCommand = new RelayCommand(() => TickAll(true), () => Cards.Any(card => !card.IsInMix));
        ClearMixCommand = new RelayCommand(() => TickAll(false), () => HasMix);
        CreateGallery();
    }

    public RelayCommand SurpriseMeCommand { get; }

    public RelayCommand NewSongCommand { get; }

    public RelayCommand PlayMixCommand { get; }

    public RelayCommand SelectAllCommand { get; }

    public RelayCommand ClearMixCommand { get; }

    /// <summary>The genres on their category shelves.</summary>
    public IReadOnlyList<GenreGroupViewModel> Groups { get; private set; } = [];

    /// <summary>"Play mix (3)".</summary>
    public string PlayMixLabel => _services.Localization.Format("Generator_PlayMix", MixCount);

    private IEnumerable<GenreCardViewModel> Cards => Groups.SelectMany(group => group.Genres);

    private int MixCount => Cards.Count(card => card.IsInMix);

    private bool HasMix => MixCount > 0;

    /// <summary>Creates the texts again after the language changed.</summary>
    public void RefreshTexts()
    {
        CreateGallery();
    }

    private void CreateGallery()
    {
        var mix = _settings.GeneratorMixGenreIds.ToHashSet();
        Groups = _services.MusicGenerator.Genres
            .GroupBy(genre => genre.Category)
            .Select(group => new GenreGroupViewModel(_services.Localization.Get($"GenreCategory_{group.Key}"),
                group.Select(genre => new GenreCardViewModel(genre, GenreName(genre), PlayGenre, OnMixChanged))
                    .ToList()))
            .ToList();
        foreach (var card in Cards)
        {
            card.SetMixQuietly(mix.Contains(card.Genre.Id));
            card.IsCurrent = card.Genre.Id == Song?.Genre.Id;
        }

        OnPropertyChanged(nameof(Groups));
        NotifyMixChanged();
    }

    private string GenreName(MusicGenre genre)
    {
        return _services.Localization.Get($"Genre_{genre.Id}");
    }

    /// <summary>A click on a genre leaves the mix and plays that genre.</summary>
    private void PlayGenre(MusicGenre genre)
    {
        _isMixPlaying = false;
        PlayNewSong(genre);
    }

    private void PlayMix()
    {
        _isMixPlaying = true;
        PlayNewSong(NextGenre());
    }

    /// <summary>The genre of the next new song: one from the mix while it plays, else the current one.</summary>
    private MusicGenre NextGenre()
    {
        var genres = _services.MusicGenerator.Genres;
        if (!_isMixPlaying)
        {
            var currentId = Song?.Genre.Id ?? _settings.GeneratorGenreId;
            return genres.FirstOrDefault(genre => genre.Id == currentId) ?? PickRandom(genres);
        }

        var mix = Cards.Where(card => card.IsInMix).Select(card => card.Genre).ToList();
        var others = mix.Where(genre => genre.Id != Song?.Genre.Id).ToList(); // not the same genre twice in a row
        return PickRandom(others.Count > 0 ? others : mix);
    }

    private static MusicGenre PickRandom(IReadOnlyList<MusicGenre> genres)
    {
        return genres[Random.Shared.Next(genres.Count)];
    }

    private void TickAll(bool isInMix)
    {
        foreach (var card in Cards) card.SetMixQuietly(isInMix);
        OnMixChanged();
    }

    private void OnMixChanged()
    {
        if (!HasMix) _isMixPlaying = false;
        _settings.GeneratorMixGenreIds = Cards.Where(card => card.IsInMix).Select(card => card.Genre.Id).ToList();
        _services.Settings.ScheduleSave();
        NotifyMixChanged();
    }

    private void NotifyMixChanged()
    {
        OnPropertyChanged(nameof(PlayMixLabel));
        PlayMixCommand.NotifyCanExecuteChanged();
        SelectAllCommand.NotifyCanExecuteChanged();
        ClearMixCommand.NotifyCanExecuteChanged();
    }
}
