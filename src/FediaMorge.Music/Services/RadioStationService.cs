// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Text.Json;
using FediaMorge.Common.Helpers;
using FediaMorge.Music.Helpers.Playlists;

namespace FediaMorge.Music.Services;

/// <summary>Stores the favorite radio stations as a JSON list.</summary>
public sealed class RadioStationService : IRadioStationService
{
    private readonly SemaphoreSlim _writeLock = new(1, 1);

    /// <summary>Creates the service for the default file.</summary>
    public RadioStationService()
        : this(Path.Combine(AppPaths.RoamingDataDirectory, "radio-stations.json"))
    {
    }

    /// <summary>Creates the service for a custom file (used by tests).</summary>
    public RadioStationService(string filePath)
    {
        FilePath = filePath;
    }

    /// <summary>The JSON file holding the stations.</summary>
    public string FilePath { get; }

    /// <summary>Stations offered on the first run: long-running, listener-supported Internet stations.</summary>
    public static IReadOnlyList<RadioStation> StarterStations { get; } =
    [
        new()
        {
            Name = "SomaFM: Groove Salad", StreamAddress = "https://ice1.somafm.com/groovesalad-128-mp3",
            Genre = "Ambient / Downtempo", Description = "A nicely chilled plate of ambient beats and grooves."
        },
        new()
        {
            Name = "SomaFM: Drone Zone", StreamAddress = "https://ice1.somafm.com/dronezone-128-mp3", Genre = "Ambient",
            Description = "Atmospheric textures with minimal beats."
        },
        new()
        {
            Name = "SomaFM: Secret Agent", StreamAddress = "https://ice1.somafm.com/secretagent-128-mp3",
            Genre = "Lounge", Description = "The soundtrack for your stylish, mysterious, dangerous life."
        },
        new()
        {
            Name = "Radio Paradise: Main Mix", StreamAddress = "https://stream.radioparadise.com/mp3-128",
            Genre = "Eclectic", Description = "Rock, world, electronica and more, mixed by real DJs."
        }
    ];

    /// <inheritdoc />
    public async Task<IReadOnlyList<RadioStation>> LoadAsync(CancellationToken cancellationToken = default)
    {
        if (!File.Exists(FilePath)) return StarterStations;
        try
        {
            var stream = File.OpenRead(FilePath);
            await using var streamScope = stream.ConfigureAwait(false); // never resume on the caller's (UI) thread
            return await JsonSerializer
                .DeserializeAsync<List<RadioStation>>(stream, MusicJson.Options, cancellationToken)
                .ConfigureAwait(false) ?? [];
        }
        catch (Exception exception) when (exception is IOException or JsonException or UnauthorizedAccessException)
        {
            return StarterStations; // a damaged file must not leave the radio page empty
        }
    }

    /// <inheritdoc />
    public async Task SaveAsync(IReadOnlyList<RadioStation> stations, CancellationToken cancellationToken = default)
    {
        await _writeLock.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
            var temporaryPath = FilePath + ".tmp";
            var stream = File.Create(temporaryPath);
            await using (stream.ConfigureAwait(false))
            {
                await JsonSerializer.SerializeAsync(stream, stations, MusicJson.Options, cancellationToken)
                    .ConfigureAwait(false);
            }

            File.Move(temporaryPath, FilePath, true);
        }
        finally
        {
            _writeLock.Release();
        }
    }
}
