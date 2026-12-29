// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Imaging.Helpers;

/// <summary>Bitstream constants of WebP lossless (VP8L), RFC 9649.</summary>
internal static class WebpFormat
{
    /// <summary>First byte of every VP8L bitstream.</summary>
    public const uint Signature = 0x2F;

    /// <summary>Bits used for width − 1 and height − 1 in the header.</summary>
    public const int DimensionBits = 14;

    /// <summary>Largest width/height representable with 14 bits.</summary>
    public const int MaxDimension = 1 << DimensionBits;

    /// <summary>Bits of the version field (always 0).</summary>
    public const int VersionBits = 3;

    /// <summary>Bits identifying a transform type.</summary>
    public const int TransformTypeBits = 2;

    /// <summary>Transform type: spatial predictor.</summary>
    public const uint PredictorTransform = 0;

    /// <summary>Transform type: subtract green from red and blue.</summary>
    public const uint SubtractGreenTransform = 2;

    /// <summary>Bits storing the predictor block size exponent minus 2.</summary>
    public const int BlockSizeBits = 3;

    /// <summary>The block size exponent is stored with this offset.</summary>
    public const int BlockSizeBitsOffset = 2;

    /// <summary>Number of LZ77 length prefix symbols appended to the green alphabet.</summary>
    public const int LengthPrefixCodeCount = 24;

    /// <summary>Number of LZ77 distance prefix symbols.</summary>
    public const int DistancePrefixCodeCount = 40;

    /// <summary>Distance codes 1..120 address a 2-D neighbourhood; larger codes are linear distance + 120.</summary>
    public const int PlaneCodeCount = 120;

    /// <summary>Plane code for "the pixel directly above".</summary>
    public const int AbovePlaneCode = 1;

    /// <summary>Plane code for "the pixel directly to the left".</summary>
    public const int LeftPlaneCode = 2;

    /// <summary>Longest LZ77 match the length prefix codes can express.</summary>
    public const int MaxMatchLength = 4096;

    /// <summary>Largest linear distance the 40 distance prefix codes can express (after the 120 offset).</summary>
    public const int MaxMatchDistance = (1 << 20) - PlaneCodeCount;

    /// <summary>Size of a prefix-code alphabet for one color channel.</summary>
    public const int ChannelAlphabetSize = 256;

    /// <summary>Size of the code-length code alphabet (lengths 0–15 plus repeat codes 16–18).</summary>
    public const int CodeLengthAlphabetSize = 19;

    /// <summary>Code-length codes are limited to 7 bits (stored in 3-bit fields).</summary>
    public const int MaxCodeLengthCodeLength = 7;

    /// <summary>Bits of each stored code-length-code length.</summary>
    public const int CodeLengthCodeLengthBits = 3;

    /// <summary>The number of stored code-length-code lengths is written as count − 4 in 4 bits.</summary>
    public const int MinCodeLengthCodeCount = 4;

    /// <summary>Bits of the code-length-code count field.</summary>
    public const int CodeLengthCodeCountBits = 4;

    /// <summary>Repeat code: 3–10 zero lengths (3 extra bits).</summary>
    public const int RepeatShortZeroRunCode = 17;

    /// <summary>Repeat code: 11–138 zero lengths (7 extra bits).</summary>
    public const int RepeatLongZeroRunCode = 18;

    /// <summary>Header bytes before the VP8L data: "RIFF", size, "WEBP", "VP8L", chunk size.</summary>
    public const int RiffHeaderSize = 20;

    /// <summary>The order in which code-length-code lengths are stored.</summary>
    public static readonly int[] CodeLengthCodeOrder =
        [17, 18, 0, 1, 2, 3, 4, 5, 16, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15];
}
