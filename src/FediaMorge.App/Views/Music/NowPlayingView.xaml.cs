// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.ComponentModel;
using FediaMorge.App.Helpers.Music;
using FediaMorge.App.ViewModels.Music;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace FediaMorge.App.Views.Music;

/// <summary>The cover art, title, artist, album line and the radio's "on air" text.</summary>
public sealed partial class NowPlayingView : UserControl
{
    private readonly CoverSpinner _spinner;

    /// <summary>Creates the view for <paramref name="viewModel" />.</summary>
    public NowPlayingView(MusicPlayerViewModel viewModel)
    {
        ViewModel = viewModel;
        InitializeComponent();
        _spinner = new CoverSpinner(CoverContent);
        viewModel.PropertyChanged += OnViewModelPropertyChanged;
        Unloaded += (_, _) => viewModel.PropertyChanged -= OnViewModelPropertyChanged;
    }

    public MusicPlayerViewModel ViewModel { get; }

    /// <summary>x:Bind helper.</summary>
    public Visibility CollapsedWhen(bool condition)
    {
        return condition ? Visibility.Collapsed : Visibility.Visible;
    }

    /// <summary>x:Bind helper.</summary>
    public Visibility VisibleWhenText(string? text)
    {
        return string.IsNullOrEmpty(text) ? Visibility.Collapsed : Visibility.Visible;
    }

    /// <summary>Shapes the cover for <paramref name="skin" /> and lets it spin like a record while music plays.</summary>
    public void ApplySkin(SkinDefinition skin)
    {
        var layout = skin.Layout;
        CoverFrame.CornerRadius = new CornerRadius(layout.CoverShape switch
        {
            CoverShape.Circle => CoverFrame.Width / 2,
            CoverShape.Square => 0,
            _ => skin.Shape.CornerRadius
        });
        RecordHole.Visibility = layout.CoverShape == CoverShape.Circle ? Visibility.Visible : Visibility.Collapsed;
        _spinner.IsEnabled = layout.SpinCover;
        _spinner.IsPlaying = ViewModel.IsPlaying;
    }

    private void OnViewModelPropertyChanged(object? sender, PropertyChangedEventArgs args)
    {
        if (args.PropertyName == nameof(MusicPlayerViewModel.IsPlaying)) _spinner.IsPlaying = ViewModel.IsPlaying;
    }
}
