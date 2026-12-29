// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Imaging.Helpers;

/// <summary>Greedy LZ77 over pixels for VP8L (hash matches plus the "left" and "above" shortcuts).</summary>
internal sealed class WebpBackwardReferences
{
    private const int HashBits = 16;
    private const int MinMatchLength = 3;
    private const int DirectPrefixValueCount = 4;
    private const int NoPosition = -1;

    // Multiplicative hashing constants (golden-ratio / MurmurHash3 style) that spread pixel values well.
    private const uint FirstPixelHashMultiplier = 0x9E3779B1;
    private const uint SecondPixelHashMultiplier = 0x85EBCA77;
    private readonly int[] _lastPositionByHash = new int[1 << HashBits];

    private readonly uint[] _pixels;
    private readonly int _width;

    private WebpBackwardReferences(uint[] pixels, int width)
    {
        _pixels = pixels;
        _width = width;
        Array.Fill(_lastPositionByHash, NoPosition);
    }

    /// <summary>Tokenizes <paramref name="pixels" /> into literals and backward references.</summary>
    public static List<WebpToken> Find(uint[] pixels, int width)
    {
        return new WebpBackwardReferences(pixels, width).Tokenize();
    }

    /// <summary>
    ///     Maps a length/distance value (≥ 1) to its prefix symbol plus extra bits: values 1–4 map directly;
    ///     larger values use the two highest bits of (value − 1) as the symbol and the remaining bits as extra bits.
    /// </summary>
    public static int PrefixEncode(int value, out int extraBitCount, out int extraBitsValue)
    {
        var zeroBased = value - 1;
        if (zeroBased < DirectPrefixValueCount)
        {
            extraBitCount = 0;
            extraBitsValue = 0;
            return zeroBased;
        }

        var highestBitPosition = 31 - int.LeadingZeroCount(zeroBased);
        var secondHighestBit = (zeroBased >> (highestBitPosition - 1)) & 1;
        extraBitCount = highestBitPosition - 1;
        extraBitsValue = zeroBased & ((1 << extraBitCount) - 1);
        return 2 * highestBitPosition + secondHighestBit;
    }

    private List<WebpToken> Tokenize()
    {
        var tokens = new List<WebpToken>(_pixels.Length / 2);
        var position = 0;
        while (position < _pixels.Length)
        {
            var (matchLength, matchDistance) = position + 1 < _pixels.Length ? FindBestMatch(position) : (0, 0);
            if (matchLength >= MinMatchLength)
            {
                tokens.Add(new WebpToken(true, 0, matchLength, ToDistanceCode(matchDistance)));
                for (var offset = 0; offset < matchLength; offset++) RememberPosition(position + offset);
                position += matchLength;
                continue;
            }

            tokens.Add(WebpToken.Literal(_pixels[position]));
            RememberPosition(position);
            position++;
        }

        return tokens;
    }

    /// <summary>Tries the left neighbour, the pixel above and the last position with the same hash.</summary>
    private (int Length, int Distance) FindBestMatch(int position)
    {
        int bestLength = 0, bestDistance = 0;
        Span<int> candidates = [position - 1, position - _width, _lastPositionByHash[Hash(position)]];
        foreach (var candidate in candidates)
        {
            if (candidate < 0 || candidate >= position || position - candidate > WebpFormat.MaxMatchDistance) continue;
            var length = MatchLength(candidate, position);
            if (length > bestLength)
            {
                bestLength = length;
                bestDistance = position - candidate;
            }
        }

        return (bestLength, bestDistance);
    }

    private int MatchLength(int candidate, int position)
    {
        var maximum = Math.Min(WebpFormat.MaxMatchLength, _pixels.Length - position);
        var length = 0;
        while (length < maximum && _pixels[candidate + length] == _pixels[position + length]) length++;
        return length;
    }

    private void RememberPosition(int position)
    {
        if (position + 1 < _pixels.Length) _lastPositionByHash[Hash(position)] = position;
    }

    /// <summary>Hash of two consecutive pixels; the top <see cref="HashBits" /> bits of the product are the best mixed.</summary>
    private int Hash(int position)
    {
        return (int)(((_pixels[position] * FirstPixelHashMultiplier) ^
                      (_pixels[position + 1] * SecondPixelHashMultiplier)) >> (32 - HashBits));
    }

    /// <summary>Uses the short plane codes for "above" and "left"; other distances are offset by 120.</summary>
    private int ToDistanceCode(int distance)
    {
        return distance == _width ? WebpFormat.AbovePlaneCode
            : distance == 1 ? WebpFormat.LeftPlaneCode
            : distance + WebpFormat.PlaneCodeCount;
    }
}
