// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using Windows.ApplicationModel.Activation;
using FediaMorge.App.Enums;
using FediaMorge.App.Helpers;
using FediaMorge.App.Helpers.Diagnostics;
using FediaMorge.App.Models;
using FediaMorge.App.ViewModels.Conversion;
using Microsoft.UI.Dispatching;
using Microsoft.Windows.AppLifecycle;

namespace FediaMorge.App.Services;

/// <summary>
///     Routes conversions started from the Explorer menu into a single progress window.
/// </summary>
/// <remarks>
///     Selecting 20 files and clicking "Convert to ▸ WebP" starts FediaMorge.exe 20 times. The first process registers
///     itself under a well-known key (Windows App SDK <see cref="AppInstance" />) and shows the progress window; every
///     later
///     process forwards its command line to it and exits immediately. The host process ends when its window closes, which
///     also releases the key (calling <c>UnregisterKey</c> after redirected activations makes the Windows App SDK fail
///     fast).
/// </remarks>
public sealed class BackgroundConversionHost
{
    private const string InstanceKey = "FediaMorge.BackgroundConverter";
    private DispatcherQueue? _dispatcherQueue;

    private ConversionQueueViewModel? _queue;

    /// <summary>
    ///     When a progress window is already running, hands this launch to it and returns true (the caller exits).
    ///     If that host is shutting down at this very moment the redirect fails, and this process becomes the host.
    /// </summary>
    public static bool TryForwardToRunningHost()
    {
        var keyInstance = AppInstance.FindOrRegisterForKey(InstanceKey);
        DiagnosticLog.Write($"start: isHost={keyInstance.IsCurrent}");
        if (keyInstance.IsCurrent) return false;

        try
        {
            // Redirect from a worker thread: the STA main thread must not block on this call.
            Task.Run(() => keyInstance.RedirectActivationToAsync(AppInstance.GetCurrent().GetActivatedEventArgs())
                .AsTask()).GetAwaiter().GetResult();
            return true;
        }
        catch (Exception exception)
        {
            DiagnosticLog.Write($"redirect failed, converting here: {exception.Message}");
            return false;
        }
    }

    /// <summary>Queues the first job and starts listening for forwarded launches. Call on the UI thread.</summary>
    public void Start(ConversionQueueViewModel queue, LaunchOptions firstJob)
    {
        _queue = queue;
        _dispatcherQueue = DispatcherQueue.GetForCurrentThread();
        AppInstance.GetCurrent().Activated += OnActivated;
        queue.Enqueue(firstJob.FilePath!, firstJob.FormatId!);
    }

    /// <summary>Runs on a Windows thread; an exception escaping here would terminate the process, so none may.</summary>
    private void OnActivated(object? sender, AppActivationArguments activation)
    {
        try
        {
            if (activation.Kind != ExtendedActivationKind.Launch) return;
            var commandLine = ((ILaunchActivatedEventArgs)activation.Data).Arguments;
            var options = LaunchOptionsParser.Parse(commandLine);
            DiagnosticLog.Write($"forwarded: {options.FilePath} -> {options.FormatId}");
            if (options.Mode == LaunchMode.BackgroundConversion)
                _dispatcherQueue?.EnqueueGuarded(() => _queue?.Enqueue(options.FilePath!, options.FormatId!));
        }
        catch (Exception exception)
        {
            DiagnosticLog.WriteError("activation ignored", exception);
        }
    }
}
