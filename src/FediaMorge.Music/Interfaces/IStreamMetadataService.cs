// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Music.Interfaces;

/// <summary>Follows the "now playing" announcements of an Icecast/Shoutcast stream.</summary>
public interface IStreamMetadataService
{
    /// <summary>
    ///     Listens to <paramref name="streamAddress" /> until cancelled, reporting the station headers first and then
    ///     every change of the song on air. Ends quietly when the stream carries no metadata.
    /// </summary>
    Task WatchAsync(Uri streamAddress, IProgress<StreamMetadata> progress, CancellationToken cancellationToken);
}
