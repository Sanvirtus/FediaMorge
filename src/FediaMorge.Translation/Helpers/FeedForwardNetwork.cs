// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Translation.Helpers;

/// <summary>The position-wise feed-forward block: second(activation(first(x))).</summary>
internal sealed class FeedForwardNetwork(LinearLayer expand, LinearLayer contract, string activationFunction)
{
    /// <summary>Applies the block to every row.</summary>
    public float[] Forward(float[] input, int rowCount)
    {
        var hidden = expand.Forward(input, rowCount);
        VectorMath.ActivateInPlace(hidden, activationFunction);
        return contract.Forward(hidden, rowCount);
    }
}
