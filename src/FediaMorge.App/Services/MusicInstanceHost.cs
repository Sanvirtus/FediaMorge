// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using Windows.ApplicationModel.Activation;
using FediaMorge.App.Enums;
using FediaMorge.App.Helpers;
using FediaMorge.App.Helpers.Diagnostics;
using FediaMorge.App.Models;
using FediaMorge.App.ViewModels.Main;
using FediaMorge.Common.Helpers;
using Microsoft.UI.Dispatching;
using Microsoft.Windows.AppLifecycle;

namespace FediaMorge.App.Services;

/// <summary>
///     Sends songs opened from Explorer to the FediaMorge window that is already open, like a music player should.
/// </summary>
/// <remarks>
///     Selecting ten songs and choosing "Open in FediaMorge" starts FediaMorge.exe ten times. The first interactive
///     process registers itself under a well-known key (Windows App SDK <see cref="AppInstance" />); later launches for
///     audio or playlist files forward their command line to it and exit, so the songs join one playlist instead of
///     playing in ten windows at once. Images and videos still open in a window of their own.
/// </remarks>
public sealed class MusicInstanceHost
{
    private const string InstanceKey = "FediaMorge.Player";
    private Action? _bringToFront;
    private DispatcherQueue? _dispatcherQueue;

    private MainViewModel? _viewModel;

    /// <summary>
    ///     Registers this process as the player when none is running. Returns true when the launch was handed to the
    ///     running player instead (the caller exits).
    /// </summary>
    public static bool TryForwardToRunningPlayer(LaunchOptions options)
    {
        var keyInstance = AppInstance.FindOrRegisterForKey(InstanceKey);
        if (keyInstance.IsCurrent || !IsMusicFile(options.FilePath)) return false;

        try
        {
            // Redirect from a worker thread: the STA main thread must not block on this call.
            Task.Run(() => keyInstance.RedirectActivationToAsync(AppInstance.GetCurrent().GetActivatedEventArgs())
                .AsTask()).GetAwaiter().GetResult();
            return true;
        }
        catch (Exception exception)
        {
            DiagnosticLog.Write($"player redirect failed, opening a window: {exception.Message}");
            return false;
        }
    }

    /// <summary>Starts accepting forwarded songs. Call on the UI thread once the main window exists.</summary>
    public void Start(MainViewModel viewModel, Action bringToFront)
    {
        _viewModel = viewModel;
        _bringToFront = bringToFront;
        _dispatcherQueue = DispatcherQueue.GetForCurrentThread();
        AppInstance.GetCurrent().Activated += OnActivated;
    }

    private static bool IsMusicFile(string? path)
    {
        return path is not null && MediaFormats.DetectKind(path) is MediaKind.Audio or MediaKind.Playlist;
    }

    /// <summary>Runs on a Windows thread; an exception escaping here would terminate the process, so none may.</summary>
    private void OnActivated(object? sender, AppActivationArguments activation)
    {
        try
        {
            if (activation.Kind != ExtendedActivationKind.Launch) return;
            var commandLine = ((ILaunchActivatedEventArgs)activation.Data).Arguments;
            var options = LaunchOptionsParser.Parse(commandLine);
            if (options.Mode != LaunchMode.Interactive || !IsMusicFile(options.FilePath)) return;

            _dispatcherQueue?.EnqueueGuarded(() =>
            {
                _bringToFront?.Invoke();
                _viewModel?.AddMusicFromExplorerAsync(options.FilePath!).ReportFailure();
            });
        }
        catch (Exception exception)
        {
            DiagnosticLog.WriteError("player activation ignored", exception);
        }
    }
}
