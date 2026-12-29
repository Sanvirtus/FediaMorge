// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Text.Json;
using Windows.System;
using FediaMorge.App.Helpers.Diagnostics;
using FediaMorge.App.Services;
using FediaMorge.App.ViewModels.Music;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;

namespace FediaMorge.App.Views.Music;

/// <summary>The music and radio player page: now playing, transport, playlist and station lists.</summary>
public sealed partial class MusicPlayerView : UserControl
{
    private const double SidePaneWidth = 320;
    private readonly NowPlayingView _nowPlaying;

    private readonly Window _owner;
    private readonly AppServices _services;
    private readonly MusicTransportView _transport;

    /// <summary>Creates the page.</summary>
    public MusicPlayerView(MusicPlayerViewModel viewModel, Window owner, AppServices services)
    {
        ViewModel = viewModel;
        _owner = owner;
        _services = services;
        InitializeComponent();
        _nowPlaying = new NowPlayingView(viewModel);
        _transport = new MusicTransportView(viewModel);
        NowPlayingHost.Content = _nowPlaying;
        StackedTransportHost.Content = _transport;
    }

    public MusicPlayerViewModel ViewModel { get; }

    /// <summary>x:Bind helper.</summary>
    public Visibility VisibleWhen(bool condition)
    {
        return condition ? Visibility.Visible : Visibility.Collapsed;
    }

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

    /// <summary>x:Bind helper: a song to save and no export already running.</summary>
    public bool CanSaveSong(bool hasSong, bool isSaving)
    {
        return hasSong && !isSaving;
    }

    /// <summary>
    ///     Arranges the player for <paramref name="skin" />: the cover on the left or right, the transport under the cover
    ///     or as a bar along the bottom, and the cover's shape.
    /// </summary>
    public void ApplySkin(SkinDefinition skin)
    {
        var coverOnRight = skin.Layout.CoverSide == CoverSide.Right;
        Grid.SetColumn(SidePane, coverOnRight ? 1 : 0);
        Grid.SetColumn(LibraryPane, coverOnRight ? 0 : 1);
        FirstColumn.Width = coverOnRight ? new GridLength(1, GridUnitType.Star) : new GridLength(SidePaneWidth);
        SecondColumn.Width = coverOnRight ? new GridLength(SidePaneWidth) : new GridLength(1, GridUnitType.Star);

        var isBar = skin.Layout.Transport == TransportPlacement.BottomBar;
        StackedTransportHost.Content = null;
        BarTransportHost.Content = null;
        (isBar ? BarTransportHost : StackedTransportHost).Content = _transport;
        BarTransportHost.Visibility = isBar ? Visibility.Visible : Visibility.Collapsed;
        _transport.SetBarLayout(isBar);
        _nowPlaying.ApplySkin(skin);
    }

    private void OnTrackDoubleTapped(object sender, DoubleTappedRoutedEventArgs e)
    {
        PlaySelectedTrack();
    }

    private void OnStationDoubleTapped(object sender, DoubleTappedRoutedEventArgs e)
    {
        PlaySelectedStation();
    }

    private void OnTrackListKeyDown(object sender, KeyRoutedEventArgs e)
    {
        if (e.Key == VirtualKey.Enter) PlaySelectedTrack();
        else if (e.Key == VirtualKey.Delete) RemoveSelectedTracks();
        else return;
        e.Handled = true;
    }

    private void OnStationListKeyDown(object sender, KeyRoutedEventArgs e)
    {
        if (e.Key != VirtualKey.Enter) return;
        e.Handled = true;
        PlaySelectedStation();
    }

    private void PlaySelectedTrack()
    {
        if (TrackList.SelectedItem is PlaylistEntryViewModel track) ViewModel.PlayTrackAsync(track).ReportFailure();
    }

    private void PlaySelectedStation()
    {
        if (StationList.SelectedItem is RadioStationViewModel station)
            ViewModel.PlayStationAsync(station).ReportFailure();
    }

    private void RemoveSelectedTracks()
    {
        ViewModel.RemoveTracks(TrackList.SelectedItems.OfType<PlaylistEntryViewModel>().ToList());
    }

    private void OnRemoveTracksClick(object sender, RoutedEventArgs e)
    {
        RemoveSelectedTracks();
    }

    private void OnStationsReordered(ListViewBase sender, DragItemsCompletedEventArgs args)
    {
        ViewModel.SaveStationOrderAsync().ReportFailure();
    }


    private void OnPlayPauseAccelerator(KeyboardAccelerator sender, KeyboardAcceleratorInvokedEventArgs args)
    {
        InvokeShortcut(ViewModel.PlayPauseCommand, args);
    }

    private void OnNextAccelerator(KeyboardAccelerator sender, KeyboardAcceleratorInvokedEventArgs args)
    {
        InvokeShortcut(ViewModel.NextCommand, args);
    }

    private void OnPreviousAccelerator(KeyboardAccelerator sender, KeyboardAcceleratorInvokedEventArgs args)
    {
        InvokeShortcut(ViewModel.PreviousCommand, args);
    }

    /// <summary>Shortcuts apply only while the page is visible and the user is not typing.</summary>
    private void InvokeShortcut(RelayCommand command, KeyboardAcceleratorInvokedEventArgs args)
    {
        if (ActualWidth <= 0 || !IsLoaded || FocusManager.GetFocusedElement(XamlRoot) is TextBox) return;
        args.Handled = true;
        command.Execute(null);
    }

    /// <summary>Runs a user action, showing file and format problems in the page's info bar.</summary>
    private async Task RunAsync(Func<Task> action)
    {
        try
        {
            await action();
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException
                                              or NotSupportedException or InvalidDataException or JsonException)
        {
            ViewModel.ErrorMessage = exception.Message;
        }
    }
}
