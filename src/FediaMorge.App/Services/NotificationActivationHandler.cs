// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.App.Helpers;
using Microsoft.Windows.AppLifecycle;
using Microsoft.Windows.AppNotifications;

namespace FediaMorge.App.Services;

/// <summary>Reacts to clicks on FediaMorge toasts ("open file" / "show in folder").</summary>
public static class NotificationActivationHandler
{
    /// <summary>
    ///     When Windows started this process because a toast was clicked (after the converter had already exited),
    ///     performs the action and returns true so the caller can exit without showing UI.
    /// </summary>
    public static bool TryHandleLaunchActivation()
    {
        var activation = AppInstance.GetCurrent().GetActivatedEventArgs();
        if (activation.Kind != ExtendedActivationKind.AppNotification) return false;
        Handle((AppNotificationActivatedEventArgs)activation.Data);
        return true;
    }

    /// <summary>Performs the action encoded in the toast arguments.</summary>
    public static void Handle(AppNotificationActivatedEventArgs activation)
    {
        var arguments = activation.Arguments;
        if (!arguments.TryGetValue(AppNotificationService.PathArgument, out var path) || !File.Exists(path)) return;
        arguments.TryGetValue(AppNotificationService.ActionArgument, out var action);

        if (action == AppNotificationService.RevealAction) ShellLauncher.RevealInExplorer(path);
        else ShellLauncher.OpenFile(path);
    }
}
