// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using static FediaMorge.Compression.Helpers.LzmaConstants;

namespace FediaMorge.Compression.Helpers;

/// <summary>
///     The thorough parser: a shortest-path search over the next few thousand positions, where every literal, short
///     repeat, repeat and match is an edge priced from the encoder's current probabilities. The cheapest path to the
///     point where all candidate paths meet is taken.
/// </summary>
/// <remarks>
///     Each position is reached in order, so the state and distances each path leaves behind are known exactly when the
///     position's own edges are priced. A match of at least the "nice" length ends the search at once.
/// </remarks>
internal sealed class LzmaOptimalParser(
    LzmaMatchFinder finder,
    LzmaPriceModel prices,
    LzmaProperties properties,
    int niceLength)
    : ILzmaParser
{
    private const int OptimumWindow = 1 << 12;
    private const int Infinity = int.MaxValue / 2;
    private readonly uint[] _distances = new uint[MatchLengthMax + 1];
    private readonly int[] _lengths = new int[MatchLengthMax + 1];

    private readonly LzmaParseNode[] _nodes = new LzmaParseNode[OptimumWindow + MatchLengthMax + 1];
    private readonly int _positionMask = (1 << properties.PositionBits) - 1;
    private readonly int[] _repeatLengths = new int[RepeatCount];
    private int _last;

    /// <inheritdoc />
    public void Parse(long position, int state, ReadOnlySpan<uint> repeats, List<LzmaDecision> output)
    {
        _nodes[0] = new LzmaParseNode
        {
            State = state, Repeat0 = repeats[0], Repeat1 = repeats[1], Repeat2 = repeats[2], Repeat3 = repeats[3]
        };
        _last = 0;
        int final;
        for (var current = 0;; current++)
        {
            if (current > 0)
            {
                if (current == _last || current >= OptimumWindow)
                {
                    final = current;
                    break;
                }

                ResolveNode(current);
            }

            var nodePosition = position + current;
            var available = (int)Math.Min(MatchLengthMax, finder.End - nodePosition);
            var matchCount = finder.FindMatches(nodePosition, available, _lengths, _distances);
            var bestRepeat = MeasureRepeats(current, nodePosition, available);
            if (TryTakeLongMatch(current, matchCount, bestRepeat, out final)) break;
            Expand(current, nodePosition, matchCount);
        }

        var start = output.Count;
        for (var index = final; index > 0; index = _nodes[index].Previous)
            output.Add(new LzmaDecision(_nodes[index].Kind, _nodes[index].Length, _nodes[index].Distance));
        output.Reverse(start, output.Count - start);
    }

    /// <summary>Measures the match at each of the node's four distances; returns the index of the longest.</summary>
    private int MeasureRepeats(int current, long nodePosition, int available)
    {
        ref var node = ref _nodes[current];
        Span<uint> repeats = [node.Repeat0, node.Repeat1, node.Repeat2, node.Repeat3];
        var best = 0;
        for (var index = 0; index < RepeatCount; index++)
        {
            _repeatLengths[index] = repeats[index] < nodePosition && available >= MatchLengthMin
                ? finder.MatchLength(nodePosition, repeats[index], available)
                : 0;
            if (_repeatLengths[index] > _repeatLengths[best]) best = index;
        }

        return best;
    }

    /// <summary>A match of the nice length or longer is taken without further search.</summary>
    private bool TryTakeLongMatch(int current, int matchCount, int bestRepeat, out int final)
    {
        final = 0;
        var repeatLength = _repeatLengths[bestRepeat];
        var mainLength = matchCount > 0 ? _lengths[matchCount - 1] : 0;
        if (repeatLength >= niceLength && repeatLength >= MatchLengthMin)
            final = Force(current, LzmaDecisionKind.Repeat, repeatLength, (uint)bestRepeat);
        else if (mainLength >= niceLength)
            final = Force(current, LzmaDecisionKind.Match, mainLength, _distances[matchCount - 1]);
        return final > 0;
    }

    private int Force(int current, LzmaDecisionKind kind, int length, uint distance)
    {
        var target = current + length;
        _nodes[target].Previous = current;
        _nodes[target].Kind = kind;
        _nodes[target].Length = length;
        _nodes[target].Distance = distance;
        return target;
    }

    /// <summary>Prices every step from node <paramref name="current" /> and improves the nodes they reach.</summary>
    private void Expand(int current, long nodePosition, int matchCount)
    {
        var node = _nodes[current];
        var positionState = (int)nodePosition & _positionMask;
        var buffer = finder.Buffer;
        var index = (int)(nodePosition - finder.BufferBase);
        var currentByte = buffer[index];
        var previousByte = nodePosition > 0 ? buffer[index - 1] : (byte)0;
        var hasRepeat0 = node.Repeat0 < nodePosition;
        var matchByte = hasRepeat0 ? buffer[index - (int)node.Repeat0 - 1] : (byte)0;

        Relax(current + 1, node.Price + prices.IsMatchPrice(node.State, positionState, 0)
                                      + prices.LiteralPrice(node.State, nodePosition, previousByte, matchByte,
                                          currentByte), current, LzmaDecisionKind.Literal, 1, 0);
        if (hasRepeat0 && matchByte == currentByte)
        {
            Relax(current + 1, node.Price + prices.ShortRepeatPrice(node.State, positionState), current,
                LzmaDecisionKind.ShortRepeat, 1, 0);
        }

        for (var repeat = 0; repeat < RepeatCount; repeat++)
        {
            var prefix = node.Price + prices.RepeatPrefixPrice(repeat, node.State, positionState);
            for (var length = MatchLengthMin; length <= _repeatLengths[repeat]; length++)
            {
                Relax(current + length, prefix + prices.RepeatLengthPrice(positionState, length - MatchLengthMin),
                    current,
                    LzmaDecisionKind.Repeat, length, (uint)repeat);
            }
        }

        var matchPrefix = node.Price + prices.MatchPrefixPrice(node.State, positionState);
        var matchLength = MatchLengthMin;
        for (var match = 0; match < matchCount; match++)
        {
            var distance = _distances[match];
            var distanceState = -1;
            var distancePrice = 0;
            for (; matchLength <= _lengths[match]; matchLength++)
            {
                var symbol = matchLength - MatchLengthMin;
                if (LengthToDistanceState(symbol) != distanceState)
                {
                    distanceState = LengthToDistanceState(symbol);
                    distancePrice = prices.DistancePrice(distance, symbol);
                }

                Relax(current + matchLength, matchPrefix + prices.LengthPrice(positionState, symbol) + distancePrice,
                    current,
                    LzmaDecisionKind.Match, matchLength, distance);
            }
        }
    }

    private void Relax(int index, int price, int previous, LzmaDecisionKind kind, int length, uint distance)
    {
        while (_last < index) _nodes[++_last].Price = Infinity;
        ref var target = ref _nodes[index];
        if (price >= target.Price) return;
        target.Price = price;
        target.Previous = previous;
        target.Kind = kind;
        target.Length = length;
        target.Distance = distance;
    }

    /// <summary>Works out the state and distances the cheapest path to <paramref name="current" /> leaves behind.</summary>
    private void ResolveNode(int current)
    {
        ref var node = ref _nodes[current];
        var from = _nodes[node.Previous];
        node.Repeat0 = from.Repeat0;
        node.Repeat1 = from.Repeat1;
        node.Repeat2 = from.Repeat2;
        node.Repeat3 = from.Repeat3;
        switch (node.Kind)
        {
            case LzmaDecisionKind.Literal:
                node.State = NextAfterLiteral(from.State);
                break;
            case LzmaDecisionKind.ShortRepeat:
                node.State = NextAfterShortRepeat(from.State);
                break;
            case LzmaDecisionKind.Match:
                node.State = NextAfterMatch(from.State);
                (node.Repeat0, node.Repeat1, node.Repeat2, node.Repeat3) =
                    (node.Distance, from.Repeat0, from.Repeat1, from.Repeat2);
                break;
            default:
                node.State = NextAfterRepeat(from.State);
                MoveRepeatToFront(ref node, (int)node.Distance);
                break;
        }
    }

    private static void MoveRepeatToFront(ref LzmaParseNode node, int repeatIndex)
    {
        if (repeatIndex == 1) (node.Repeat0, node.Repeat1) = (node.Repeat1, node.Repeat0);
        else if (repeatIndex == 2)
            (node.Repeat0, node.Repeat1, node.Repeat2) = (node.Repeat2, node.Repeat0, node.Repeat1);
        else if (repeatIndex == 3)
        {
            (node.Repeat0, node.Repeat1, node.Repeat2, node.Repeat3) =
                (node.Repeat3, node.Repeat0, node.Repeat1, node.Repeat2);
        }
    }
}
