// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using static FediaMorge.Compression.Helpers.LzmaConstants;

namespace FediaMorge.Compression.Helpers;

/// <summary>
///     Every adaptive probability of an LZMA coder. The encoder and the decoder keep identical copies, which is what
///     lets the decoder follow the encoder's decisions.
/// </summary>
internal sealed class LzmaProbabilities
{
    /// <summary>Literal or match, per state and position state.</summary>
    public ushort[] IsMatch { get; } = new ushort[StateCount << PositionBitsMax];

    /// <summary>New distance or a repeated one, per state.</summary>
    public ushort[] IsRepeat { get; } = new ushort[StateCount];

    /// <summary>Repeat of the latest distance (0) or an older one (1), per state.</summary>
    public ushort[] IsRepeatG0 { get; } = new ushort[StateCount];

    /// <summary>Second-latest distance (0) or older (1).</summary>
    public ushort[] IsRepeatG1 { get; } = new ushort[StateCount];

    /// <summary>Third-latest distance (0) or the fourth (1).</summary>
    public ushort[] IsRepeatG2 { get; } = new ushort[StateCount];

    /// <summary>A one-byte "short repeat" (0) or a longer repeat of the latest distance (1).</summary>
    public ushort[] IsRepeat0Long { get; } = new ushort[StateCount << PositionBitsMax];

    /// <summary>The distance slot trees, one per length state.</summary>
    public ushort[] DistanceSlot { get; } = new ushort[LengthToDistanceStates << DistanceSlotBits];

    /// <summary>The reverse trees for the low bits of distances below 128 (slots 4–13), indexed as in the specification.</summary>
    public ushort[] DistanceSpecial { get; } = new ushort[1 + FullDistances - EndDistanceModel];

    /// <summary>The reverse tree for the four lowest bits of large distances.</summary>
    public ushort[] Align { get; } = new ushort[AlignSize];

    public ushort[] Literal { get; private set; } = [];

    public LzmaLengthModel Length { get; } = new();

    public LzmaLengthModel RepeatLength { get; } = new();

    /// <summary>Sets every probability to one half; <paramref name="literalBits" /> = lc + lp sizes the literal coders.</summary>
    public void Reset(int literalBits)
    {
        var literalSize = LiteralCoderSize << literalBits;
        if (Literal.Length != literalSize) Literal = new ushort[literalSize];
        foreach (var probabilities in new[]
                 {
                     IsMatch, IsRepeat, IsRepeatG0, IsRepeatG1, IsRepeatG2, IsRepeat0Long, DistanceSlot,
                     DistanceSpecial, Align, Literal
                 })
            Array.Fill(probabilities, ProbabilityInitial);
        Length.Reset();
        RepeatLength.Reset();
    }
}
