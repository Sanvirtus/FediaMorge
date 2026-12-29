// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Music.Helpers.Generation;
using FediaMorge.Music.Helpers.Generation.Mixing;
using FediaMorge.Music.Models.Generation;

namespace FediaMorge.Music.Services;

/// <summary>
///     The procedural music generator: a synthesizer, a composer and a mixer, with no samples and no network.
///     Songs are saved as WAV, and in the formats of <paramref name="encoder" /> where the system has one.
/// </summary>
public sealed class MusicGeneratorService(IAudioFileEncoder? encoder = null) : IMusicGeneratorService
{
    private const string DrumsName = "Drums";
    private const int FileBufferBytes = 1 << 16;
    private const double RenderShare = 0.5; // of the progress bar, when the WAV is then encoded to another format

    /// <summary>Uncompressed WAV, written directly.</summary>
    public static readonly MediaFormat WaveFormat = new("wav", "WAV (lossless)", ".wav", MediaKind.Audio, false);

    /// <inheritdoc />
    public IReadOnlyList<MusicGenre> Genres => GenreCatalog.All;

    /// <inheritdoc />
    public int NewSeed()
    {
        return Random.Shared.Next(1, int.MaxValue);
    }

    /// <inheritdoc />
    public GeneratedSongInfo Describe(string genreId, int seed)
    {
        var genre = GenreCatalog.Find(genreId) ??
                    throw new ArgumentException($"Unknown genre '{genreId}'", nameof(genreId));
        var renderer = new SongRenderer(StyleFor(genre, seed), seed);
        var song = renderer.Song;
        var instruments = new[]
                { song.LeadPreset, song.ChordsPreset, song.ArpeggioPreset, song.PadPreset, song.BassPreset }
            .Where(preset => preset is not null)
            .Select(preset => preset!.Name)
            .Distinct()
            .ToList();
        if (song.Style.Kit is not null) instruments.Add(DrumsName);
        return new GeneratedSongInfo(genre, seed, SongTitleGenerator.Create(genre.Category, seed),
            MathF.Round(song.BeatsPerMinute), MusicKeyNames.Describe(song.TonicPitch, song.Mode), instruments,
            renderer.TotalFrames, MusicEngineConstants.SampleRate);
    }

    /// <inheritdoc />
    public SongRenderer CreateRenderer(GeneratedSongInfo song, long startFrame = 0)
    {
        return new SongRenderer(StyleFor(song.Genre, song.Seed), song.Seed, startFrame);
    }

    /// <inheritdoc />
    public byte[] PaintCover(GeneratedSongInfo song, int size)
    {
        return CoverPainter.Paint(song.Genre.AccentColor, song.Seed, size);
    }

    /// <inheritdoc />
    public IReadOnlyList<MediaFormat> SaveFormats => [.. encoder?.Formats ?? [], WaveFormat];

    /// <inheritdoc />
    public async Task SaveAsync(GeneratedSongInfo song, string path, MediaFormat format,
        IProgress<double>? progress = null,
        CancellationToken cancellationToken = default)
    {
        if (format == WaveFormat)
        {
            await WriteWaveAsync(song, path, progress, cancellationToken).ConfigureAwait(false);
            return;
        }

        if (encoder is null) throw new NotSupportedException($"Saving as {format.DisplayName} is not available here.");
        var wavePath = Path.Combine(Path.GetTempPath(), $"FediaMorge-{Guid.NewGuid():N}.wav");
        try
        {
            var renderProgress =
                progress is null ? null : new Progress<double>(done => progress.Report(done * RenderShare));
            await WriteWaveAsync(song, wavePath, renderProgress, cancellationToken).ConfigureAwait(false);
            var encodeProgress = progress is null
                ? null
                : new Progress<double>(done => progress.Report(RenderShare + (1 - RenderShare) * done));
            await encoder.EncodeAsync(wavePath, path, format, encodeProgress, cancellationToken)
                .ConfigureAwait(false);
        }
        finally
        {
            File.Delete(wavePath);
        }
    }

    private async Task WriteWaveAsync(GeneratedSongInfo song, string path, IProgress<double>? progress,
        CancellationToken cancellationToken)
    {
        var renderer = CreateRenderer(song);
        await using var file = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.None, FileBufferBytes,
            true);
        await Task.Run(() => WaveFileWriter.WriteAsync(renderer, file, progress, cancellationToken), cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>The variant a seed plays in (e.g. classical as a 4/4 piece or a waltz).</summary>
    private static MusicStyle StyleFor(MusicGenre genre, int seed)
    {
        return genre.Variants[(int)((uint)seed % (uint)genre.Variants.Count)];
    }
}
