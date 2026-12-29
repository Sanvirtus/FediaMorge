// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Translation.Helpers;

/// <summary>Generates output tokens one at a time, always picking the most likely next token.</summary>
internal static class GreedyDecoder
{
    private const int LengthMultiplier = 3;
    private const int LengthAllowance = 16;
    private const int MaximumIdenticalTokens = 8; // guards against degenerate "la la la la" loops

    /// <summary>Decodes target token ids (without the start and end tokens).</summary>
    public static List<int> Decode(MarianModel model, int[] sourceIds, CancellationToken cancellationToken)
    {
        var config = model.Config;
        var maximumSteps = Math.Min(config.MaxLength, sourceIds.Length * LengthMultiplier + LengthAllowance);
        var encoderOutput = model.Encode(sourceIds);
        var caches = model.StartDecoding(encoderOutput, sourceIds.Length, maximumSteps + 1);

        var output = new List<int>();
        var previousToken = config.DecoderStartTokenId;
        for (var step = 0; step < maximumSteps; step++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var logits = model.DecodeStep(previousToken, step, caches);

            // The padding token must never be generated (Marian's bad_words_ids).
            logits[config.PadTokenId] = float.NegativeInfinity;
            var nextToken = VectorMath.ArgMax(logits);
            if (nextToken == config.EndOfSentenceTokenId || IsRunaway(output, nextToken)) break;

            output.Add(nextToken);
            previousToken = nextToken;
        }

        return output;
    }

    private static bool IsRunaway(List<int> output, int nextToken)
    {
        return output.Count >= MaximumIdenticalTokens &&
               output.TakeLast(MaximumIdenticalTokens).All(token => token == nextToken);
    }
}
