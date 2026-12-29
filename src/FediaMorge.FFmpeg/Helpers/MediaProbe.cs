// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Globalization;
using System.Text.Json;

namespace FediaMorge.FFmpeg.Helpers;

/// <summary>Reads the length, tracks and tags of media with ffprobe.</summary>
public static class MediaProbe
{
    private const int QuarterTurnDegrees = 90;
    private const int HalfTurnDegrees = 180;
    private const double UsualFrameRate = 25;

    /// <summary>Describes a file or a web stream.</summary>
    /// <exception cref="FFmpegMissingException">ffprobe is not installed.</exception>
    /// <exception cref="ConversionException">This is no media file.</exception>
    public static async Task<MediaDescription> ReadAsync(string location, CancellationToken cancellationToken = default)
    {
        string[] arguments =
        [
            "-v", "error", "-print_format", "json", "-show_format", "-show_streams",
            .. InputArguments.ForInspector(location)
        ];
        var json = await FFmpegProcess.RunAsync(FFmpegPrograms.InspectorPath, arguments, cancellationToken)
            .ConfigureAwait(false);
        using var document = JsonDocument.Parse(json);
        return Read(document.RootElement);
    }

    /// <summary>Reads the answer of ffprobe.</summary>
    internal static MediaDescription Read(JsonElement root)
    {
        var streams = root.TryGetProperty("streams", out var list) ? list.EnumerateArray().ToList() : [];
        var format = root.TryGetProperty("format", out var found) ? found : default;
        var videos = streams.Where(stream => Text(stream, "codec_type") == "video").ToList();
        var video = videos.FirstOrDefault(stream => !IsCover(stream));
        var cover = videos.FirstOrDefault(IsCover);
        var audio = streams.Where(stream => Text(stream, "codec_type") == "audio").ToList();

        // Ogg files keep their tags in the stream, the others in the container.
        var tags = Tags(format);
        foreach (var (name, value) in audio.Count > 0 ? Tags(audio[0]) : []) tags.TryAdd(name, value);
        return new MediaDescription(Duration(format), video.ValueKind == JsonValueKind.Object ? ReadVideo(video) : null,
            audio.Select(ReadAudio).ToList(), cover.ValueKind == JsonValueKind.Object ? Index(cover) : null, tags);
    }

    private static VideoTrackInfo ReadVideo(JsonElement stream)
    {
        double width = Whole(stream, "width");
        var height = Whole(stream, "height");
        if (Ratio(Text(stream, "sample_aspect_ratio"), ':') is { } pixelShape) width *= pixelShape;
        var frameRate = Ratio(Text(stream, "avg_frame_rate"), '/') ?? Ratio(Text(stream, "r_frame_rate"), '/') ??
            UsualFrameRate;
        var isTurned = Math.Abs(Rotation(stream)) % HalfTurnDegrees == QuarterTurnDegrees;
        var shownWidth = (int)Math.Round(width);
        return new VideoTrackInfo(Index(stream), Text(stream, "codec_name") ?? string.Empty,
            isTurned ? height : shownWidth, isTurned ? shownWidth : height, frameRate);
    }

    private static AudioTrackInfo ReadAudio(JsonElement stream)
    {
        var tags = Tags(stream);
        _ = int.TryParse(Text(stream, "sample_rate"), CultureInfo.InvariantCulture, out var sampleRate);
        return new AudioTrackInfo(Index(stream), Text(stream, "codec_name") ?? string.Empty,
            Whole(stream, "channels"), sampleRate, tags.GetValueOrDefault("language"), tags.GetValueOrDefault("title"));
    }

    private static bool IsCover(JsonElement stream)
    {
        return stream.TryGetProperty("disposition", out var disposition) && Whole(disposition, "attached_pic") == 1;
    }

    private static int Rotation(JsonElement stream)
    {
        if (!stream.TryGetProperty("side_data_list", out var entries)) return 0;
        return entries.EnumerateArray().Select(entry => Whole(entry, "rotation")).FirstOrDefault(turn => turn != 0);
    }

    private static TimeSpan? Duration(JsonElement format)
    {
        return format.ValueKind == JsonValueKind.Object &&
               double.TryParse(Text(format, "duration"), CultureInfo.InvariantCulture, out var seconds) && seconds > 0
            ? TimeSpan.FromSeconds(seconds)
            : null;
    }

    private static Dictionary<string, string> Tags(JsonElement element)
    {
        var tags = new Dictionary<string, string>();
        if (element.ValueKind != JsonValueKind.Object || !element.TryGetProperty("tags", out var entries)) return tags;
        foreach (var entry in entries.EnumerateObject()) tags[entry.Name.ToLowerInvariant()] = entry.Value.ToString();
        return tags;
    }

    /// <summary>"30000/1001" or "4:3" as a number; null when it is missing or 0.</summary>
    private static double? Ratio(string? text, char separator)
    {
        if (text?.Split(separator) is not [var upper, var lower]) return null;
        return double.TryParse(upper, CultureInfo.InvariantCulture, out var dividend) &&
               double.TryParse(lower, CultureInfo.InvariantCulture, out var divisor) && dividend > 0 && divisor > 0
            ? dividend / divisor
            : null;
    }

    private static int Index(JsonElement stream)
    {
        return Whole(stream, "index");
    }

    private static int Whole(JsonElement element, string name)
    {
        return element.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.Number
            ? (int)value.GetDouble()
            : 0;
    }

    private static string? Text(JsonElement element, string name)
    {
        return element.TryGetProperty(name, out var value) ? value.ToString() : null;
    }
}
