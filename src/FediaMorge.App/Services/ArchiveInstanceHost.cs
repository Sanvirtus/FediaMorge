// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using Windows.ApplicationModel.Activation;
using FediaMorge.App.Enums;
using FediaMorge.App.Helpers;
using FediaMorge.App.Helpers.Diagnostics;
using Microsoft.UI.Dispatching;
using Microsoft.Windows.AppLifecycle;

namespace FediaMorge.App.Services;

/// <summary>
///     Gathers the items of Explorer's "Add to archive" into one "Compress" window.
/// </summary>
/// <remarks>
///     Selecting 20 files and choosing "Add to archive" starts FediaMorge.exe 20 times, once per file. The first process
///     registers itself under a well-known key (Windows App SDK <see cref="AppInstance" />) and opens the window; every
///     later process forwards its command line to it and exits, so the files land in one list. The key is released
///     when the window closes and the process ends.
/// </remarks>
public sealed class ArchiveInstanceHost
{
    private const string InstanceKey = "FediaMorge.Archiver";
    private DispatcherQueue? _dispatcherQueue;

    private CreateArchiveViewModel? _viewModel;

    /// <summary>
    ///     When a "Compress" window is already running, hands this launch to it and returns true (the caller exits).
    /// </summary>
    public static bool TryForwardToRunningHost()
    {
        var keyInstance = AppInstance.FindOrRegisterForKey(InstanceKey);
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
            DiagnosticLog.Write($"archiver redirect failed, opening a window: {exception.Message}");
            return false;
        }
    }

    /// <summary>Starts accepting forwarded items. Call on the UI thread.</summary>
    public void Start(CreateArchiveViewModel viewModel)
    {
        _viewModel = viewModel;
        _dispatcherQueue = DispatcherQueue.GetForCurrentThread();
        AppInstance.GetCurrent().Activated += OnActivated;
    }

    /// <summary>Runs on a Windows thread; an exception escaping here would terminate the process, so none may.</summary>
    private void OnActivated(object? sender, AppActivationArguments activation)
    {
        try
        {
            if (activation.Kind != ExtendedActivationKind.Launch) return;
            var commandLine = ((ILaunchActivatedEventArgs)activation.Data).Arguments;
            var options = LaunchOptionsParser.Parse(commandLine);
            if (options.Mode != LaunchMode.CreateArchive || options.FilePath is not { } path) return;

            // Items arriving after packing has started are ignored rather than changing the archive being written.
            _dispatcherQueue?.EnqueueGuarded(() =>
            {
                if (_viewModel is { IsIdle: true }) _viewModel.AddSources(new[] { path });
            });
        }
        catch (Exception exception)
        {
            DiagnosticLog.WriteError("archiver activation ignored", exception);
        }
    }
}
