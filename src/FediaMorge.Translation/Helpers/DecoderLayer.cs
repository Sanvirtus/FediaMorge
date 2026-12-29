// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Translation.Helpers;

/// <summary>
///     A Marian decoder layer (post-norm): self-attention over generated tokens, cross-attention over the encoder
///     output, then the feed-forward block — each followed by residual addition and layer normalization.
/// </summary>
internal sealed class DecoderLayer(
    MultiHeadAttention selfAttention,
    LayerNormalization selfAttentionNorm,
    MultiHeadAttention crossAttention,
    LayerNormalization crossAttentionNorm,
    FeedForwardNetwork feedForward,
    LayerNormalization finalNorm)
{
    /// <summary>Creates the cache for one sentence, precomputing encoder keys/values for cross-attention.</summary>
    public DecoderLayerCache CreateCache(float[] encoderOutput, int sourceLength, int maximumSteps, int modelDimension)
    {
        return new DecoderLayerCache(
            maximumSteps,
            modelDimension,
            crossAttention.ProjectKeys(encoderOutput, sourceLength),
            crossAttention.ProjectValues(encoderOutput, sourceLength),
            sourceLength);
    }

    /// <summary>Processes one new token (<paramref name="hidden" /> is a single row) in place.</summary>
    public void Step(float[] hidden, DecoderLayerCache cache)
    {
        // Causality is implicit: the cache only contains tokens up to and including this one.
        cache.Append(selfAttention.ProjectKeys(hidden, 1), selfAttention.ProjectValues(hidden, 1));
        VectorMath.AddInPlace(hidden,
            selfAttention.Forward(hidden, 1, cache.SelfKeys, cache.SelfValues, cache.StepCount));
        selfAttentionNorm.ApplyInPlace(hidden, 1);

        VectorMath.AddInPlace(hidden,
            crossAttention.Forward(hidden, 1, cache.CrossKeys, cache.CrossValues, cache.SourceLength));
        crossAttentionNorm.ApplyInPlace(hidden, 1);

        VectorMath.AddInPlace(hidden, feedForward.Forward(hidden, 1));
        finalNorm.ApplyInPlace(hidden, 1);
    }
}
