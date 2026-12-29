// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Common.Helpers;

/// <summary>Catalog of every format FediaMorge knows about.</summary>
/// <remarks>
///     Some image targets (HEIC, AVIF, JPEG XR) depend on the WIC codecs installed on the machine;
///     use <c>IImageConversionService.GetAvailableTargets</c> (FediaMorge.Imaging) for the list that works right now.
/// </remarks>
public static class MediaFormats
{
    /// <summary>All image output formats.</summary>
    public static IReadOnlyList<MediaFormat> ImageTargets { get; } =
    [
        new("png", "PNG", ".png", MediaKind.Image, true),
        new("jpg", "JPEG", ".jpg", MediaKind.Image, true),
        new("webp", "WebP", ".webp", MediaKind.Image, true),
        new("bmp", "BMP", ".bmp", MediaKind.Image, false),
        new("gif", "GIF", ".gif", MediaKind.Image, true),
        new("tiff", "TIFF", ".tiff", MediaKind.Image, false),
        new("ico", "ICO (icon)", ".ico", MediaKind.Image, true),
        new("heic", "HEIC", ".heic", MediaKind.Image, false),
        new("avif", "AVIF", ".avif", MediaKind.Image, false),
        new("jxr", "JPEG XR", ".jxr", MediaKind.Image, false),
        new("tga", "TGA", ".tga", MediaKind.Image, false),
        new("qoi", "QOI", ".qoi", MediaKind.Image, false)
    ];

    /// <summary>All video/audio output formats.</summary>
    public static IReadOnlyList<MediaFormat> VideoTargets { get; } =
    [
        new("mp4", "MP4 (H.264 / AAC)", ".mp4", MediaKind.Video, true),
        new("hevc", "MP4 (HEVC / AAC)", ".mp4", MediaKind.Video, false),
        new("wmv", "WMV (WMV9 / WMA)", ".wmv", MediaKind.Video, true),
        new("gif", "Animated GIF", ".gif", MediaKind.Video, true),
        new("m4a", "M4A (audio only, AAC)", ".m4a", MediaKind.Video, false),
        new("mp3", "MP3 (audio only)", ".mp3", MediaKind.Video, true),
        new("wma", "WMA (audio only)", ".wma", MediaKind.Video, false),
        new("flac", "FLAC (audio only, lossless)", ".flac", MediaKind.Video, false)
    ];

    /// <summary>Extensions accepted as image input (decoded by WIC or by FediaMorge's own codecs).</summary>
    public static IReadOnlySet<string> ImageInputExtensions { get; } =
        new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            ".png", ".jpg", ".jpeg", ".jfif", ".jpe", ".webp", ".bmp", ".dib", ".gif", ".tif", ".tiff",
            ".avif", ".heic", ".heif", ".jxr", ".wdp", ".ico", ".dds", ".tga", ".qoi"
        };

    /// <summary>Extensions accepted as video input (decoded by Media Foundation).</summary>
    public static IReadOnlySet<string> VideoInputExtensions { get; } =
        new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            ".mp4", ".m4v", ".mkv", ".webm", ".avi", ".mov", ".wmv", ".asf", ".ts", ".mts", ".m2ts", ".3gp", ".3g2"
        };

    /// <summary>Extensions played by the music player (decoded by the codecs that ship with Windows).</summary>
    public static IReadOnlySet<string> AudioInputExtensions { get; } =
        new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            ".mp3", ".flac", ".wav", ".aac", ".adts", ".ogg", ".oga", ".opus", ".m4a", ".m4b", ".wma", ".aif", ".aiff",
            ".mka", ".ac3", ".amr"
        };

    /// <summary>Playlist files the music player can import.</summary>
    public static IReadOnlySet<string> PlaylistExtensions { get; } =
        new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            ".m3u", ".m3u8", ".pls", ".fmplaylist"
        };

    /// <summary>Audio-only output formats (the audio subset of <see cref="VideoTargets" />).</summary>
    public static IReadOnlyList<MediaFormat> AudioTargets { get; } =
        VideoTargets.Where(format => format.Id is "m4a" or "mp3" or "wma" or "flac").ToList();

    /// <summary>Detects the media kind from the file extension.</summary>
    public static MediaKind DetectKind(string path)
    {
        var extension = Path.GetExtension(path);
        if (ImageInputExtensions.Contains(extension)) return MediaKind.Image;
        if (VideoInputExtensions.Contains(extension)) return MediaKind.Video;
        if (AudioInputExtensions.Contains(extension)) return MediaKind.Audio;
        if (PlaylistExtensions.Contains(extension)) return MediaKind.Playlist;
        return MediaKind.Unknown;
    }

    /// <summary>Output formats for a media kind.</summary>
    public static IReadOnlyList<MediaFormat> TargetsFor(MediaKind kind)
    {
        return kind switch
        {
            MediaKind.Image => ImageTargets,
            MediaKind.Video => VideoTargets,
            MediaKind.Audio => AudioTargets,
            _ => []
        };
    }

    /// <summary>Finds a target by id within a media kind.</summary>
    public static MediaFormat? Find(MediaKind kind, string formatId)
    {
        return TargetsFor(kind)
            .FirstOrDefault(format => string.Equals(format.Id, formatId, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    ///     True when <paramref name="extension" /> already is <paramref name="target" /> (".jpeg" vs "jpg"),
    ///     so menus can hide "convert to the same format".
    /// </summary>
    public static bool IsSameFormat(string extension, MediaFormat target)
    {
        var bareExtension = extension.TrimStart('.').ToLowerInvariant();
        return target.Id switch
        {
            "jpg" => bareExtension is "jpg" or "jpeg" or "jfif" or "jpe",
            "tiff" => bareExtension is "tif" or "tiff",
            "heic" => bareExtension is "heic" or "heif",
            "jxr" => bareExtension is "jxr" or "wdp",
            "hevc" => false,
            _ => bareExtension == target.Id
        };
    }
}
