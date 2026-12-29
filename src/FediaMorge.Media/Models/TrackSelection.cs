// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Media.Models;

/// <summary>Track selection for one track type. Track ids come from <see cref="MediaInfo" />.</summary>
/// <param name="Mode">Keep all, selected or no tracks.</param>
/// <param name="TrackIds">Ids of the tracks to keep when <paramref name="Mode" /> is <see cref="TrackMode.Selected" />.</param>
public sealed record TrackSelection(TrackMode Mode, IReadOnlyCollection<int> TrackIds)
{
    /// <summary>Keep every track.</summary>
    public static TrackSelection All { get; } = new(TrackMode.All, []);

    /// <summary>Remove every track.</summary>
    public static TrackSelection None { get; } = new(TrackMode.None, []);

    /// <summary>Keep only the given tracks.</summary>
    public static TrackSelection Only(params int[] trackIds)
    {
        return new TrackSelection(TrackMode.Selected, trackIds);
    }

    /// <summary>Returns true when the track with <paramref name="trackId" /> is kept.</summary>
    public bool Includes(int trackId)
    {
        return Mode switch
        {
            TrackMode.All => true,
            TrackMode.Selected => TrackIds.Contains(trackId),
            _ => false
        };
    }
}
