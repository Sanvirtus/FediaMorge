// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.App.Interfaces.Interop;
using Microsoft.UI.Xaml;

namespace FediaMorge.App.Helpers.Chrome;

/// <summary>Shows conversion progress on the window's taskbar button (green bar; yellow while paused).</summary>
public sealed class TaskbarProgress
{
    private const ulong ProgressScale = 1000; // tenths of a percent
    private static readonly Guid TaskbarListClassId = new("56FDF344-FD6D-11d0-958A-006097C9A090");
    private readonly ITaskbarList3? _taskbar;

    private readonly nint _windowHandle;

    /// <summary>Connects to the taskbar button of <paramref name="window" />.</summary>
    public TaskbarProgress(Window window)
    {
        _windowHandle = WindowHelper.GetHandle(window);
        try
        {
            var taskbarType = Type.GetTypeFromCLSID(TaskbarListClassId)!;
            _taskbar = (ITaskbarList3)Activator.CreateInstance(taskbarType)!;
            _taskbar.HrInit();
        }
        catch (Exception)
        {
            _taskbar = null; // e.g. no taskbar (Windows Server Core); progress simply isn't shown there
        }
    }

    /// <summary>Shows <paramref name="fraction" /> (0..1) in the given state.</summary>
    public void Show(double fraction, TaskbarProgressState state)
    {
        if (_taskbar is null) return;
        _taskbar.SetProgressState(_windowHandle, (int)state);
        if (state is TaskbarProgressState.Normal or TaskbarProgressState.Paused or TaskbarProgressState.Error)
        {
            _taskbar.SetProgressValue(_windowHandle, (ulong)(Math.Clamp(fraction, 0, 1) * ProgressScale),
                ProgressScale);
        }
    }

    /// <summary>Removes the progress indicator.</summary>
    public void Clear()
    {
        _taskbar?.SetProgressState(_windowHandle, (int)TaskbarProgressState.None);
    }
}
