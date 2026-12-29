// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Imaging.Helpers;

namespace FediaMorge.Media.Helpers;

/// <summary>Turns a video into a looping animated GIF (decoding with Media Foundation, encoding with WIC).</summary>
internal static class GifVideoConverter
{
    private const int MaximumWidth = 480;
    private const int FramesPerSecond = 10;
    private const int MaximumFrames = 600; // one minute at 10 fps keeps files reasonable

    private static readonly TimeSpan FrameInterval = TimeSpan.FromSeconds(1.0 / FramesPerSecond);

    /// <summary>Writes the GIF and returns warnings (e.g. when the clip was truncated).</summary>
    public static Task<IReadOnlyList<string>> ConvertAsync(string inputPath, string outputPath, TimeSpan duration,
        IProgress<double>? progress, ConversionPauseSignal? pauseSignal, CancellationToken cancellationToken)
    {
        return Task.Run(async () =>
        {
            using var frameReader = VideoFrameReader.Open(inputPath, MaximumWidth);
            var gifWriter = await AnimatedGifWriter.CreateAsync(outputPath, FrameInterval).ConfigureAwait(false);
            await using var
                gifWriterScope = gifWriter.ConfigureAwait(false); // never resume on the caller's (UI) thread
            var frameCount = 0;

            foreach (var frame in frameReader.ReadFrames(FrameInterval, cancellationToken))
            {
                pauseSignal?.WaitWhilePaused(cancellationToken);
                await gifWriter.AddFrameAsync(frame).ConfigureAwait(false);
                frameCount++;
                ReportProgress(frameCount, duration, progress);
                if (frameCount >= MaximumFrames)
                    return (IReadOnlyList<string>)
                    [
                        $"Animated GIFs are limited to {MaximumFrames / FramesPerSecond} seconds; the rest of the video was skipped."
                    ];
            }

            return (IReadOnlyList<string>)[];
        }, cancellationToken);
    }

    private static void ReportProgress(int frameCount, TimeSpan duration, IProgress<double>? progress)
    {
        if (progress is null || duration <= TimeSpan.Zero) return;
        var expectedFrames = Math.Min(MaximumFrames, duration.TotalSeconds * FramesPerSecond);
        progress.Report(Math.Clamp(frameCount / expectedFrames, 0, 1));
    }
}
