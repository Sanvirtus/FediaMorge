// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Globalization;

namespace FediaMorge.Music.Helpers.Tagging;

/// <summary>Interprets the ID3v2 frames a player needs (v2.2 three-letter ids and v2.3/v2.4 four-letter ids).</summary>
internal sealed class Id3v2FrameCollector
{
    private const byte FrontCoverPictureType = 3;
    private const int ImageFormatLength = 3; // v2.2 "PIC" frames name the format with three letters, e.g. "JPG"
    private const double MillisecondsPerSecond = 1000;
    private string? _album;
    private string? _artist;
    private byte[]? _coverArt;
    private double? _durationSeconds;
    private string? _genre;
    private bool _hasFrontCover;

    private string? _title;
    private string? _trackNumber;
    private string? _year;

    /// <summary>Records one frame.</summary>
    public void Add(string identifier, ReadOnlySpan<byte> data)
    {
        if (data.Length == 0) return;
        switch (identifier)
        {
            case "TIT2" or "TT2": _title ??= ReadText(data); break;
            case "TPE1" or "TP1": _artist ??= ReadText(data); break;
            case "TALB" or "TAL": _album ??= ReadText(data); break;
            case "TYER" or "TYE" or "TDRC": _year ??= ReadText(data); break;
            case "TCON" or "TCO": _genre ??= Id3GenreNames.Normalize(ReadText(data)); break;
            case "TRCK" or "TRK": _trackNumber ??= ReadText(data); break;
            case "TLEN" or "TLE": _durationSeconds ??= ReadDuration(data); break;
            case "APIC": AddPicture(data, ReadPictureStart(data)); break;
            case "PIC": AddPicture(data, 1 + ImageFormatLength); break;
        }
    }

    /// <summary>The collected tags.</summary>
    public AudioTags ToTags()
    {
        return new AudioTags
        {
            Title = _title,
            Artist = _artist,
            Album = _album,
            Year = _year,
            Genre = _genre,
            TrackNumber = _trackNumber,
            DurationSeconds = _durationSeconds,
            CoverArt = _coverArt
        };
    }

    private static string? ReadText(ReadOnlySpan<byte> data)
    {
        var text = Id3TextDecoder.Decode(data[1..], data[0]); // first byte: text encoding
        return text.Length == 0 ? null : text;
    }

    private static double? ReadDuration(ReadOnlySpan<byte> data)
    {
        return double.TryParse(ReadText(data), NumberStyles.Float, CultureInfo.InvariantCulture,
            out var milliseconds) && milliseconds > 0
            ? milliseconds / MillisecondsPerSecond
            : null;
    }

    /// <summary>APIC: encoding, MIME type (Latin-1, zero-terminated), then the picture type byte.</summary>
    private static int ReadPictureStart(ReadOnlySpan<byte> data)
    {
        var mimeLength = Id3TextDecoder.FindTerminator(data[1..], Id3TextDecoder.Latin1);
        return 1 + mimeLength + 1;
    }

    /// <summary>
    ///     Reads a picture whose type byte is at <paramref name="pictureTypeIndex" />, followed by an encoded,
    ///     terminated description and the image bytes. The front cover wins over other pictures.
    /// </summary>
    private void AddPicture(ReadOnlySpan<byte> data, int pictureTypeIndex)
    {
        if (_hasFrontCover || pictureTypeIndex >= data.Length) return;
        var encoding = data[0];
        var pictureType = data[pictureTypeIndex];
        var description = data[(pictureTypeIndex + 1)..];
        var imageStart = Id3TextDecoder.FindTerminator(description, encoding) +
                         Id3TextDecoder.TerminatorLength(encoding);
        if (imageStart >= description.Length) return;

        var isFrontCover = pictureType == FrontCoverPictureType;
        if (_coverArt is not null && !isFrontCover) return;
        _coverArt = description[imageStart..].ToArray();
        _hasFrontCover = isFrontCover;
    }
}
