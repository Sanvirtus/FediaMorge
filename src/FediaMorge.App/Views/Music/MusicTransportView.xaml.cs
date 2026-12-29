// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.App.ViewModels.Music;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;

namespace FediaMorge.App.Views.Music;

/// <summary>
///     Seek bar, transport buttons, volume and balance. Two arrangements: stacked under the cover art, or one
///     full-width bar (buttons, seek bar, volume side by side) along the bottom of the player, as in AIMP.
/// </summary>
public sealed partial class MusicTransportView : UserControl
{
    private const double DimmedOpacity = 0.45;
    private const double FullOpacity = 1;
    private const double BarVolumeWidth = 260;
    private const double BarColumnSpacing = 20;

    /// <summary>Creates the controls for <paramref name="viewModel" />.</summary>
    public MusicTransportView(MusicPlayerViewModel viewModel)
    {
        ViewModel = viewModel;
        InitializeComponent();
    }

    public MusicPlayerViewModel ViewModel { get; }

    /// <summary>x:Bind helper: a dimmed icon means "off".</summary>
    public double OpacityFor(bool isOn)
    {
        return isOn ? FullOpacity : DimmedOpacity;
    }

    /// <summary>Switches between the stacked and the bottom-bar arrangement.</summary>
    public void SetBarLayout(bool isBar)
    {
        Frame.Style = isBar ? BarFrameStyle : StackedFrameStyle;
        LayoutRoot.ColumnSpacing = isBar ? BarColumnSpacing : 0; // empty columns would still take the spacing
        var columns = LayoutRoot.ColumnDefinitions;
        columns[0].Width = isBar ? GridLength.Auto : new GridLength(1, GridUnitType.Star);
        columns[1].Width = isBar ? new GridLength(1, GridUnitType.Star) : GridLength.Auto;
        columns[2].Width = isBar ? new GridLength(BarVolumeWidth) : GridLength.Auto;

        // Bar: buttons | seek | volume in one row. Stacked: seek, buttons, volume from top to bottom.
        Place(ButtonsBlock, isBar ? 0 : 1, 0);
        Place(SeekBlock, 0, isBar ? 1 : 0);
        Place(VolumeBlock, isBar ? 0 : 2, isBar ? 2 : 0);

        // The time sits next to the seek bar in the bar, under it when stacked.
        Grid.SetRow(TimeText, isBar ? 0 : 1);
        Grid.SetColumn(TimeText, isBar ? 1 : 0);
        Grid.SetColumnSpan(SeekSlider, isBar ? 1 : 2);
    }

    private static void Place(FrameworkElement element, int row, int column)
    {
        Grid.SetRow(element, row);
        Grid.SetColumn(element, column);
    }

    /// <summary>Double-clicking the balance slider centers it.</summary>
    private void OnBalanceDoubleTapped(object sender, DoubleTappedRoutedEventArgs e)
    {
        ViewModel.Balance = 0;
    }
}
