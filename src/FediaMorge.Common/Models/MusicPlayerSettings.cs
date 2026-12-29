// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Common.Models;

/// <summary>Remembered state of the music and radio player.</summary>
public sealed class MusicPlayerSettings
{
    /// <summary>Volume, 0–100.</summary>
    public double Volume { get; set; } = 80;

    public bool IsMuted { get; set; }

    /// <summary>Stereo balance from -1 (left) to 1 (right).</summary>
    public double Balance { get; set; }

    public bool IsShuffleEnabled { get; set; }

    public RepeatMode RepeatMode { get; set; } = RepeatMode.All;

    /// <summary>The playlist that was open last.</summary>
    public Guid? ActivePlaylistId { get; set; }

    /// <summary>Index of the selected tab (0 = playlist, 1 = radio, 2 = generator).</summary>
    public int SelectedTabIndex { get; set; }

    /// <summary>The genre the music generator played last.</summary>
    public string? GeneratorGenreId { get; set; }

    /// <summary>The format a generated song was saved in last (a format id such as "mp3").</summary>
    public string GeneratorSaveFormat { get; set; } = "mp3";

    /// <summary>The genres ticked for the generator's mix: each new song picks one of them at random.</summary>
    public List<string> GeneratorMixGenreIds { get; set; } = [];

    /// <summary>Hide the window to the notification area (system tray) when it is minimized.</summary>
    public bool MinimizeToTray { get; set; }
}
