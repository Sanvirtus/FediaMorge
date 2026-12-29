// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;
using FediaMorge.Music.Helpers.Generation;
using FediaMorge.Music.Helpers.Generation.Mixing;
using FediaMorge.Music.Models.Generation;
using FediaMorge.Music.Services;
using FediaMorge.SelfTest.Helpers;

namespace FediaMorge.SelfTest.Tests.Music;

/// <summary>The procedural music generator: every genre composes, renders cleanly, and repeats per seed.</summary>
internal static class MusicGeneratorTests
{
    private const int WindowSeconds = 8;
    private const int SeedsPerGenre = 2;
    private const float MinimumLoudness = 0.003f;
    private const float FullScale = 1f;
    private const double MinimumSpeedup = 4.0;
    private const int CoverSize = 64;
    private const int TailFrames = 4410;
    private const int WaveHeaderBytes = 44;
    private const int RiffMarkerBytes = 4;
    private const int ShortSongSeed = 1; // classical seed 1 is under a minute

    private static readonly MusicGeneratorService Generator = new();

    [SelfTest]
    public static void CatalogHasUniqueGenresWithStyles()
    {
        var genres = Generator.Genres;
        Check.That(genres.Count >= 61, $"at least 61 genres (found {genres.Count})");
        Check.Equal(genres.Count, genres.Select(genre => genre.Id).Distinct().Count(), "unique ids");
        Check.That(genres.All(genre => genre.Variants.Count > 0), "every genre has a style");
        Check.That(Enum.GetValues<GenreCategory>().All(category => genres.Any(genre => genre.Category == category)),
            "every category has genres");
    }

    [SelfTest]
    public static void EveryGenreRendersCleanlyFasterThanRealtime()
    {
        var watch = Stopwatch.StartNew();
        long renderedFrames = 0;
        foreach (var genre in Generator.Genres)
        {
            for (var seed = 1; seed <= SeedsPerGenre; seed++)
            {
                var song = Generator.Describe(genre.Id, seed);
                Check.That(song.Duration > TimeSpan.FromSeconds(30), $"{genre.Id}/{seed} lasts {song.Duration}");
                renderedFrames += CheckWindow(song, 0);
                renderedFrames += CheckWindow(song, song.TotalFrames / 2);
            }
        }

        var speedup = renderedFrames / (double)MusicEngineConstants.SampleRate / watch.Elapsed.TotalSeconds;
        Console.WriteLine($"    rendered {speedup:F1}x realtime");
        Check.That(speedup >= MinimumSpeedup, $"render speed {speedup:F1}x realtime");
    }

    [SelfTest]
    public static void SameSeedGivesTheSameSong()
    {
        foreach (var genreId in new[] { "techno", "jazz", "classical", "flamenco", "dubstep" })
        {
            var first = Generator.Describe(genreId, 42);
            var second = Generator.Describe(genreId, 42);
            Check.Equal(first.Title, second.Title, $"{genreId} title");
            Check.Equal(first.TotalFrames, second.TotalFrames, $"{genreId} length");
            Check.Equal(Fingerprint(Generator.CreateRenderer(first, first.TotalFrames / 3)),
                Fingerprint(Generator.CreateRenderer(second, second.TotalFrames / 3)), $"{genreId} audio");
        }
    }

    [SelfTest]
    public static void WritesWaveAndCover()
    {
        var song = Generator.Describe("synthwave", 7);
        var cover = Generator.PaintCover(song, CoverSize);
        Check.Equal("PNG", Encoding.ASCII.GetString(cover, 1, 3), "PNG signature");
        Check.That(!cover.SequenceEqual(Generator.PaintCover(Generator.Describe("synthwave", 8), CoverSize)),
            "covers differ");

        using var wave = new MemoryStream();
        var renderer = Generator.CreateRenderer(song, song.TotalFrames - TailFrames);
        WaveFileWriter.WriteAsync(renderer, wave, null, CancellationToken.None).GetAwaiter().GetResult();
        Check.Equal("RIFF", Encoding.ASCII.GetString(wave.GetBuffer(), 0, 4), "RIFF header");
        Check.Equal(WaveHeaderBytes + TailFrames * PcmConverter.BytesPerFrame, (int)wave.Length, "WAV length");
    }

    [SelfTest]
    public static async Task SavesWaveWithoutAnEncoder()
    {
        var song = Generator.Describe("classical", ShortSongSeed);
        var path = TestFiles.PathFor("song.wav");
        Check.Equal(1, Generator.SaveFormats.Count, "only WAV without an encoder of the system");
        await Generator.SaveAsync(song, path, MusicGeneratorService.WaveFormat);
        var header = new byte[RiffMarkerBytes];
        await using (var file = File.OpenRead(path)) file.ReadExactly(header);
        Check.Equal("RIFF", Encoding.ASCII.GetString(header), "WAV signature");
        Check.That(new FileInfo(path).Length > song.TotalFrames, "the whole song is in the file");
    }

    private static long CheckWindow(GeneratedSongInfo song, long startFrame)
    {
        var frames = WindowSeconds * MusicEngineConstants.SampleRate;
        var left = new float[frames];
        var right = new float[frames];
        Generator.CreateRenderer(song, startFrame).Render(left, right, 0, frames);
        var peak = 0f;
        double energy = 0;
        for (var frame = 0; frame < frames; frame++)
        {
            Check.That(float.IsFinite(left[frame]) && float.IsFinite(right[frame]),
                $"{song.Genre.Id}/{song.Seed} finite");
            peak = MathF.Max(peak, MathF.Max(MathF.Abs(left[frame]), MathF.Abs(right[frame])));
            energy += left[frame] * left[frame] + right[frame] * right[frame];
        }

        var loudness = Math.Sqrt(energy / (2.0 * frames));
        var where = $"{song.Genre.Id}/{song.Seed} at {startFrame}";
        Check.That(peak < FullScale, $"{where} peak {peak:F3} below full scale");
        Check.That(loudness > MinimumLoudness, $"{where} loudness {loudness:F4} is audible");
        return frames;
    }

    private static string Fingerprint(SongRenderer renderer)
    {
        var frames = MusicEngineConstants.SampleRate;
        var left = new float[frames];
        var right = new float[frames];
        renderer.Render(left, right, 0, frames);
        var bytes = new byte[frames * PcmConverter.BytesPerFrame];
        PcmConverter.WriteInt16(left, right, frames, bytes);
        return Convert.ToHexString(SHA256.HashData(bytes));
    }
}
