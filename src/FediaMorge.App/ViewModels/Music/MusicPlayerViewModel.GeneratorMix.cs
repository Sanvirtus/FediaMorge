// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.App.ViewModels.Music;

/// <summary>
///     The generator's mix: genres ticked on their cards. While the mix plays, every new song (Next, New song, the end
///     of a song) is composed in a genre picked at random from the ticked ones.
/// </summary>
public sealed partial class MusicPlayerViewModel
{
    private readonly List<GenreCardViewModel> _mixGenres = [];
    private bool _isMixPlaying;

    public RelayCommand PlayMixCommand { get; private set; } = null!;

    public RelayCommand ClearMixCommand { get; private set; } = null!;

    public RelayCommand SelectAllGenresCommand { get; private set; } = null!;

    /// <summary>True while new songs are drawn from the mix.</summary>
    public bool IsMixPlaying
    {
        get => _isMixPlaying;
        private set => SetProperty(ref _isMixPlaying, value);
    }

    public bool HasMix => _mixGenres.Count > 0;

    /// <summary>True while at least one genre is not ticked.</summary>
    public bool CanSelectAllGenres => _mixGenres.Count < GenreGroups.Sum(group => group.Genres.Count);

    /// <summary>"Play mix (3)".</summary>
    public string PlayMixLabel => _services.Localization.Format("Generator_PlayMix", _mixGenres.Count);

    /// <summary>Starts the mix with a song in one of the ticked genres.</summary>
    public Task PlayMixAsync()
    {
        if (!HasMix) return Task.CompletedTask;
        IsMixPlaying = true;
        return PlayNewGeneratedAsync(PickMixGenre());
    }

    private void InitializeMix()
    {
        PlayMixCommand = new RelayCommand(() => RunSafely(PlayMixAsync));
        ClearMixCommand = new RelayCommand(ClearMix);
        SelectAllGenresCommand = new RelayCommand(SelectAllGenres);
        foreach (var genreId in _settings.GeneratorMixGenreIds)
        {
            if (FindGenreCard(genreId) is not { } card || _mixGenres.Contains(card)) continue;
            card.RestoreMix(true);
            _mixGenres.Add(card);
        }
    }

    /// <summary>A random ticked genre, avoiding the one just played when there is a choice.</summary>
    private GenreCardViewModel? PickMixGenre()
    {
        if (_mixGenres.Count == 0) return null;
        var choices = _mixGenres.Count > 1 ? _mixGenres.Where(card => card != _currentGenre).ToList() : _mixGenres;
        return choices[Random.Shared.Next(choices.Count)];
    }

    private void OnMixChanged(GenreCardViewModel card)
    {
        if (card.IsInMix && !_mixGenres.Contains(card)) _mixGenres.Add(card);
        else if (!card.IsInMix) _mixGenres.Remove(card);
        if (_mixGenres.Count == 0) IsMixPlaying = false;
        SaveMix();
    }

    /// <summary>Ticks every genre, saving once rather than for each card.</summary>
    private void SelectAllGenres()
    {
        foreach (var card in GenreGroups.SelectMany(group => group.Genres).Except(_mixGenres).ToList())
        {
            card.RestoreMix(true);
            _mixGenres.Add(card);
        }

        SaveMix();
    }

    private void ClearMix()
    {
        foreach (var card in _mixGenres) card.RestoreMix(false);
        _mixGenres.Clear();
        IsMixPlaying = false;
        SaveMix();
    }

    private void SaveMix()
    {
        _settings.GeneratorMixGenreIds = _mixGenres.Select(card => card.Genre.Id).ToList();
        _services.Settings.ScheduleSave();
        OnPropertyChanged(nameof(HasMix));
        OnPropertyChanged(nameof(CanSelectAllGenres));
        OnPropertyChanged(nameof(PlayMixLabel));
    }
}
