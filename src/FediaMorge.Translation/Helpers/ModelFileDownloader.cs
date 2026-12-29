// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Net;

namespace FediaMorge.Translation.Helpers;

/// <summary>Downloads the files of one model into a staging folder, reporting overall progress.</summary>
internal sealed class ModelFileDownloader(HttpClient httpClient, string baseUrl, string stagingDirectory)
{
    private const int BufferSize = 1 << 16;
    private const double MetadataShare = 0.05; // the small files are a negligible part of the download

    /// <summary>
    ///     Smallest progress change worth reporting. Every report updates the window, and a report per received block
    ///     (thousands a minute) would freeze it.
    /// </summary>
    private const double ProgressStep = 0.005;

    /// <summary>Downloads every required file and the first available weights file.</summary>
    public async Task DownloadAsync(IReadOnlyList<string> requiredFiles, IReadOnlyList<string> weightFileCandidates,
        IProgress<double>? progress, CancellationToken cancellationToken)
    {
        Directory.CreateDirectory(stagingDirectory);
        foreach (var file in requiredFiles)
        {
            if (!await TryDownloadAsync(file, null, cancellationToken).ConfigureAwait(false))
            {
                throw new ConversionException(
                    $"No OPUS-MT model exists at {baseUrl} (missing {file}). Try translating through English.");
            }
        }

        progress?.Report(MetadataShare);
        foreach (var candidate in weightFileCandidates)
        {
            if (await TryDownloadAsync(candidate, progress, cancellationToken).ConfigureAwait(false))
                return;
        }

        throw new ConversionException("The model has no weights file that FediaMorge can read.");
    }

    /// <summary>
    ///     Returns false when the file does not exist, so callers can try alternatives. Hugging Face answers 401, not
    ///     404, for a model that does not exist.
    /// </summary>
    private async Task<bool> TryDownloadAsync(string fileName, IProgress<double>? progress,
        CancellationToken cancellationToken)
    {
        using var response = await httpClient
            .GetAsync(baseUrl + fileName, HttpCompletionOption.ResponseHeadersRead, cancellationToken)
            .ConfigureAwait(false);
        if (response.StatusCode is HttpStatusCode.NotFound or HttpStatusCode.Unauthorized) return false;
        response.EnsureSuccessStatusCode();

        var totalBytes = response.Content.Headers.ContentLength;
        var targetPath = Path.Combine(stagingDirectory, fileName);
        var source = await response.Content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false);
        await using var sourceScope = source.ConfigureAwait(false); // never resume on the caller's (UI) thread
        var target = new FileStream(targetPath, FileMode.Create, FileAccess.Write, FileShare.None, BufferSize, true);
        await using var targetScope = target.ConfigureAwait(false); // never resume on the caller's (UI) thread
        await CopyWithProgressAsync(source, target, totalBytes, progress, cancellationToken).ConfigureAwait(false);
        return true;
    }

    private static async Task CopyWithProgressAsync(Stream source, Stream target, long? totalBytes,
        IProgress<double>? progress, CancellationToken cancellationToken)
    {
        var buffer = new byte[BufferSize];
        long copiedBytes = 0;
        var reportedFraction = 0.0;
        int readBytes;
        while ((readBytes = await source.ReadAsync(buffer, cancellationToken).ConfigureAwait(false)) > 0)
        {
            await target.WriteAsync(buffer.AsMemory(0, readBytes), cancellationToken).ConfigureAwait(false);
            copiedBytes += readBytes;
            if (totalBytes is not > 0) continue;

            var fraction = (double)copiedBytes / totalBytes.Value;
            if (fraction - reportedFraction < ProgressStep && copiedBytes < totalBytes) continue;
            reportedFraction = fraction;
            progress?.Report(MetadataShare + fraction * (1 - MetadataShare));
        }
    }
}
