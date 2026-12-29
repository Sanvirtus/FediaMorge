// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using Avalonia.Media;
using FediaMorge.Desktop.Helpers;

namespace FediaMorge.Desktop.ViewModels;

/// <summary>One genre in the gallery.</summary>
public sealed class GenreCardViewModel : ObservableObject
{
    private readonly Action _mixChanged;
    private bool _isCurrent;
    private bool _isInMix;

    /// <summary>Creates the card; a click runs <paramref name="play" />, a tick runs <paramref name="mixChanged" />.</summary>
    public GenreCardViewModel(MusicGenre genre, string name, Action<MusicGenre> play, Action mixChanged)
    {
        _mixChanged = mixChanged;
        Genre = genre;
        Name = name;
        var color = ColorMath.FromRgb(genre.AccentColor);
        Background = new SolidColorBrush(color);
        Foreground = new SolidColorBrush(ColorMath.TextOn(color));
        PlayCommand = new RelayCommand(() => play(genre));
    }

    public MusicGenre Genre { get; }

    /// <summary>The localized name.</summary>
    public string Name { get; }

    public IBrush Background { get; }

    public IBrush Foreground { get; }

    public RelayCommand PlayCommand { get; }

    /// <summary>True while a song of this genre is on; the card gets a frame.</summary>
    public bool IsCurrent
    {
        get => _isCurrent;
        set => SetProperty(ref _isCurrent, value);
    }

    /// <summary>True when the genre is ticked for the mix.</summary>
    public bool IsInMix
    {
        get => _isInMix;
        set
        {
            if (SetProperty(ref _isInMix, value)) _mixChanged();
        }
    }

    /// <summary>Ticks or unticks the card without reporting it, for changing many at once.</summary>
    public void SetMixQuietly(bool isInMix)
    {
        SetProperty(ref _isInMix, isInMix, nameof(IsInMix));
    }
}
