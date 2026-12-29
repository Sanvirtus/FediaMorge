// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.App.Interfaces;
using FediaMorge.Common.Services;
using Microsoft.Windows.AppNotifications;
using Microsoft.Windows.AppNotifications.Builder;

namespace FediaMorge.App.Services;

/// <summary>Toasts built with the Windows App SDK notification APIs.</summary>
public sealed class AppNotificationService : INotificationService
{
    /// <summary>Notification argument naming the action to perform when a toast is clicked.</summary>
    public const string ActionArgument = "action";

    /// <summary>Notification argument holding the output path.</summary>
    public const string PathArgument = "path";

    /// <summary>"Open the converted file".</summary>
    public const string OpenAction = "open";

    /// <summary>"Show the converted file in Explorer".</summary>
    public const string RevealAction = "reveal";

    private const string ProductName = "FediaMorge";

    private bool _isAvailable;

    private static LocalizationService Loc => LocalizationService.Instance;

    /// <inheritdoc />
    public void Initialize()
    {
        try
        {
            AppNotificationManager.Default.NotificationInvoked +=
                (_, arguments) => NotificationActivationHandler.Handle(arguments);
            var iconPath = Path.Combine(AppContext.BaseDirectory, "Assets", "FediaMorge.png");
            AppNotificationManager.Default.Register(ProductName, new Uri(iconPath));
            _isAvailable = true;
        }
        catch (Exception)
        {
            // Notifications are optional: conversions still work when the platform is unavailable.
            _isAvailable = false;
        }
    }

    /// <inheritdoc />
    public void ShowBatchCompleted(int fileCount, string lastOutputPath)
    {
        if (!_isAvailable) return;
        var title = fileCount == 1 ? Loc.Get("Toast_Completed") : Loc.Format("Toast_BatchCompleted", fileCount);
        var notification = new AppNotificationBuilder()
            .AddText(title)
            .AddText(Path.GetFileName(lastOutputPath))
            .AddArgument(ActionArgument, OpenAction)
            .AddArgument(PathArgument, lastOutputPath)
            .AddButton(new AppNotificationButton(Loc.Get("Toast_ShowInFolder"))
                .AddArgument(ActionArgument, RevealAction).AddArgument(PathArgument, lastOutputPath))
            .BuildNotification();
        AppNotificationManager.Default.Show(notification);
    }

    /// <inheritdoc />
    public void Shutdown()
    {
        if (_isAvailable) AppNotificationManager.Default.Unregister();
    }
}
