// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Media.Interfaces;

/// <summary>
///     One-call conversion used by the Explorer context menu: picks the image or video pipeline from the file type
///     and applies the user's default settings.
/// </summary>
public interface IMediaConversionService
{
    /// <summary>
    ///     Converts <paramref name="inputPath" /> to the format with id <paramref name="formatId" /> next to the original.
    ///     <paramref name="pauseSignal" /> pauses video conversions (image conversions finish in a moment and ignore it).
    /// </summary>
    Task<ConversionResult> ConvertAsync(
        string inputPath,
        string formatId,
        IProgress<ConversionProgress>? progress = null,
        ConversionPauseSignal? pauseSignal = null,
        CancellationToken cancellationToken = default);
}
