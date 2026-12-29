// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Music.Helpers.Playlists;

namespace FediaMorge.Music.Services;

/// <summary>
///     Resolves radio links: stations often publish a small .pls or .m3u file that lists the real stream address.
///     Anything that is not such a playlist is played as it is.
/// </summary>
public sealed class StreamAddressResolver(HttpClient httpClient) : IStreamAddressResolver
{
    private const int MaximumPlaylistLength = 64 * 1024; // station playlists are a few hundred bytes

    private static readonly string[] HttpLiveStreamingTags =
        ["#EXT-X-TARGETDURATION", "#EXT-X-STREAM-INF", "#EXT-X-MEDIA-SEQUENCE"];

    private static readonly string[] PlaylistContentTypes =
        ["audio/x-scpls", "audio/scpls", "audio/x-mpegurl", "audio/mpegurl", "application/pls+xml"];

    private readonly M3uPlaylistFormat _m3u = new();
    private readonly PlsPlaylistFormat _pls = new();

    /// <inheritdoc />
    public async Task<Uri> ResolveAsync(Uri address, CancellationToken cancellationToken = default)
    {
        if (!LooksLikePlaylist(address.AbsolutePath, null)) return address;

        using var response = await httpClient
            .GetAsync(address, HttpCompletionOption.ResponseHeadersRead, cancellationToken).ConfigureAwait(false);
        response.EnsureSuccessStatusCode();
        var contentType = response.Content.Headers.ContentType?.MediaType;
        if (response.Content.Headers.ContentLength > MaximumPlaylistLength ||
            !LooksLikePlaylist(address.AbsolutePath, contentType)) return address;

        var content = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
        if (HttpLiveStreamingTags.Any(tag => content.Contains(tag, StringComparison.OrdinalIgnoreCase)))
            return address; // HLS: the player handles it

        var playlist = content.Contains("[playlist]", StringComparison.OrdinalIgnoreCase)
            ? _pls.Read(content, null, string.Empty)
            : _m3u.Read(content, null, string.Empty);
        var firstStream = playlist.Entries.Select(entry => entry.Location)
            .FirstOrDefault(PlaylistEntry.IsStreamAddress);
        return firstStream is not null && Uri.TryCreate(firstStream, UriKind.Absolute, out var streamAddress)
            ? streamAddress
            : address;
    }

    private static bool LooksLikePlaylist(string path, string? contentType)
    {
        return path.EndsWith(".pls", StringComparison.OrdinalIgnoreCase)
               || path.EndsWith(".m3u", StringComparison.OrdinalIgnoreCase)
               || path.EndsWith(".m3u8", StringComparison.OrdinalIgnoreCase)
               || (contentType is not null &&
                   PlaylistContentTypes.Contains(contentType, StringComparer.OrdinalIgnoreCase));
    }
}
