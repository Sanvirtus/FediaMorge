// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Music.Helpers.Tagging;

namespace FediaMorge.Music.Services;

/// <summary>
///     Reads audio metadata. ID3v2, ID3v1 and FLAC tags are parsed by FediaMorge itself (including embedded covers);
///     <paramref name="systemReader" />, where the operating system has one, fills whatever is still missing (M4A,
///     WMA, OGG, the duration of MP3 files).
/// </summary>
public sealed class AudioTagService(ISystemAudioTagReader? systemReader = null) : IAudioTagService
{
    /// <inheritdoc />
    public async Task<AudioTags> ReadAsync(string path, CancellationToken cancellationToken = default)
    {
        try
        {
            var embedded = await Task.Run(() => ReadEmbeddedTags(path), cancellationToken).ConfigureAwait(false);
            if (systemReader is null) return embedded;
            return embedded.MergeWith(
                await systemReader.ReadAsync(path, embedded.CoverArt is null).ConfigureAwait(false));
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or ArgumentException)
        {
            return AudioTags.Empty; // the player still shows the file name
        }
    }

    /// <summary>
    ///     Tags FediaMorge parses itself: ID3v2 at the start (possibly followed by FLAC), FLAC, then ID3v1 at the
    ///     end.
    /// </summary>
    internal static AudioTags ReadEmbeddedTags(string path)
    {
        using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        Span<byte> header = stackalloc byte[Id3v2TagReader.HeaderSize];
        var headerLength = stream.ReadAtLeast(header, header.Length, false);
        stream.Position = 0;

        var tags = AudioTags.Empty;
        if (Id3v2TagReader.IsTagHeader(header[..headerLength]))
        {
            tags = Id3v2TagReader.Read(stream);
            stream.Position = Id3v2TagReader.GetTagLength(header);
            if (IsAtFlacMarker(stream)) tags = tags.MergeWith(FlacTagReader.Read(stream));
        }
        else if (FlacTagReader.IsFlac(header[..headerLength])) tags = FlacTagReader.Read(stream);

        return string.IsNullOrWhiteSpace(tags.Title) ? tags.MergeWith(Id3v1TagReader.Read(stream)) : tags;
    }

    private static bool IsAtFlacMarker(Stream stream)
    {
        var position = stream.Position;
        Span<byte> marker = stackalloc byte[4];
        var isFlac = stream.ReadAtLeast(marker, marker.Length, false) == marker.Length && FlacTagReader.IsFlac(marker);
        stream.Position = position;
        return isFlac;
    }
}
