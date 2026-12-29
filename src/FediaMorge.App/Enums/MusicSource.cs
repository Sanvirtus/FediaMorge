// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.App.Enums;

/// <summary>What the music player is currently playing from.</summary>
public enum MusicSource
{
    /// <summary>Nothing is loaded.</summary>
    None,

    /// <summary>A track of the active playlist.</summary>
    Playlist,

    /// <summary>A saved radio station.</summary>
    Radio,

    /// <summary>A song the music generator is composing live.</summary>
    Generator
}
