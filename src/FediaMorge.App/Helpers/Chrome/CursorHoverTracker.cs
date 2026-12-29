// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Runtime.InteropServices;
using Windows.Foundation;
using FediaMorge.App.Helpers.Diagnostics;
using FediaMorge.App.Models;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;

namespace FediaMorge.App.Helpers.Chrome;

/// <summary>
///     Reports where the mouse is over a window's content (in device-independent pixels) while started.
/// </summary>
/// <remarks>
///     Polls the real cursor position instead of listening to pointer events: when an overlay fades in or out,
///     WinUI re-raises a pointer move with the previous position, which made edge-triggered overlays close again
///     immediately. Polling also notices the mouse leaving for another monitor.
/// </remarks>
public sealed partial class CursorHoverTracker
{
    private static readonly TimeSpan PollInterval = TimeSpan.FromMilliseconds(100);
    private readonly FrameworkElement _root;
    private readonly DispatcherQueueTimer _timer;

    private readonly Window _window;
    private Point? _lastPosition;

    /// <summary>Tracks the cursor over <paramref name="root" />, the content of <paramref name="window" />.</summary>
    public CursorHoverTracker(Window window, FrameworkElement root)
    {
        _window = window;
        _root = root;
        _timer = root.DispatcherQueue.CreateGuardedTimer(PollInterval, Poll);
    }

    /// <summary>Raised when the cursor position changes; the point is relative to the root element.</summary>
    public event EventHandler<Point>? Moved;

    /// <summary>Starts polling and reports the current position right away.</summary>
    public void Start()
    {
        _lastPosition = null;
        _timer.Start();
        Poll();
    }

    /// <summary>Stops polling.</summary>
    public void Stop()
    {
        _timer.Stop();
    }

    private void Poll()
    {
        if (!GetCursorPos(out var cursor) || !ScreenToClient(WindowHelper.GetHandle(_window), ref cursor)) return;
        var scale = _root.XamlRoot?.RasterizationScale ?? 1;
        var horizontal = cursor.X / scale;
        if (_root.FlowDirection == FlowDirection.RightToLeft)
            horizontal = _root.ActualWidth - horizontal; // mirrored layout
        var position = new Point(horizontal, cursor.Y / scale);
        if (position == _lastPosition) return;

        _lastPosition = position;
        Moved?.Invoke(this, position);
    }

    [LibraryImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool GetCursorPos(out NativePoint point);

    [LibraryImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool ScreenToClient(nint windowHandle, ref NativePoint point);
}
