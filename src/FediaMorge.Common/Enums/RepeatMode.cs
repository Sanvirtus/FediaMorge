// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Common.Enums;

/// <summary>What happens when the current track ends.</summary>
public enum RepeatMode
{
    /// <summary>Play the list once and stop after the last track.</summary>
    Off,

    /// <summary>Start again from the first track after the last one.</summary>
    All,

    /// <summary>Play the current track again and again.</summary>
    One
}
