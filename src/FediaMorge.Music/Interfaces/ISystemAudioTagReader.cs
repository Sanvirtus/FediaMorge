// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Music.Interfaces;

/// <summary>Reads what the operating system knows about an audio file, for formats without an own tag reader.</summary>
public interface ISystemAudioTagReader
{
    /// <summary>
    ///     Reads the tags of <paramref name="path" />, with a cover picture only when <paramref name="needsCover" />
    ///     is set. Returns empty tags when the system cannot read the file.
    /// </summary>
    Task<AudioTags> ReadAsync(string path, bool needsCover);
}
