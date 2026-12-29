// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Runtime.InteropServices;
using FediaMorge.App.Helpers.Chrome;
using FediaMorge.App.Interfaces;
using FediaMorge.App.Models;
using FediaMorge.Common.Services;

namespace FediaMorge.App.Services;

/// <summary>
///     Notification-area icon built directly on Shell_NotifyIcon. Its mouse messages are delivered to the main window,
///     which is subclassed (SetWindowSubclass) to catch them; the context menu is a native popup menu, so it looks and
///     behaves like every other tray menu in Windows.
/// </summary>
public sealed class TrayIconService : ITrayIconService
{
    private const uint IconId = 1;
    private const nuint SubclassId = 0x464D; // "FM": identifies Fedia Morge's subclass on the window
    private const uint CallbackMessage = TrayNativeMethods.ApplicationMessage + 1;
    private const string IconRelativePath = @"Assets\FediaMorge.ico";
    private const nint LowWordMask = 0xFFFF;

    private const int PlayPauseCommandId = 1;
    private const int PreviousCommandId = 2;
    private const int NextCommandId = 3;
    private const int OpenCommandId = 4;
    private const int ExitCommandId = 5;
    private const int MiniPlayerCommandId = 6;
    private readonly Func<bool> _isPlaying;

    private readonly WindowSubclassProcedure
        _subclassProcedure; // kept in a field so the GC never frees the native callback

    private readonly uint _taskbarCreatedMessage;

    private readonly nint _windowHandle;
    private nint _iconHandle;
    private bool _isDisposed;
    private string _tooltip = string.Empty;

    /// <summary>
    ///     Creates the (hidden) icon for <paramref name="windowHandle" />; <paramref name="isPlaying" /> labels the
    ///     play/pause item.
    /// </summary>
    public TrayIconService(nint windowHandle, Func<bool> isPlaying)
    {
        _windowHandle = windowHandle;
        _isPlaying = isPlaying;
        _subclassProcedure = OnWindowMessage;
        _taskbarCreatedMessage =
            TrayNativeMethods.RegisterWindowMessage("TaskbarCreated"); // sent when Explorer restarts
        TrayNativeMethods.SetWindowSubclass(windowHandle, _subclassProcedure, SubclassId, 0);
    }

    /// <inheritdoc />
    public bool IsVisible { get; private set; }

    /// <inheritdoc />
    public event EventHandler? OpenRequested;

    /// <inheritdoc />
    public event EventHandler? PlayPauseRequested;

    /// <inheritdoc />
    public event EventHandler? NextRequested;

    /// <inheritdoc />
    public event EventHandler? PreviousRequested;

    /// <inheritdoc />
    public event EventHandler? MiniPlayerRequested;

    /// <inheritdoc />
    public event EventHandler? ExitRequested;

    /// <inheritdoc />
    public void Show(string tooltip)
    {
        _tooltip = tooltip;
        if (_iconHandle == 0) _iconHandle = LoadSmallIcon();
        var data = CreateData();
        IsVisible = TrayNativeMethods.ShellNotifyIcon(TrayNativeMethods.AddIcon, ref data)
                    || TrayNativeMethods.ShellNotifyIcon(TrayNativeMethods.ModifyIcon, ref data);
    }

    /// <inheritdoc />
    public void UpdateTooltip(string tooltip)
    {
        _tooltip = tooltip;
        if (!IsVisible) return;
        var data = CreateData();
        TrayNativeMethods.ShellNotifyIcon(TrayNativeMethods.ModifyIcon, ref data);
    }

    /// <inheritdoc />
    public void Hide()
    {
        if (!IsVisible) return;
        var data = CreateData();
        TrayNativeMethods.ShellNotifyIcon(TrayNativeMethods.DeleteIcon, ref data);
        IsVisible = false;
    }

    /// <inheritdoc />
    public void Dispose()
    {
        if (_isDisposed) return;
        _isDisposed = true;
        Hide();
        TrayNativeMethods.RemoveWindowSubclass(_windowHandle, _subclassProcedure, SubclassId);
        if (_iconHandle != 0) TrayNativeMethods.DestroyIcon(_iconHandle);
        _iconHandle = 0;
    }

