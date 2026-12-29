// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Desktop.Interfaces;

/// <summary>A page whose music is playing; it decides what comes before and after.</summary>
public interface IPlaybackOwner
{
    /// <summary>Plays what comes next.</summary>
    /// <param name="hasFinished">True when the last one was played to its end, false when the user skipped it.</param>
    void PlayNext(bool hasFinished);

    /// <summary>Plays what came before; false when there is nothing.</summary>
    bool PlayPrevious();
}
