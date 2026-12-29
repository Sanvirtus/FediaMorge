// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using static FediaMorge.Compression.Helpers.LzmaConstants;

namespace FediaMorge.Compression.Helpers;

/// <summary>The literal context bits (lc), literal position bits (lp) and position bits (pb) of an LZMA stream.</summary>
internal readonly record struct LzmaProperties(int LiteralContextBits, int LiteralPositionBits, int PositionBits)
{
    private const int LiteralContextBitsMax = 8;

    private const int PropertiesLimit =
        PropertiesLiteralContextFactor * PropertiesPositionFactor * PropertiesPositionFactor;

    /// <summary>What Fedia Morge writes: lc = 3, lp = 0, pb = 2 (the usual LZMA defaults).</summary>
    public static LzmaProperties Default { get; } =
        new(DefaultLiteralContextBits, DefaultLiteralPositionBits, DefaultPositionBits);

    /// <summary>Unpacks the properties byte (lc + 9 · (lp + 5 · pb)).</summary>
    public static LzmaProperties Parse(byte value)
    {
        if (value >= PropertiesLimit) throw new InvalidDataException("The LZMA properties are invalid.");
        var literalContextBits = value % PropertiesLiteralContextFactor;
        var rest = value / PropertiesLiteralContextFactor;
        var properties = new LzmaProperties(literalContextBits, rest % PropertiesPositionFactor,
            rest / PropertiesPositionFactor);
        if (properties.PositionBits > PositionBitsMax || literalContextBits > LiteralContextBitsMax)
            throw new InvalidDataException("The LZMA properties are invalid.");
        return properties;
    }

    public byte ToByte()
    {
        return (byte)((PositionBits * PropertiesPositionFactor + LiteralPositionBits) * PropertiesLiteralContextFactor +
                      LiteralContextBits);
    }
}
