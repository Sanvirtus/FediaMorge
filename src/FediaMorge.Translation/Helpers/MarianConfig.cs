// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Text.Json;

namespace FediaMorge.Translation.Helpers;

/// <summary>Hyper-parameters of a MarianMT model, read from its Hugging Face config.json.</summary>
internal sealed record MarianConfig
{
    private const int DefaultMaxLength = 512;

    public int ModelDimension { get; init; } = 512;

    public int EncoderLayers { get; init; } = 6;

    public int DecoderLayers { get; init; } = 6;

    public int EncoderAttentionHeads { get; init; } = 8;

    public int DecoderAttentionHeads { get; init; } = 8;

    public string ActivationFunction { get; init; } = "swish";

    public int PadTokenId { get; init; }

    public int EndOfSentenceTokenId { get; init; }

    public int DecoderStartTokenId { get; init; }

    public int MaxPositions { get; init; } = DefaultMaxLength;

    public int MaxLength { get; init; } = DefaultMaxLength;

    /// <summary>Multiply embeddings by √d_model (true for Marian).</summary>
    public bool ScaleEmbedding { get; init; } = true;

    /// <summary>One embedding table serves the encoder, the decoder and the output layer (true for OPUS-MT).</summary>
    public bool ShareEmbeddings { get; init; } = true;

    /// <summary>Reads config.json from a model folder.</summary>
    public static async Task<MarianConfig> LoadAsync(string modelDirectory, CancellationToken cancellationToken)
    {
        var stream = File.OpenRead(Path.Combine(modelDirectory, "config.json"));
        await using var streamScope = stream.ConfigureAwait(false); // never resume on the caller's (UI) thread
        using var json = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken)
            .ConfigureAwait(false);
        var root = json.RootElement;
        var defaults = new MarianConfig();
        var padTokenId = ReadInt(root, "pad_token_id", defaults.PadTokenId);

        return new MarianConfig
        {
            ModelDimension = ReadInt(root, "d_model", defaults.ModelDimension),
            EncoderLayers = ReadInt(root, "encoder_layers", defaults.EncoderLayers),
            DecoderLayers = ReadInt(root, "decoder_layers", defaults.DecoderLayers),
            EncoderAttentionHeads = ReadInt(root, "encoder_attention_heads", defaults.EncoderAttentionHeads),
            DecoderAttentionHeads = ReadInt(root, "decoder_attention_heads", defaults.DecoderAttentionHeads),
            ActivationFunction = root.TryGetProperty("activation_function", out var activation)
                ? activation.GetString() ?? "swish"
                : "swish",
            PadTokenId = padTokenId,
            EndOfSentenceTokenId = ReadInt(root, "eos_token_id", defaults.EndOfSentenceTokenId),
            DecoderStartTokenId = ReadInt(root, "decoder_start_token_id", padTokenId),
            MaxPositions = ReadInt(root, "max_position_embeddings", defaults.MaxPositions),
            MaxLength = ReadInt(root, "max_length", defaults.MaxLength),
            ScaleEmbedding = ReadFlag(root, "scale_embedding"),
            ShareEmbeddings = ReadFlag(root, "share_encoder_decoder_embeddings")
        };
    }

    /// <summary>True unless the setting is explicitly false.</summary>
    private static bool ReadFlag(JsonElement root, string name)
    {
        return !root.TryGetProperty(name, out var value) || value.ValueKind != JsonValueKind.False;
    }

    private static int ReadInt(JsonElement root, string name, int fallback)
    {
        return root.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.Number
            ? value.GetInt32()
            : fallback;
    }
}
