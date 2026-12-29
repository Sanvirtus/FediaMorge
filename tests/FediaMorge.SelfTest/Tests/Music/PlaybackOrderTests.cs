// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Music.Helpers.Playlists;
using FediaMorge.SelfTest.Helpers;

namespace FediaMorge.SelfTest.Tests.Music;

/// <summary>Next/previous track decisions with shuffle and the three repeat modes.</summary>
internal static class PlaybackOrderTests
{
    private const int TrackCount = 6;
    private const int FixedSeed = 1234;

    [SelfTest]
    public static void RepeatOffStopsAfterTheLastTrackButNextButtonWraps()
    {
        var order = new PlaybackOrder { RepeatMode = RepeatMode.Off };
        order.Reset(3, 0);
        Check.Equal(1, order.Next(true), "second track");
        Check.Equal(2, order.Next(true), "third track");
        Check.Equal(null, order.Next(true), "stops at the end");
        Check.Equal(0, order.Next(false), "the Next button still wraps around");
    }

    [SelfTest]
    public static void RepeatOneReplaysOnlyWhenTheTrackEnds()
    {
        var order = new PlaybackOrder { RepeatMode = RepeatMode.One };
        order.Reset(3, 1);
        Check.Equal(1, order.Next(true), "same track again");
        Check.Equal(2, order.Next(false), "Next button moves on");
        Check.Equal(1, order.Previous(), "Previous button");
    }

    [SelfTest]
    public static void ShufflePlaysEveryTrackOncePerRoundStartingWithTheCurrentOne()
    {
        var order = new PlaybackOrder(new Random(FixedSeed)) { RepeatMode = RepeatMode.All };
        order.Reset(TrackCount, 4);
        order.SetShuffle(true);
        Check.Equal(4, order.CurrentIndex, "current track kept");

        var played = new List<int> { order.CurrentIndex };
        for (var step = 1; step < TrackCount; step++) played.Add(order.Next(true)!.Value);
        Check.Equal(TrackCount, played.Distinct().Count(), "no repeats within a round");
        Check.That(!played.SequenceEqual(Enumerable.Range(0, TrackCount)), "order is shuffled");

        var secondRound = Enumerable.Range(0, TrackCount).Select(_ => order.Next(true)!.Value).ToList();
        Check.Equal(TrackCount, secondRound.Distinct().Count(), "a new full round after wrapping");
    }

    [SelfTest]
    public static void TurningShuffleOffReturnsToListOrder()
    {
        var order = new PlaybackOrder(new Random(FixedSeed));
        order.Reset(TrackCount, 2);
        order.SetShuffle(true);
        order.SetShuffle(false);
        Check.Equal(2, order.CurrentIndex, "current track kept");
        Check.Equal(3, order.Next(true), "list order again");
    }
}
