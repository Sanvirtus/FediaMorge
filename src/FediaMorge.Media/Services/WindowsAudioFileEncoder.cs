// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Common.Helpers;
using FediaMorge.Music.Interfaces;

namespace FediaMorge.Media.Services;

/// <summary>Encodes audio with the Media Foundation encoders of Windows.</summary>
public sealed class WindowsAudioFileEncoder(IVideoConversionService videos) : IAudioFileEncoder
{
    /// <inheritdoc />
    public IReadOnlyList<MediaFormat> Formats => MediaFormats.AudioTargets;

    /// <inheritdoc />
    public async Task EncodeAsync(string wavePath, string outputPath, MediaFormat format,
        IProgress<double>? progress = null, CancellationToken cancellationToken = default)
    {
        var conversionProgress = progress is null
            ? null
            : new Progress<ConversionProgress>(step => progress.Report(step.Fraction ?? 0));
        var options = new VideoConversionOptions
            { InputPath = wavePath, Target = format, OutputPath = outputPath, PreferStreamCopy = false };
        await videos.ConvertAsync(options, conversionProgress, cancellationToken).ConfigureAwait(false);
    }
}
