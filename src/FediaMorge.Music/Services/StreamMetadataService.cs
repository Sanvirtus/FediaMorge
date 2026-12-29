// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Globalization;
using FediaMorge.Music.Helpers.Streaming;

namespace FediaMorge.Music.Services;

/// <summary>
///     Reads Icecast/Shoutcast "now playing" titles. The player decodes the stream itself; this service opens a
///     second, metadata-enabled connection (request header "Icy-MetaData: 1") and reads only the metadata blocks,
///     discarding the audio between them.
/// </summary>
public sealed class StreamMetadataService(HttpClient httpClient) : IStreamMetadataService
{
    private const string MetadataRequestHeader = "Icy-MetaData";
    private const string MetadataIntervalHeader = "icy-metaint";
    private const string StationNameHeader = "icy-name";
    private const string GenreHeader = "icy-genre";
    private const string BitrateHeader = "icy-br";
    private const int MaximumMetadataInterval = 1024 * 1024; // sanity limit; real servers use 8–64 KB

    /// <inheritdoc />
    public async Task WatchAsync(Uri streamAddress, IProgress<StreamMetadata> progress,
        CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, streamAddress);
        request.Headers.TryAddWithoutValidation(MetadataRequestHeader, "1");
        using var response = await httpClient
            .SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken).ConfigureAwait(false);
        response.EnsureSuccessStatusCode();

        var station = new StreamMetadata
        {
            StationName = ReadHeader(response, StationNameHeader),
            Genre = ReadHeader(response, GenreHeader),
            BitrateKilobits = int.TryParse(ReadHeader(response, BitrateHeader)?.Split(',')[0], NumberStyles.None,
                CultureInfo.InvariantCulture, out var bitrate)
                ? bitrate
                : null
        };
        progress.Report(station);

        var hasInterval = int.TryParse(ReadHeader(response, MetadataIntervalHeader), NumberStyles.None,
            CultureInfo.InvariantCulture, out var interval);
        if (!hasInterval || interval <= 0 || interval > MaximumMetadataInterval) return; // the station sends no titles

        var stream = await response.Content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false);
        await using var streamScope = stream.ConfigureAwait(false);
        await ReadTitlesAsync(stream, interval, station, progress, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    ///     Alternates between skipping <paramref name="interval" /> audio bytes and reading one metadata block.
    /// </summary>
    private static async Task ReadTitlesAsync(Stream stream, int interval, StreamMetadata station,
        IProgress<StreamMetadata> progress, CancellationToken cancellationToken)
    {
        var audioBuffer = new byte[interval];
        var lengthByte = new byte[1];
        string? lastTitle = null;
        while (!cancellationToken.IsCancellationRequested)
        {
            await stream.ReadExactlyAsync(audioBuffer, cancellationToken).ConfigureAwait(false);
            await stream.ReadExactlyAsync(lengthByte, cancellationToken).ConfigureAwait(false);
            var blockLength = lengthByte[0] * IcyMetadataParser.LengthUnit;
            if (blockLength == 0) continue; // the title has not changed

            var block = new byte[blockLength];
            await stream.ReadExactlyAsync(block, cancellationToken).ConfigureAwait(false);
            var title = IcyMetadataParser.ReadStreamTitle(block);
            if (title is null || title == lastTitle) continue;

            lastTitle = title;
            progress.Report(station with { NowPlaying = title });
        }
    }

    private static string? ReadHeader(HttpResponseMessage response, string name)
    {
        var values = response.Headers.TryGetValues(name, out var headerValues) ? headerValues
            : response.Content.Headers.TryGetValues(name, out var contentValues) ? contentValues : null;
        var value = values?.FirstOrDefault()?.Trim();
        return string.IsNullOrEmpty(value) ? null : value;
    }
}
