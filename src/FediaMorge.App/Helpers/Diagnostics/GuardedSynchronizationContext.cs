// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using Microsoft.UI.Dispatching;

namespace FediaMorge.App.Helpers.Diagnostics;

/// <summary>
///     Continues <c>await</c> on the UI thread like WinUI's own context, but hands errors of <c>async void</c> methods
///     to <see cref="ErrorReporter" /> instead of ending the process silently.
/// </summary>
public sealed class GuardedSynchronizationContext(DispatcherQueue dispatcherQueue) : SynchronizationContext
{
    /// <inheritdoc />
    public override void Post(SendOrPostCallback callback, object? state)
    {
        dispatcherQueue.EnqueueGuarded(() => callback(state));
    }

    /// <summary>Not supported, as in WinUI's own context: waiting for the UI thread invites deadlocks.</summary>
    public override void Send(SendOrPostCallback callback, object? state)
    {
        throw new NotSupportedException();
    }

    /// <inheritdoc />
    public override SynchronizationContext CreateCopy()
    {
        return new GuardedSynchronizationContext(dispatcherQueue);
    }
}
