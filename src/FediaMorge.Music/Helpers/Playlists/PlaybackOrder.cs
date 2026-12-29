// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Music.Helpers.Playlists;

/// <summary>
///     Decides which playlist index plays next, honoring shuffle and repeat. With shuffle on, the tracks are played in
///     a random permutation (every track once per round) instead of picking a random track each time, so nothing
///     repeats before the whole list has played; a new permutation starts each round.
/// </summary>
public sealed class PlaybackOrder(Random random)
{
    private const int NoTrack = -1;

    private List<int> _order = [];
    private int _orderPosition = NoTrack;

    /// <summary>Creates an order with a time-seeded random generator.</summary>
    public PlaybackOrder()
        : this(new Random())
    {
    }

    /// <summary>Number of tracks.</summary>
    public int Count => _order.Count;

    /// <summary>Playlist index of the current track, or -1.</summary>
    public int CurrentIndex => _orderPosition >= 0 && _orderPosition < _order.Count ? _order[_orderPosition] : NoTrack;

    public bool IsShuffleEnabled { get; private set; }

    public RepeatMode RepeatMode { get; set; } = RepeatMode.All;

    /// <summary>
    ///     Starts over for a list of <paramref name="count" /> tracks, with <paramref name="currentIndex" /> playing
    ///     (or -1).
    /// </summary>
    public void Reset(int count, int currentIndex)
    {
        _order = Enumerable.Range(0, count).ToList();
        _orderPosition = NoTrack;
        if (IsShuffleEnabled) Shuffle(currentIndex);
        MoveTo(currentIndex);
    }

    /// <summary>Turns shuffle on or off, keeping the current track.</summary>
    public void SetShuffle(bool isEnabled)
    {
        IsShuffleEnabled = isEnabled;
        Reset(Count, CurrentIndex);
    }

    /// <summary>Makes <paramref name="index" /> the current track (when the user picks a track).</summary>
    public void MoveTo(int index)
    {
        _orderPosition = _order.IndexOf(index);
    }

    /// <summary>
    ///     The track after the current one, or null when playback should stop. <paramref name="isTrackFinished" /> is
    ///     true when the current track ended by itself (only then does "repeat one" replay it).
    /// </summary>
    public int? Next(bool isTrackFinished)
    {
        if (Count == 0) return null;
        if (isTrackFinished && RepeatMode == RepeatMode.One && CurrentIndex != NoTrack) return CurrentIndex;

        if (_orderPosition + 1 < Count)
        {
            _orderPosition++;
            return CurrentIndex;
        }

        if (RepeatMode == RepeatMode.Off && isTrackFinished) return null;
        if (IsShuffleEnabled) Shuffle(NoTrack);
        _orderPosition = 0;
        return CurrentIndex;
    }

    /// <summary>The track before the current one; wraps to the last track at the start of the list.</summary>
    public int? Previous()
    {
        if (Count == 0) return null;
        _orderPosition = _orderPosition > 0 ? _orderPosition - 1 : Count - 1;
        return CurrentIndex;
    }

    /// <summary>Fisher–Yates shuffle; <paramref name="firstIndex" /> (when valid) is moved to the front.</summary>
    private void Shuffle(int firstIndex)
    {
        for (var position = _order.Count - 1; position > 0; position--)
        {
            var swapPosition = random.Next(position + 1);
            (_order[position], _order[swapPosition]) = (_order[swapPosition], _order[position]);
        }

        var firstPosition = _order.IndexOf(firstIndex);
        if (firstPosition > 0) (_order[0], _order[firstPosition]) = (_order[firstPosition], _order[0]);
    }
}
