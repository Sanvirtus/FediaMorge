// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Archives.Models;

/// <summary>Everything read from a 7z header: the streams and the files.</summary>
internal sealed class SevenZipArchiveInfo
{
    public SevenZipStreamsInfo Streams { get; init; } = new();

    public IReadOnlyList<SevenZipItem> Items { get; init; } = [];
}
