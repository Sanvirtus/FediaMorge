// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using Microsoft.UI.Dispatching;

namespace FediaMorge.App.Helpers.Diagnostics;

/// <summary>
///     Queued work and timers whose errors reach <see cref="ErrorReporter" />. WinUI only reports errors from XAML
///     events; one that leaves a dispatcher callback ends the process at once, without a message or a log entry.
/// </summary>
public static class GuardedDispatcher
{
    /// <summary>Runs <paramref name="action" /> later on the queue's thread.</summary>
    public static void EnqueueGuarded(this DispatcherQueue queue, Action action,
        DispatcherQueuePriority priority = DispatcherQueuePriority.Normal)
    {
        queue.TryEnqueue(priority, () => Run(action));
    }

    /// <summary>Creates a stopped, repeating timer that calls <paramref name="tick" />.</summary>
    public static DispatcherQueueTimer CreateGuardedTimer(this DispatcherQueue queue, TimeSpan interval, Action tick)
    {
        var timer = queue.CreateTimer();
        timer.Interval = interval;
        timer.Tick += (_, _) => Run(tick);
        return timer;
    }

    private static void Run(Action action)
    {
        try
        {
            action();
        }
        catch (Exception exception)
        {
            ErrorReporter.Report(exception);
        }
    }
}
