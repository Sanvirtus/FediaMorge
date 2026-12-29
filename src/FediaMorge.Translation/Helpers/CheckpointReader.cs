// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Translation.Helpers;

/// <summary>
///     Loads model weights from the checkpoint formats published on Hugging Face without any ML framework:
///     <c>model.safetensors</c>, zip-format <c>pytorch_model.bin</c> and the legacy pickle-stream
///     <c>pytorch_model.bin</c> used by the OPUS-MT models.
/// </summary>
internal static class CheckpointReader
{
    private const int MagicLength = 4;
    private const int ReadBufferSize = 1 << 20;

    /// <summary>Loads every tensor of the checkpoint at <paramref name="path" />.</summary>
    public static async Task<Dictionary<string, WeightTensor>> LoadAsync(string path,
        CancellationToken cancellationToken = default)
    {
        if (path.EndsWith(".safetensors", StringComparison.OrdinalIgnoreCase))
            return await SafetensorsLoader.LoadAsync(path, cancellationToken).ConfigureAwait(false);

        // The pickle formats are parsed sequentially, so a buffered synchronous stream on a worker thread is fastest.
        return await Task.Run(() =>
        {
            using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read, ReadBufferSize);
            var magic = new byte[MagicLength];
            stream.ReadExactly(magic);
            stream.Position = 0;
            return TorchCheckpointLoader.IsZipFormat(magic)
                ? TorchCheckpointLoader.LoadZip(stream)
                : TorchCheckpointLoader.LoadLegacy(stream);
        }, cancellationToken).ConfigureAwait(false);
    }
}
