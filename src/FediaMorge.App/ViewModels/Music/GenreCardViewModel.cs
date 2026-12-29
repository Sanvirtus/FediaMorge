// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using Windows.UI;
using FediaMorge.Music.Models.Generation;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;

namespace FediaMorge.App.ViewModels.Music;

/// <summary>A genre card in the generator gallery.</summary>
public sealed class GenreCardViewModel : ObservableObject
{
    private const int RedShift = 16;
    private const int GreenShift = 8;
    private const double RedWeight = 0.299; // perceived brightness (ITU-R BT.601)
    private const double GreenWeight = 0.587;
    private const double BlueWeight = 0.114;
    private const double DarkTextThreshold = 160;
    private const byte DarkTextLevel = 0x1A;
    private const double CurrentBorder = 3;

    private readonly Action<GenreCardViewModel> _mixChanged;
    private bool _isCurrent;
    private bool _isInMix;

    /// <summary>
    ///     Creates the card; clicking it runs <paramref name="play" />, ticking it for the mix runs
    ///     <paramref name="mixChanged" />.
    /// </summary>
    public GenreCardViewModel(MusicGenre genre, string name, Action<GenreCardViewModel> play,
        Action<GenreCardViewModel> mixChanged)
    {
        _mixChanged = mixChanged;
        Genre = genre;
        Name = name;
        var color = Color.FromArgb(byte.MaxValue, (byte)(genre.AccentColor >> RedShift),
            (byte)(genre.AccentColor >> GreenShift),
            (byte)genre.AccentColor);
        Background = new SolidColorBrush(color);
        var brightness = RedWeight * color.R + GreenWeight * color.G + BlueWeight * color.B;
        Foreground = new SolidColorBrush(brightness > DarkTextThreshold
            ? Color.FromArgb(byte.MaxValue, DarkTextLevel, DarkTextLevel, DarkTextLevel)
            : Color.FromArgb(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue));
        PlayCommand = new RelayCommand(() => play(this));
    }

    public MusicGenre Genre { get; }

    /// <summary>The localized genre name.</summary>
    public string Name { get; }

    /// <summary>The genre colour.</summary>
    public Brush Background { get; }

    /// <summary>Black or white, whichever reads better on <see cref="Background" />.</summary>
    public Brush Foreground { get; }

    /// <summary>Starts a new song in this genre.</summary>
    public RelayCommand PlayCommand { get; }

    /// <summary>True while a song of this genre plays.</summary>
    public bool IsCurrent
    {
        get => _isCurrent;
        set
        {
            if (SetProperty(ref _isCurrent, value)) OnPropertyChanged(nameof(BorderThickness));
        }
    }

    /// <summary>True when the genre is ticked for the mix.</summary>
    public bool IsInMix
    {
        get => _isInMix;
        set
        {
            if (SetProperty(ref _isInMix, value)) _mixChanged(this);
        }
    }

    /// <summary>The playing genre's card gets a frame.</summary>
    public Thickness BorderThickness => new(IsCurrent ? CurrentBorder : 0);

    /// <summary>Ticks the card without reporting it (restoring the saved mix, or changing many cards at once).</summary>
    public void RestoreMix(bool isInMix)
    {
        _isInMix = isInMix;
        OnPropertyChanged(nameof(IsInMix));
    }
}
