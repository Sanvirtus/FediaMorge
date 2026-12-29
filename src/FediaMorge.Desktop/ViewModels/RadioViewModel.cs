// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Collections.ObjectModel;
using FediaMorge.Desktop.Interfaces;
using FediaMorge.Desktop.Models;
using FediaMorge.Desktop.Services;
using FediaMorge.Music.Models;

namespace FediaMorge.Desktop.ViewModels;

/// <summary>The radio stations.</summary>
public sealed class RadioViewModel : ObservableObject, IPlaybackOwner
{
    private readonly PlayerViewModel _player;
    private readonly DesktopServices _services;
    private RadioStationViewModel? _current;
    private int _request;
    private CancellationTokenSource? _titles;

    /// <summary>Creates the page and loads the stations.</summary>
    public RadioViewModel(DesktopServices services, PlayerViewModel player)
    {
        _services = services;
        _player = player;
        player.Starting += OnPlayerStarting;
        services.ReportFailure(LoadAsync());
    }

    public ObservableCollection<RadioStationViewModel> Stations { get; } = [];

    /// <summary>The next station; a stream that ended by itself is opened again.</summary>
    public void PlayNext(bool hasFinished)
    {
        PlayNeighbour(hasFinished ? 0 : 1);
    }

    /// <inheritdoc />
    public bool PlayPrevious()
    {
        PlayNeighbour(-1);
        return true;
    }

    /// <summary>Plays a station.</summary>
    public void Play(RadioStationViewModel station)
    {
        _services.ReportFailure(PlayAsync(station, ++_request));
    }

    /// <summary>Adds a station.</summary>
    public Task AddAsync(RadioStation station)
    {
        Stations.Add(new RadioStationViewModel(station));
        return SaveAsync();
    }

    /// <summary>Changes a station.</summary>
    public Task ChangeAsync(RadioStationViewModel target, RadioStation edited)
    {
        target.Station = edited with { Id = target.Station.Id };
        return SaveAsync();
    }

    /// <summary>Removes a station.</summary>
    public Task RemoveAsync(RadioStationViewModel station)
    {
        Stations.Remove(station);
        return SaveAsync();
    }

    private async Task LoadAsync()
    {
        foreach (var station in await _services.RadioStations.LoadAsync())
            Stations.Add(new RadioStationViewModel(station));
    }

    private Task SaveAsync()
    {
        return _services.RadioStations.SaveAsync(Stations.Select(station => station.Station).ToList());
    }

    private void PlayNeighbour(int offset)
    {
        if (Stations.Count == 0) return;
        var index = _current is null ? 0 : Stations.IndexOf(_current) + offset;
        Play(Stations[(index + Stations.Count) % Stations.Count]);
    }

    private async Task PlayAsync(RadioStationViewModel station, int request)
    {
        try
        {
            var item = await _services.Tracks.OpenAsync(station.Station.ToPlaylistEntry());
            if (request != _request) return; // something else was started meanwhile
            _player.Play(this, item);
            _current = station;
            station.IsCurrent = true;
            _titles = new CancellationTokenSource();
            await FollowTitlesAsync(item, station.Station.StreamAddress, _titles.Token);
        }
        catch (Exception exception) when (exception is IOException or HttpRequestException)
        {
            _services.ShowError(_services.Localization.Format("Music_PlaybackFailed", station.Name, exception.Message));
        }
    }

    /// <summary>Shows the song that is on air below the name of the station.</summary>
    private async Task FollowTitlesAsync(PlaybackItem item, string address, CancellationToken cancellationToken)
    {
        var progress = new Progress<StreamMetadata>(metadata =>
        {
            if (cancellationToken.IsCancellationRequested) return;
            _player.ShowTexts(item with { Details = metadata.NowPlaying ?? metadata.Genre ?? item.Details });
        });
        try
        {
            var stream = await _services.StreamAddresses.ResolveAsync(new Uri(address), cancellationToken);
            await _services.StreamMetadata.WatchAsync(stream, progress, cancellationToken);
        }
        catch (Exception exception) when (exception is OperationCanceledException or IOException
                                              or HttpRequestException)
        {
            // The titles are an extra: the station plays without them.
        }
    }

    private void OnPlayerStarting(object? sender, EventArgs args)
    {
        _request++;
        _titles?.Cancel();
        if (_current is not null) _current.IsCurrent = false;
    }
}
