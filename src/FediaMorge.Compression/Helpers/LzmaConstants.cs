// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Compression.Helpers;

/// <summary>The fixed numbers of the LZMA format (from its published specification).</summary>
internal static class LzmaConstants
{
    /// <summary>Probabilities are 11-bit fractions of one.</summary>
    public const int ProbabilityBits = 11;

    public const int ProbabilityOne = 1 << ProbabilityBits;

    /// <summary>Every probability starts at one half.</summary>
    public const ushort ProbabilityInitial = ProbabilityOne / 2;

    /// <summary>How fast a probability adapts: it moves 1/32 of the way after each bit.</summary>
    public const int AdaptationShift = 5;

    /// <summary>The range coder renormalizes when its range drops below 2^24.</summary>
    public const uint RangeTop = 1u << 24;

    /// <summary>Bytes the range coder needs to start: a zero byte and the 32-bit code.</summary>
    public const int RangeCoderInitBytes = 5;

    /// <summary>Literal/match history states (0–6 after a literal, 7–11 after a match).</summary>
    public const int StateCount = 12;

    public const int FirstStateAfterMatch = 7;

    public const int PositionBitsMax = 4;

    public const int PositionStatesMax = 1 << PositionBitsMax;

    public const int RepeatCount = 4;

    public const int MatchLengthMin = 2;

    public const int MatchLengthMax = 273;

    /// <summary>Lengths 2–9 use the "low" tree, 10–17 the "mid" tree and 18–273 the "high" tree.</summary>
    public const int LengthLowBits = 3;

    public const int LengthMidBits = 3;

    public const int LengthHighBits = 8;

    public const int LengthLowSymbols = 1 << LengthLowBits;

    public const int LengthMidSymbols = 1 << LengthMidBits;

    public const int LengthSymbols = LengthLowSymbols + LengthMidSymbols + (1 << LengthHighBits);

    /// <summary>Distances are coded with one of four slot trees, chosen by the match length (2, 3, 4, 5+).</summary>
    public const int LengthToDistanceStates = 4;

    public const int DistanceSlotBits = 6;

    public const int DistanceSlots = 1 << DistanceSlotBits;

    /// <summary>Slots 0–3 are the distance itself; from slot 14 on the low four bits use the "align" tree.</summary>
    public const int StartDistanceModel = 4;

    public const int EndDistanceModel = 14;

    public const int FullDistances = 1 << (EndDistanceModel / 2);

    public const int AlignBits = 4;

    public const int AlignSize = 1 << AlignBits;

    public const int AlignMask = AlignSize - 1;

    /// <summary>Each literal coder holds 0x300 probabilities (a plain tree and two "matched" trees).</summary>
    public const int LiteralCoderSize = 0x300;

    public const int ByteSymbols = 0x100;

    public const int BitsPerByte = 8;

    /// <summary>Literal context bits (lc), literal position bits (lp) and position bits (pb) used when writing.</summary>
    public const int DefaultLiteralContextBits = 3;

    public const int DefaultLiteralPositionBits = 0;

    public const int DefaultPositionBits = 2;

    /// <summary>lc + lp must not exceed 4 in LZMA2.</summary>
    public const int LiteralBitsMax = 4;

    /// <summary>The properties byte packs lc, lp and pb as lc + 9 · (lp + 5 · pb).</summary>
    public const int PropertiesLiteralContextFactor = 9;

    public const int PropertiesPositionFactor = 5;

    /// <summary>A distance of 0xFFFFFFFF marks the end of an LZMA stream.</summary>
    public const uint EndMarkerDistance = uint.MaxValue;

    /// <summary>The next state after a literal, given the current state.</summary>
    public static int NextAfterLiteral(int state)
    {
        return state < 4 ? 0 : state < 10 ? state - 3 : state - 6;
    }

    public static int NextAfterMatch(int state)
    {
        return state < FirstStateAfterMatch ? 7 : 10;
    }

    public static int NextAfterRepeat(int state)
    {
        return state < FirstStateAfterMatch ? 8 : 11;
    }

    public static int NextAfterShortRepeat(int state)
    {
        return state < FirstStateAfterMatch ? 9 : 11;
    }

    /// <summary>The distance slot tree to use for a zero-based length (length − 2).</summary>
    public static int LengthToDistanceState(int lengthSymbol)
    {
        return Math.Min(lengthSymbol, LengthToDistanceStates - 1);
    }
}
