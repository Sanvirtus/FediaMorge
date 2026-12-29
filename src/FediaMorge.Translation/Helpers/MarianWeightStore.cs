// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Translation.Helpers;

/// <summary>
///     Looks up Marian weights by their Hugging Face names, tolerating checkpoints saved with or without the
///     "model." prefix.
/// </summary>
internal sealed class MarianWeightStore(Dictionary<string, WeightTensor> tensors)
{
    private const string ModelPrefix = "model.";

    /// <summary>Returns a required tensor.</summary>
    public WeightTensor Required(string name)
    {
        return Optional(name) ??
               throw new InvalidDataException($"The translation model is missing the weight '{name}'.");
    }

    /// <summary>Returns a tensor, or null when absent.</summary>
    public WeightTensor? Optional(string name)
    {
        if (tensors.TryGetValue(name, out var tensor)) return tensor;
        if (tensors.TryGetValue(ModelPrefix + name, out tensor)) return tensor;
        return name.StartsWith(ModelPrefix, StringComparison.Ordinal) &&
               tensors.TryGetValue(name[ModelPrefix.Length..], out tensor)
            ? tensor
            : null;
    }

    /// <summary>A linear layer from "&lt;prefix&gt;.weight" and "&lt;prefix&gt;.bias".</summary>
    public LinearLayer Linear(string prefix)
    {
        return new LinearLayer(Required(prefix + ".weight"), Optional(prefix + ".bias"));
    }

    /// <summary>A layer norm from "&lt;prefix&gt;.weight" and "&lt;prefix&gt;.bias".</summary>
    public LayerNormalization Norm(string prefix)
    {
        return new LayerNormalization(Required(prefix + ".weight"), Required(prefix + ".bias"));
    }

    /// <summary>An attention block from "&lt;prefix&gt;.{q,k,v,out}_proj".</summary>
    public MultiHeadAttention Attention(string prefix, int headCount)
    {
        return new MultiHeadAttention(Linear(prefix + ".q_proj"), Linear(prefix + ".k_proj"),
            Linear(prefix + ".v_proj"),
            Linear(prefix + ".out_proj"), headCount);
    }

    /// <summary>A feed-forward block from "&lt;prefix&gt;.fc1" and "&lt;prefix&gt;.fc2".</summary>
    public FeedForwardNetwork FeedForward(string prefix, string activationFunction)
    {
        return new FeedForwardNetwork(Linear(prefix + ".fc1"), Linear(prefix + ".fc2"), activationFunction);
    }
}
