// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Translation.Helpers;

/// <summary>A Marian encoder layer (post-norm): x = LN(x + SelfAttention(x)); x = LN(x + FFN(x)).</summary>
internal sealed class EncoderLayer(
    MultiHeadAttention selfAttention,
    LayerNormalization selfAttentionNorm,
    FeedForwardNetwork feedForward,
    LayerNormalization finalNorm)
{
    /// <summary>Transforms <paramref name="hidden" /> (rowCount × d) in place.</summary>
    public void Forward(float[] hidden, int rowCount)
    {
        var keys = selfAttention.ProjectKeys(hidden, rowCount);
        var values = selfAttention.ProjectValues(hidden, rowCount);
        VectorMath.AddInPlace(hidden, selfAttention.Forward(hidden, rowCount, keys, values, rowCount));
        selfAttentionNorm.ApplyInPlace(hidden, rowCount);

        VectorMath.AddInPlace(hidden, feedForward.Forward(hidden, rowCount));
        finalNorm.ApplyInPlace(hidden, rowCount);
    }
}