    private NotifyIconData CreateData()
    {
        var maximumTooltipLength = NotifyIconData.TooltipCapacity - 1; // room for the terminating zero
        return new NotifyIconData
        {
            StructureSize = Marshal.SizeOf<NotifyIconData>(),
            WindowHandle = _windowHandle,
            IconId = IconId,
            Flags = TrayNativeMethods.MessageFlag | TrayNativeMethods.IconFlag | TrayNativeMethods.TooltipFlag,
            CallbackMessage = CallbackMessage,
            IconHandle = _iconHandle,
            Tooltip = _tooltip.Length > maximumTooltipLength ? _tooltip[..maximumTooltipLength] : _tooltip,
            Info = string.Empty,
            InfoTitle = string.Empty
        };
    }

    private static nint LoadSmallIcon()
    {
        return TrayNativeMethods.LoadImage(
            0,
            Path.Combine(AppContext.BaseDirectory, IconRelativePath),
            TrayNativeMethods.IconImage,
            TrayNativeMethods.GetSystemMetrics(TrayNativeMethods.SmallIconWidthMetric),
            TrayNativeMethods.GetSystemMetrics(TrayNativeMethods.SmallIconHeightMetric),
            TrayNativeMethods.LoadFromFile);
    }

    private nint OnWindowMessage(nint windowHandle, uint message, nint wordParameter, nint longParameter,
        nuint subclassId, nuint referenceData)
    {
        if (message == CallbackMessage)
        {
            var mouseMessage = (uint)(longParameter & LowWordMask); // the low word carries the mouse message
            if (mouseMessage == TrayNativeMethods.LeftButtonUpMessage) OpenRequested?.Invoke(this, EventArgs.Empty);
            else if (mouseMessage is TrayNativeMethods.RightButtonUpMessage or TrayNativeMethods.ContextMenuMessage)
                ShowMenu();
            return 0;
        }

        if (message == _taskbarCreatedMessage && IsVisible) Show(_tooltip); // Explorer restarted: add the icon again
        return TrayNativeMethods.DefSubclassProc(windowHandle, message, wordParameter, longParameter);
    }

    private void ShowMenu()
    {
        var localization = LocalizationService.Instance;
        var menu = TrayNativeMethods.CreatePopupMenu();
        AddItem(menu, PlayPauseCommandId, localization.Get(_isPlaying() ? "Tray_Pause" : "Tray_Play"));
        AddItem(menu, PreviousCommandId, localization.Get("Music_Previous"));
        AddItem(menu, NextCommandId, localization.Get("Music_Next"));
        TrayNativeMethods.AppendMenu(menu, TrayNativeMethods.SeparatorItem, 0, null);
        AddItem(menu, MiniPlayerCommandId, localization.Get("Music_MiniPlayer"));
        AddItem(menu, OpenCommandId, localization.Get("Tray_Open"));
        AddItem(menu, ExitCommandId, localization.Get("Tray_Exit"));

        TrayNativeMethods.GetCursorPos(out var cursor);
        TrayNativeMethods
            .SetForegroundWindow(_windowHandle); // otherwise the menu does not close when clicking elsewhere
        var command = TrayNativeMethods.TrackPopupMenuEx(menu,
            TrayNativeMethods.ReturnCommand | TrayNativeMethods.RightButtonTracking, cursor.X, cursor.Y, _windowHandle,
            0);
        TrayNativeMethods.PostMessage(_windowHandle, TrayNativeMethods.NullMessage, 0, 0);
        TrayNativeMethods.DestroyMenu(menu);
        RaiseCommand(command);
    }

    private static void AddItem(nint menu, int commandId, string label)
    {
        TrayNativeMethods.AppendMenu(menu, TrayNativeMethods.StringItem, (nuint)commandId, label);
    }

    private void RaiseCommand(int command)
    {
        var handler = command switch
        {
            PlayPauseCommandId => PlayPauseRequested,
            PreviousCommandId => PreviousRequested,
            NextCommandId => NextRequested,
            OpenCommandId => OpenRequested,
            ExitCommandId => ExitRequested,
            MiniPlayerCommandId => MiniPlayerRequested,
            _ => null
        };
        handler?.Invoke(this, EventArgs.Empty);
    }
}
