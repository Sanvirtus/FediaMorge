// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace FediaMorge.Translation.Helpers;

/// <summary>
///     SentencePiece unigram segmentation: normalize the text, then find the sequence of vocabulary pieces with the
///     highest total score using dynamic programming (Viterbi).
/// </summary>
internal sealed partial class SentencePieceTokenizer(SentencePieceModel model)
{
    /// <summary>The meta symbol SentencePiece uses for spaces ("▁", U+2581).</summary>
    public const char WordBoundary = '▁';

    // Unknown characters get a score far below any real piece so they are used only as a last resort.
    private const float UnknownPiecePenalty = 10f;

    /// <summary>Splits <paramref name="text" /> into pieces.</summary>
    public List<string> Encode(string text)
    {
        var normalized = Normalize(text);
        if (normalized.Length == 0) return [];

        var (_, bestStart) = RunViterbi(normalized);
        return Backtrack(normalized, bestStart);
    }

    /// <summary>Joins pieces back into text: "▁" becomes a space, runs of byte pieces ("&lt;0xE5&gt;") their character.</summary>
    public static string Decode(IEnumerable<string> pieces)
    {
        return BytePieces().Replace(string.Concat(pieces), DecodeBytes).Replace(WordBoundary, ' ').Trim();
    }

    private static string DecodeBytes(Match run)
    {
        return Encoding.UTF8.GetString(run.Groups[1].Captures
            .Select(digits => byte.Parse(digits.ValueSpan, NumberStyles.HexNumber)).ToArray());
    }

    private string Normalize(string text)
    {
        var normalized = model.Normalizer?.Normalize(text) ?? text.Normalize(NormalizationForm.FormKC);
        if (model.RemoveExtraWhitespaces) normalized = Whitespace().Replace(normalized, " ").Trim();
        if (normalized.Length == 0) return normalized;
        if (model.AddDummyPrefix) normalized = " " + normalized;
        return normalized.Replace(' ', WordBoundary);
    }

    /// <summary>
    ///     bestScore[end] = best total score of any segmentation of text[0..end);
    ///     bestStart[end] = where the last piece of that segmentation starts.
    /// </summary>
    private (float[] BestScore, int[] BestStart) RunViterbi(string text)
    {
        var bestScore = new float[text.Length + 1];
        var bestStart = new int[text.Length + 1];
        Array.Fill(bestScore, float.NegativeInfinity);
        bestScore[0] = 0;

        for (var start = 0; start < text.Length; start++)
        {
            if (float.IsNegativeInfinity(bestScore[start])) continue;
            var matchedAny = TryExtendWithPieces(text, start, bestScore, bestStart);
            if (!matchedAny) ExtendWithUnknown(text, start, bestScore, bestStart);
        }

        return (bestScore, bestStart);
    }

    private bool TryExtendWithPieces(string text, int start, float[] bestScore, int[] bestStart)
    {
        var matchedAny = false;
        var maximumLength = Math.Min(model.LongestPieceLength, text.Length - start);
        for (var length = 1; length <= maximumLength; length++)
        {
            if (!model.PieceScores.TryGetValue(text.Substring(start, length), out var score)) continue;
            matchedAny = true;
            Relax(start, start + length, bestScore[start] + score, bestScore, bestStart);
        }

        return matchedAny;
    }

    /// <summary>No piece starts here: consume one character (a full surrogate pair for emoji etc.) as unknown.</summary>
    private void ExtendWithUnknown(string text, int start, float[] bestScore, int[] bestStart)
    {
        var length = char.IsHighSurrogate(text[start]) && start + 1 < text.Length ? 2 : 1;
        Relax(start, start + length, bestScore[start] + model.LowestScore - UnknownPiecePenalty, bestScore, bestStart);
    }

    private static void Relax(int start, int end, float score, float[] bestScore, int[] bestStart)
    {
        if (score <= bestScore[end]) return;
        bestScore[end] = score;
        bestStart[end] = start;
    }

    private static List<string> Backtrack(string text, int[] bestStart)
    {
        var pieces = new List<string>();
        for (var end = text.Length; end > 0; end = bestStart[end]) pieces.Add(text[bestStart[end]..end]);
        pieces.Reverse();
        return pieces;
    }

    [GeneratedRegex("(?:<0x([0-9A-F]{2})>)+")]
    private static partial Regex BytePieces();

    [GeneratedRegex(@"\s+")]
    private static partial Regex Whitespace();
}
