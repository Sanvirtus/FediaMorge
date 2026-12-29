// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Text;

namespace FediaMorge.FFmpeg.Helpers;

/// <summary>Knows which encoders this ffmpeg was built with; distributions leave some of them out.</summary>
internal static class EncoderCatalog
{
    private const string FirstRowMarker = "------";
    private static readonly Lock Lock = new();
    private static string? _readFrom;
    private static IReadOnlySet<string> _names = new HashSet<string>();

    /// <summary>The names of all encoders.</summary>
    public static async Task<IReadOnlySet<string>> ReadAsync(CancellationToken cancellationToken = default)
    {
        var program = FFmpegPrograms.ConverterPath;
        lock (Lock)
        {
            if (_readFrom == program)
                return _names;
        }

        var output = await FFmpegProcess.RunAsync(program, ["-hide_banner", "-encoders"], cancellationToken)
            .ConfigureAwait(false);
        var names = Parse(Encoding.UTF8.GetString(output));
        lock (Lock)
        {
            _readFrom = program;
            _names = names;
        }

        return names;
    }

    /// <summary>Each row is " V....D libx264   description"; the rows follow a line of dashes.</summary>
    internal static IReadOnlySet<string> Parse(string text)
    {
        return text.Split('\n').SkipWhile(line => !line.Contains(FirstRowMarker)).Skip(1)
            .Select(line => line.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            .Where(words => words.Length > 1).Select(words => words[1]).ToHashSet();
    }
}
