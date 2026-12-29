// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Buffers.Binary;
using System.Text;

namespace FediaMorge.Translation.Helpers;

/// <summary>
///     Applies the character rules stored inside a SentencePiece model (its "precompiled charsmap"), so text reaches
///     the model in exactly the form it was trained on; for example, invisible direction marks become spaces.
/// </summary>
/// <remarks>The map is a double-array trie over UTF-8 bytes, followed by zero-terminated replacement strings.</remarks>
internal sealed class CharacterNormalizer
{
    private const int UnitSize = sizeof(uint);
    private const uint LabelMask = (1u << 31) | byte.MaxValue; // leaf flag and label
    private const uint ValueMask = (1u << 31) - 1;
    private const int LeafBit = 8;
    private const int OffsetShift = 10;
    private const uint OffsetExtensionBit = 1u << 9;
    private const int OffsetExtensionShift = 6;

    private readonly byte[] _replacements;
    private readonly uint[] _trie;

    /// <summary>Reads the map from a model file's normalizer section.</summary>
    public CharacterNormalizer(ReadOnlySpan<byte> characterMap)
    {
        var trieBytes = (int)BinaryPrimitives.ReadUInt32LittleEndian(characterMap);
        _trie = new uint[trieBytes / UnitSize];
        for (var index = 0; index < _trie.Length; index++)
            _trie[index] = BinaryPrimitives.ReadUInt32LittleEndian(characterMap[(UnitSize * (index + 1))..]);
        _replacements = characterMap[(UnitSize + trieBytes)..].ToArray();
    }

    /// <summary>Replaces the longest known sequence at every position; unknown characters are kept.</summary>
    public string Normalize(string text)
    {
        ReadOnlySpan<byte> input = Encoding.UTF8.GetBytes(text);
        using var output = new MemoryStream(input.Length);
        while (!input.IsEmpty)
        {
            var (length, replacementStart) = FindLongestMatch(input);
            if (length > 0)
                output.Write(ReplacementAt(replacementStart));
            else
            {
                Rune.DecodeFromUtf8(input, out _, out length);
                output.Write(input[..length]);
            }

            input = input[length..];
        }

        return Encoding.UTF8.GetString(output.GetBuffer(), 0, (int)output.Length);
    }

    private (int Length, int ReplacementStart) FindLongestMatch(ReadOnlySpan<byte> input)
    {
        var match = (Length: 0, ReplacementStart: 0);
        var position = OffsetOf(_trie[0]);
        for (var index = 0; index < input.Length; index++)
        {
            position ^= input[index];
            if (position >= _trie.Length) break;
            var unit = _trie[position];
            if ((unit & LabelMask) != input[index]) break;
            position ^= OffsetOf(unit);
            if (((unit >> LeafBit) & 1) == 1) match = (index + 1, (int)(_trie[position] & ValueMask));
        }

        return match;
    }

    private ReadOnlySpan<byte> ReplacementAt(int start)
    {
        var replacement = _replacements.AsSpan(start);
        return replacement[..replacement.IndexOf((byte)0)];
    }

    private static uint OffsetOf(uint unit)
    {
        return (unit >> OffsetShift) << (int)((unit & OffsetExtensionBit) >> OffsetExtensionShift);
    }
}
