// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Music.Interfaces;

/// <summary>Turns a radio link into something the player can open.</summary>
public interface IStreamAddressResolver
{
    /// <summary>
    ///     Returns the playable stream for <paramref name="address" />: links to .pls / .m3u playlists are downloaded
    ///     and their first stream is returned; direct streams and HLS (.m3u8 with media segments) are returned
    ///     unchanged.
    /// </summary>
    Task<Uri> ResolveAsync(Uri address, CancellationToken cancellationToken = default);
}
