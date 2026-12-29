// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.App.Enums;
using FediaMorge.App.Helpers;
using FediaMorge.App.Helpers.Diagnostics;
using FediaMorge.App.Models;
using FediaMorge.App.Services;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using WinRT;

namespace FediaMorge.App;

/// <summary>
///     Custom entry point (the XAML-generated Main is disabled) so that forwarded context-menu launches and installer
///     commands can finish without creating any UI.
/// </summary>
public static class Program
{
    private const int FailureExitCode = 1;

    /// <summary>Dispatches on the launch mode.</summary>
    [STAThread]
    public static int Main(string[] args)
    {
        ErrorReporter.Install();
        ComWrappersSupport.InitializeComWrappers();
        var notifications = new AppNotificationService();
        notifications.Initialize();
        try
        {
            if (NotificationActivationHandler.TryHandleLaunchActivation()) return 0;

            var options = LaunchOptionsParser.Parse(args);
            return options.Mode switch
            {
                // Forwarded to an already open progress window, or this process opens one (see App.OnLaunched).
                LaunchMode.BackgroundConversion => BackgroundConversionHost.TryForwardToRunningHost()
                    ? 0
                    : RunInteractive(options, notifications),
                // "Add to archive" on many items: they gather in the one "Compress" window.
                LaunchMode.CreateArchive => ArchiveInstanceHost.TryForwardToRunningHost()
                    ? 0
                    : RunInteractive(options, notifications),
                LaunchMode.RegisterShell => RunWithoutUi(services => RunShellCommand(services, true), notifications),
                LaunchMode.UnregisterShell => RunWithoutUi(services => RunShellCommand(services, false), notifications),
                // Songs opened while a window is open join its playlist instead of starting another player.
                _ => MusicInstanceHost.TryForwardToRunningPlayer(options) ? 0 : RunInteractive(options, notifications)
            };
        }
        finally
        {
            DiagnosticLog.Write("exiting: unregistering notifications");
            notifications.Shutdown();
            DiagnosticLog.Write("exited cleanly");
        }
    }

    /// <summary>Runs headless work on the thread pool; the STA main thread only waits.</summary>
    private static int RunWithoutUi(Func<AppServices, Task<int>> work, AppNotificationService notifications)
    {
        return Task.Run(async () => await work(await AppServices.CreateAsync(notifications))).GetAwaiter().GetResult();
    }

    private static Task<int> RunShellCommand(AppServices services, bool register)
    {
        try
        {
            if (register) services.ShellMenu.Register();
            else services.Shell.Unregister();
            return Task.FromResult(0);
        }
        catch (Exception exception)
        {
            DiagnosticLog.WriteError("Explorer menu command", exception);
            return Task.FromResult(FailureExitCode);
        }
    }

    private static int RunInteractive(LaunchOptions options, AppNotificationService notifications)
    {
        ErrorReporter.ShowsMessages = true;
        Application.Start(initializationParameters =>
        {
            SynchronizationContext.SetSynchronizationContext(
                new GuardedSynchronizationContext(DispatcherQueue.GetForCurrentThread()));
            _ = new App(options, notifications);
        });
        return 0;
    }
}
