// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Archives.Helpers;

/// <summary>
///     Counts the bytes an archive operation has processed and reports the share done (0–1), at most once per
///     percent so the UI thread is not flooded.
/// </summary>
public sealed class ArchiveProgress(long totalBytes, IProgress<double>? progress)
{
    private const double ReportStep = 0.01;

    private long _doneBytes;
    private double _lastReported = -ReportStep;

    /// <summary>Adds <paramref name="bytes" /> processed bytes.</summary>
    public void Add(long bytes)
    {
        _doneBytes += bytes;
        if (progress is null || totalBytes <= 0) return;
        var share = Math.Min(1.0, _doneBytes / (double)totalBytes);
        if (share - _lastReported < ReportStep && share < 1.0) return;
        _lastReported = share;
        progress.Report(share);
    }

    /// <summary>Copies <paramref name="source" /> to <paramref name="target" />, counting the bytes.</summary>
    public void Copy(Stream source, Stream target, CancellationToken cancellationToken)
    {
        var buffer = new byte[ArchiveConstants.CopyBufferSize];
        int read;
        while ((read = source.Read(buffer, 0, buffer.Length)) > 0)
        {
            cancellationToken.ThrowIfCancellationRequested();
            target.Write(buffer, 0, read);
            Add(read);
        }
    }
}
