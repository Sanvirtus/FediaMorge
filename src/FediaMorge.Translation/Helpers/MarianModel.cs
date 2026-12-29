// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Translation.Helpers;

/// <summary>
///     A MarianMT encoder–decoder transformer evaluated in plain C#: embeddings + sinusoidal positions, a stack of
///     post-norm encoder layers, and an incremental decoder whose output is projected onto the shared embedding matrix.
/// </summary>
internal sealed class MarianModel
{
    private readonly DecoderLayer[] _decoderLayers;
    private readonly WeightTensor _decoderPositions;
    private readonly float _embeddingScale;
    private readonly WeightTensor _embeddings;
    private readonly EncoderLayer[] _encoderLayers;
    private readonly WeightTensor _encoderPositions;
    private readonly LinearLayer _outputProjection;

    private MarianModel(MarianConfig config, MarianWeightStore weights)
    {
        Config = config;
        var dimension = config.ModelDimension;
        _embeddings = weights.Required("model.shared.weight");
        _encoderPositions = weights.Optional("model.encoder.embed_positions.weight") ??
                            SinusoidalPositions.Create(config.MaxPositions, dimension);
        _decoderPositions = weights.Optional("model.decoder.embed_positions.weight") ?? _encoderPositions;
        _embeddingScale = config.ScaleEmbedding ? MathF.Sqrt(dimension) : 1f;

        _encoderLayers = Enumerable.Range(0, config.EncoderLayers).Select(layer => CreateEncoderLayer(weights, layer))
            .ToArray();
        _decoderLayers = Enumerable.Range(0, config.DecoderLayers).Select(layer => CreateDecoderLayer(weights, layer))
            .ToArray();

        // The output projection is tied to the input embeddings; final_logits_bias is a per-token bias. Some checkpoints
        // (Greek → English) also carry an untrained lm_head, which must be ignored when the embeddings are shared.
        var outputWeights = config.ShareEmbeddings
            ? _embeddings
            : weights.Optional("lm_head.weight") ?? _embeddings;
        _outputProjection = new LinearLayer(outputWeights, weights.Optional("final_logits_bias"));
    }

    public MarianConfig Config { get; }

    /// <summary>Vocabulary size (number of logits per step).</summary>
    public int VocabularySize => _outputProjection.OutputFeatures;

    /// <summary>Loads config.json and the checkpoint from a model folder.</summary>
    public static async Task<MarianModel> LoadAsync(string modelDirectory, string checkpointPath,
        CancellationToken cancellationToken)
    {
        var config = await MarianConfig.LoadAsync(modelDirectory, cancellationToken).ConfigureAwait(false);
        var tensors = await CheckpointReader.LoadAsync(checkpointPath, cancellationToken).ConfigureAwait(false);
        return new MarianModel(config, new MarianWeightStore(tensors));
    }

    /// <summary>Runs the encoder over the source token ids.</summary>
    public float[] Encode(int[] tokenIds)
    {
        var hidden = Embed(tokenIds, 0, _encoderPositions);
        foreach (var layer in _encoderLayers) layer.Forward(hidden, tokenIds.Length);
        return hidden;
    }

    /// <summary>Prepares per-layer caches for decoding a sentence.</summary>
    public DecoderLayerCache[] StartDecoding(float[] encoderOutput, int sourceLength, int maximumSteps)
    {
        return _decoderLayers
            .Select(layer => layer.CreateCache(encoderOutput, sourceLength, maximumSteps, Config.ModelDimension))
            .ToArray();
    }

    /// <summary>Feeds one token at <paramref name="position" /> and returns the logits for the next token.</summary>
    public float[] DecodeStep(int tokenId, int position, DecoderLayerCache[] caches)
    {
        var hidden = Embed([tokenId], position, _decoderPositions);
        for (var layer = 0; layer < _decoderLayers.Length; layer++) _decoderLayers[layer].Step(hidden, caches[layer]);
        return _outputProjection.Forward(hidden, 1);
    }

    /// <summary>embedding[id] · √d + position[firstPosition + row] for every token.</summary>
    private float[] Embed(int[] tokenIds, int firstPosition, WeightTensor positions)
    {
        var dimension = Config.ModelDimension;
        var hidden = new float[tokenIds.Length * dimension];
        for (var row = 0; row < tokenIds.Length; row++)
        {
            var target = hidden.AsSpan(row * dimension, dimension);
            var embedding = _embeddings.Values.Slice(tokenIds[row] * dimension, dimension);
            var position = positions.Values.Slice(Math.Min(firstPosition + row, positions.Shape[0] - 1) * dimension,
                dimension);
            for (var feature = 0; feature < dimension; feature++)
                target[feature] = embedding[feature] * _embeddingScale + position[feature];
        }

        return hidden;
    }

    private EncoderLayer CreateEncoderLayer(MarianWeightStore weights, int layer)
    {
        var prefix = $"model.encoder.layers.{layer}";
        return new EncoderLayer(
            weights.Attention(prefix + ".self_attn", Config.EncoderAttentionHeads),
            weights.Norm(prefix + ".self_attn_layer_norm"),
            weights.FeedForward(prefix, Config.ActivationFunction),
            weights.Norm(prefix + ".final_layer_norm"));
    }

    private DecoderLayer CreateDecoderLayer(MarianWeightStore weights, int layer)
    {
        var prefix = $"model.decoder.layers.{layer}";
        return new DecoderLayer(
            weights.Attention(prefix + ".self_attn", Config.DecoderAttentionHeads),
            weights.Norm(prefix + ".self_attn_layer_norm"),
            weights.Attention(prefix + ".encoder_attn", Config.DecoderAttentionHeads),
            weights.Norm(prefix + ".encoder_attn_layer_norm"),
            weights.FeedForward(prefix, Config.ActivationFunction),
            weights.Norm(prefix + ".final_layer_norm"));
    }
}
