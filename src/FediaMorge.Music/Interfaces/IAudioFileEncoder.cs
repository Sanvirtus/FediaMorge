// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Music.Interfaces;

/// <summary>Turns a WAV file into a compressed audio file with the encoders of the operating system.</summary>
public interface IAudioFileEncoder
{
    /// <summary>The formats this encoder can write.</summary>
    IReadOnlyList<MediaFormat> Formats { get; }

    /// <summary>
    ///     Encodes <paramref name="wavePath" /> into <paramref name="outputPath" />;
    ///     <paramref name="progress" /> goes from 0 to 1.
    /// </summary>
    Task EncodeAsync(string wavePath, string outputPath, MediaFormat format, IProgress<double>? progress = null,
        CancellationToken cancellationToken = default);
}
