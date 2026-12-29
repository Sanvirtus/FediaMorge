// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using static FediaMorge.Compression.Helpers.LzmaConstants;

namespace FediaMorge.Compression.Helpers;

/// <summary>
///     Probabilities of a match length (2–273): two choice bits pick the low, mid or high tree; the low and mid trees
///     exist once per position state.
/// </summary>
internal sealed class LzmaLengthModel
{
    public const int ChoiceIndex = 0;
    public const int Choice2Index = 1;
    public const int LowOffset = 2;
    public const int MidOffset = LowOffset + PositionStatesMax * LengthLowSymbols;
    public const int HighOffset = MidOffset + PositionStatesMax * LengthMidSymbols;
    private const int ModelSize = HighOffset + (1 << LengthHighBits);

    public ushort[] Probabilities { get; } = new ushort[ModelSize];

    public void Reset()
    {
        Array.Fill(Probabilities, ProbabilityInitial);
    }

    /// <summary>Decodes a length symbol (length − 2).</summary>
    public int Decode(RangeDecoder decoder, int positionState)
    {
        if (decoder.DecodeBit(Probabilities, ChoiceIndex) == 0)
            return decoder.DecodeTree(Probabilities, LowOffset + positionState * LengthLowSymbols, LengthLowBits);
        if (decoder.DecodeBit(Probabilities, Choice2Index) == 0)
        {
            return LengthLowSymbols + decoder.DecodeTree(Probabilities, MidOffset + positionState * LengthMidSymbols,
                LengthMidBits);
        }

        return LengthLowSymbols + LengthMidSymbols + decoder.DecodeTree(Probabilities, HighOffset, LengthHighBits);
    }

    /// <summary>Encodes a length symbol (length − 2).</summary>
    public void Encode(RangeEncoder encoder, int symbol, int positionState)
    {
        if (symbol < LengthLowSymbols)
        {
            encoder.EncodeBit(Probabilities, ChoiceIndex, 0);
            encoder.EncodeTree(Probabilities, LowOffset + positionState * LengthLowSymbols, LengthLowBits, symbol);
            return;
        }

        encoder.EncodeBit(Probabilities, ChoiceIndex, 1);
        if (symbol < LengthLowSymbols + LengthMidSymbols)
        {
            encoder.EncodeBit(Probabilities, Choice2Index, 0);
            encoder.EncodeTree(Probabilities, MidOffset + positionState * LengthMidSymbols, LengthMidBits,
                symbol - LengthLowSymbols);
            return;
        }

        encoder.EncodeBit(Probabilities, Choice2Index, 1);
        encoder.EncodeTree(Probabilities, HighOffset, LengthHighBits, symbol - LengthLowSymbols - LengthMidSymbols);
    }
}
