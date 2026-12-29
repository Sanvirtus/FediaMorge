// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Collections.ObjectModel;
using FediaMorge.App.Enums;

namespace FediaMorge.App.ViewModels.Music;

/// <summary>Favorite radio stations: playing, switching, adding, editing and removing them.</summary>
public sealed partial class MusicPlayerViewModel
{
    private RadioStationViewModel? _currentStation;

    /// <summary>The saved stations, in the user's order.</summary>
    public ObservableCollection<RadioStationViewModel> Stations { get; } = [];

    /// <summary>Starts streaming <paramref name="station" />.</summary>
    public async Task PlayStationAsync(RadioStationViewModel station)
    {
        SetCurrentStation(station);
        SetCurrentTrack(null);
        await PlayEntryAsync(station.Station.ToPlaylistEntry(), MusicSource.Radio);
    }

    /// <summary>Adds a station at the end of the list.</summary>
    public async Task AddStationAsync(RadioStation station)
    {
        Stations.Add(new RadioStationViewModel(station));
        await SaveStationsAsync();
    }

    /// <summary>Replaces a station after editing; a playing station restarts when its address changed.</summary>
    public async Task UpdateStationAsync(RadioStationViewModel target, RadioStation edited)
    {
        var addressChanged =
            !string.Equals(target.Station.StreamAddress, edited.StreamAddress, StringComparison.Ordinal);
        target.Station = edited with { Id = target.Station.Id };
        await SaveStationsAsync();
        if (target.IsCurrent && addressChanged) await PlayStationAsync(target);
    }

    /// <summary>Removes a station; the stream keeps playing until another one is chosen.</summary>
    public async Task RemoveStationAsync(RadioStationViewModel station)
    {
        if (station == _currentStation) SetCurrentStation(null);
        Stations.Remove(station);
        await SaveStationsAsync();
    }

    /// <summary>Called after the user reordered the stations by drag and drop.</summary>
    public Task SaveStationOrderAsync()
    {
        return SaveStationsAsync();
    }

    private async Task LoadStationsAsync()
    {
        Stations.Clear();
        foreach (var station in await _services.RadioStations.LoadAsync())
            Stations.Add(new RadioStationViewModel(station));
    }

    /// <summary>Next/Previous while listening to the radio switch to the neighboring station (wrapping around).</summary>
    private async Task PlayAdjacentStationAsync(int offset)
    {
        if (Stations.Count == 0) return;
        var currentIndex = _currentStation is null ? -1 : Stations.IndexOf(_currentStation);
        var nextIndex =
            ((currentIndex + offset) % Stations.Count + Stations.Count) % Stations.Count; // modulo that stays positive
        await PlayStationAsync(Stations[nextIndex]);
    }

    private void SetCurrentStation(RadioStationViewModel? station)
    {
        if (_currentStation is not null) _currentStation.IsCurrent = false;
        _currentStation = station;
        if (station is not null) station.IsCurrent = true;
    }

    private async Task SaveStationsAsync()
    {
        try
        {
            await _services.RadioStations.SaveAsync(Stations.Select(station => station.Station).ToList());
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            ErrorMessage = exception.Message;
        }
    }
}
