// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.FFmpeg.Helpers;

/// <summary>Turns the choices of a conversion into the arguments of ffmpeg.</summary>
internal static class ConversionArguments
{
    private const string AudioBitRate = "192k";
    private const double BitsPerPixel = 0.12; // for encoders without a quality setting; clean for usual footage
    private const string EvenSize = "scale=trunc(iw/2)*2:trunc(ih/2)*2,format=yuv420p";

    private const string GifFilter =
        "fps=10,scale='min(480,iw)':-1:flags=lanczos,split[a][b];[a]palettegen[p];[b][p]paletteuse";

    private static readonly EncoderChoice[] H264Encoders =
    [
        new("libx264", ["-crf", "20", "-preset", "medium"]), new("h264_videotoolbox", []), new("libopenh264", [])
    ];

    private static readonly EncoderChoice[] HevcEncoders =
        [new("libx265", ["-crf", "23", "-preset", "medium"]), new("hevc_videotoolbox", [])];

    /// <summary>The arguments between the input and the output file.</summary>
    /// <exception cref="ConversionException">There is nothing to convert, or no encoder for the format.</exception>
    public static IReadOnlyList<string> Create(MediaInfo media, VideoConversionOptions options,
        IReadOnlySet<string> encoders)
    {
        return options.Target.Id switch
        {
            "gif" => ["-map", $"0:{RequireVideo(media).StreamIndex}", "-vf", GifFilter, "-loop", "0"],
            "mp4" => VideoFile(media, options, encoders, "h264", H264Encoders, ["-movflags", "+faststart"]),
            "hevc" => VideoFile(media, options, encoders, "hevc", HevcEncoders,
                ["-tag:v", "hvc1", "-movflags", "+faststart"]),
            "wmv" => WindowsMediaVideo(media, options),
            "m4a" => AudioFile(media, options, "aac", "aac", ["-b:a", AudioBitRate, "-movflags", "+faststart"]),
            "mp3" => AudioFile(media, options, "mp3", "libmp3lame", ["-b:a", AudioBitRate]),
            "wma" => AudioFile(media, options, "wmav2", "wmav2", ["-b:a", AudioBitRate, "-ac", "2"]),
            "flac" => AudioFile(media, options, "flac", "flac", []),
            _ => throw new ConversionException($"{options.Target.DisplayName} is not available here.")
        };
    }

    private static List<string> VideoFile(MediaInfo media, VideoConversionOptions options,
        IReadOnlySet<string> encoders, string codec, IReadOnlyList<EncoderChoice> choices, string[] container)
    {
        var video = RequireVideo(media);
        List<string> arguments = ["-map", $"0:{video.StreamIndex}"];
        if (options.PreferStreamCopy && video.Codec == codec) arguments.AddRange(["-c:v", "copy"]);
        else
        {
            var encoder = choices.FirstOrDefault(choice => encoders.Contains(choice.Name)) ??
                          throw new ConversionException(
                              $"This ffmpeg has no encoder for {options.Target.DisplayName}.");
            arguments.AddRange(["-vf", EvenSize, "-c:v", encoder.Name]);
            arguments.AddRange(encoder.QualityArguments.Count > 0
                ? encoder.QualityArguments
                :
                [
                    "-b:v",
                    InputArguments.Number(Math.Round(video.Width * video.Height * video.FrameRate * BitsPerPixel))
                ]);
        }

        AddAudio(arguments, media, options, ["aac", "mp3"], ["aac", "-b:a", AudioBitRate]);
        arguments.AddRange(container);
        return arguments;
    }

    private static List<string> WindowsMediaVideo(MediaInfo media, VideoConversionOptions options)
    {
        var video = RequireVideo(media);
        List<string> arguments = ["-map", $"0:{video.StreamIndex}"];
        if (options.PreferStreamCopy && video.Codec is "wmv1" or "wmv2" or "wmv3" or "vc1")
            arguments.AddRange(["-c:v", "copy"]);
        else arguments.AddRange(["-vf", EvenSize, "-c:v", "wmv2", "-q:v", "3"]);
        AddAudio(arguments, media, options, ["wmav2"], ["wmav2", "-b:a", AudioBitRate, "-ac", "2"]);
        return arguments;
    }

    /// <summary>Every chosen track: copied where the format takes it, encoded otherwise.</summary>
    private static void AddAudio(List<string> arguments, MediaInfo media, VideoConversionOptions options,
        string[] accepted, string[] encoder)
    {
        var tracks = media.Audio.Where(track => options.Audio.Includes(track.Id)).ToList();
        foreach (var track in tracks) arguments.AddRange(["-map", $"0:{track.Id}"]);
        if (tracks.Count == 0) return;
        var canCopy = options.PreferStreamCopy && tracks.All(track => accepted.Contains(track.Codec));
        arguments.Add("-c:a");
        arguments.AddRange(canCopy ? ["copy"] : encoder);
    }

    /// <summary>These files hold one track: the first of the chosen ones.</summary>
    private static List<string> AudioFile(MediaInfo media, VideoConversionOptions options, string codec, string encoder,
        string[] settings)
    {
        var track = media.Audio.FirstOrDefault(track => options.Audio.Includes(track.Id)) ??
                    throw new ConversionException($"\"{Path.GetFileName(media.Path)}\" has no sound to convert.");
        List<string> arguments = ["-map", $"0:{track.Id}", "-c:a"];
        if (options.PreferStreamCopy && track.Codec == codec) arguments.Add("copy");
        else arguments.AddRange([encoder, .. settings]);
        return arguments;
    }

    private static VideoTrackInfo RequireVideo(MediaInfo media)
    {
        return media.Video ?? throw new ConversionException($"\"{Path.GetFileName(media.Path)}\" has no video.");
    }
}
