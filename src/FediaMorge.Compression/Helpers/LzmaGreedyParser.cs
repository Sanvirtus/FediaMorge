// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using static FediaMorge.Compression.Helpers.LzmaConstants;

namespace FediaMorge.Compression.Helpers;

/// <summary>
///     The fast parser: at each position takes the longest match (or a repeat almost as long, which is cheaper to code),
///     otherwise a literal. One decision per call.
/// </summary>
internal sealed class LzmaGreedyParser(LzmaMatchFinder finder) : ILzmaParser
{
    /// <summary>Two-byte matches further away than this cost more than two literals.</summary>
    private const uint ShortMatchDistanceLimit = 1 << 7;

    private readonly uint[] _distances = new uint[MatchLengthMax + 1];

    private readonly int[] _lengths = new int[MatchLengthMax + 1];

    /// <inheritdoc />
    public void Parse(long position, int state, ReadOnlySpan<uint> repeats, List<LzmaDecision> output)
    {
        var available = (int)Math.Min(MatchLengthMax, finder.End - position);
        var count = finder.FindMatches(position, available, _lengths, _distances);
        var mainLength = count > 0 ? _lengths[count - 1] : 0;
        var mainDistance = count > 0 ? _distances[count - 1] : 0;

        var bestRepeat = 0;
        var bestRepeatLength = 0;
        for (var index = 0; index < RepeatCount && available >= MatchLengthMin; index++)
        {
            if (repeats[index] >= position) continue;
            var length = finder.MatchLength(position, repeats[index], available);
            if (length <= bestRepeatLength) continue;
            bestRepeatLength = length;
            bestRepeat = index;
        }

        if (bestRepeatLength >= MatchLengthMin && bestRepeatLength + 1 >= mainLength)
            output.Add(new LzmaDecision(LzmaDecisionKind.Repeat, bestRepeatLength, (uint)bestRepeat));
        else if (mainLength > MatchLengthMin ||
                 (mainLength == MatchLengthMin && mainDistance < ShortMatchDistanceLimit))
            output.Add(new LzmaDecision(LzmaDecisionKind.Match, mainLength, mainDistance));
        else if (repeats[0] < position && finder.MatchLength(position, repeats[0], 1) == 1)
            output.Add(new LzmaDecision(LzmaDecisionKind.ShortRepeat, 1, 0));
        else
            output.Add(new LzmaDecision(LzmaDecisionKind.Literal, 1, 0));
    }
}
