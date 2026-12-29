// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Common.Models;

/// <summary>
///     Lets the UI pause and resume a running conversion. The conversion loop calls <see cref="WaitWhilePaused" /> between
///     samples/frames, so a pause takes effect within milliseconds and nothing is lost on resume.
/// </summary>
public sealed class ConversionPauseSignal
{
    private readonly ManualResetEventSlim _running = new(true);

    /// <summary>True while the conversion is paused.</summary>
    public bool IsPaused => !_running.IsSet;

    /// <summary>Raised after <see cref="Pause" /> or <see cref="Resume" /> changed the state.</summary>
    public event EventHandler? StateChanged;

    /// <summary>Pauses the conversion at the next sample.</summary>
    public void Pause()
    {
        if (IsPaused) return;
        _running.Reset();
        StateChanged?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>Continues a paused conversion.</summary>
    public void Resume()
    {
        if (!IsPaused) return;
        _running.Set();
        StateChanged?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>Blocks the calling (worker) thread while paused; cancellation still works while waiting.</summary>
    public void WaitWhilePaused(CancellationToken cancellationToken)
    {
        _running.Wait(cancellationToken);
    }
}
