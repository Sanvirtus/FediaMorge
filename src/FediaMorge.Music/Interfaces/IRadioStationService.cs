// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Music.Interfaces;

/// <summary>The user's favorite radio stations, kept in %APPDATA%\FediaMorge\radio-stations.json.</summary>
public interface IRadioStationService
{
    /// <summary>Loads the stations; the first run starts with a few well-known stations.</summary>
    Task<IReadOnlyList<RadioStation>> LoadAsync(CancellationToken cancellationToken = default);

    /// <summary>Saves the complete list, in order.</summary>
    Task SaveAsync(IReadOnlyList<RadioStation> stations, CancellationToken cancellationToken = default);
}
