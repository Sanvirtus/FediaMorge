// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Common.Interfaces;

/// <summary>Loads and persists <see cref="AppSettings" />.</summary>
public interface ISettingsService
{
    /// <summary>The current settings. Mutate through <see cref="UpdateAsync" /> so changes are saved.</summary>
    AppSettings Current { get; }

    /// <summary>Full path of the settings file.</summary>
    string FilePath { get; }

    /// <summary>Raised after settings were saved.</summary>
    event EventHandler? Saved;

    /// <summary>Loads the settings file (missing or corrupt files yield defaults).</summary>
    Task LoadAsync(CancellationToken cancellationToken = default);

    /// <summary>Writes the current settings to disk atomically.</summary>
    Task SaveAsync(CancellationToken cancellationToken = default);

    /// <summary>
    ///     Saves shortly after the last call (debounced), for values that change continuously such as a volume slider.
    ///     Call <see cref="SaveAsync" /> on exit to flush a pending save.
    /// </summary>
    void ScheduleSave();

    /// <summary>Applies <paramref name="change" /> to the current settings and saves them.</summary>
    Task UpdateAsync(Action<AppSettings> change, CancellationToken cancellationToken = default);
}
