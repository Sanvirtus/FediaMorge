// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.App.Helpers.Chrome;
using FediaMorge.App.Helpers.Skins;
using FediaMorge.App.Services;
using FediaMorge.App.ViewModels.Conversion;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace FediaMorge.App.Views.Conversion;

/// <summary>
///     Compact progress window for conversions started from the Explorer menu (like a file-copy dialog):
///     per-file progress, time estimates, pause/cancel, and "open" once done.
/// </summary>
public sealed partial class ConversionQueueWindow : Window
{
    private const int InitialWidth = 600;
    private const int InitialHeight = 440;
    private static readonly TimeSpan CancellationCleanupTimeout = TimeSpan.FromSeconds(5);
    private static readonly TimeSpan CleanupPollInterval = TimeSpan.FromMilliseconds(100);

    private readonly AppServices _services;
    private readonly TaskbarProgress _taskbar;
    private bool _isCloseConfirmed;

    /// <summary>Creates the window.</summary>
    public ConversionQueueWindow(AppServices services)
    {
        _services = services;
        ViewModel = new ConversionQueueViewModel(services);
        InitializeComponent();
        Title = services.Localization.Get("Queue_Title");
        WindowHelper.ConfigureChrome(this, WindowTitleBar, InitialWidth, InitialHeight, nameof(ConversionQueueWindow),
            services.Settings);
        SkinWindowDecorator.Attach(this, services.Skins, services.Settings);

        _taskbar = new TaskbarProgress(this);
        ViewModel.PropertyChanged += (_, args) =>
        {
            if (args.PropertyName is nameof(ConversionQueueViewModel.OverallProgress)
                or nameof(ConversionQueueViewModel.TaskbarState))
                _taskbar.Show(ViewModel.OverallProgress / 100, ViewModel.TaskbarState);
        };
        ViewModel.AllFinished += (_, _) => OnAllFinished();
        AppWindow.Closing += OnClosing;
    }

    public ConversionQueueViewModel ViewModel { get; }

    /// <summary>Everything succeeded and the user wants it: say so in a notification and close.</summary>
    private void OnAllFinished()
    {
        if (!ViewModel.CloseWhenFinished || ViewModel.HasFailures) return;
        var completed = ViewModel.Jobs.Where(job => job.IsCompleted).ToList();
        if (completed.Count > 0) _services.Notifications.ShowBatchCompleted(completed.Count, completed[^1].OutputPath!);
        _isCloseConfirmed = true;
        Close();
    }

    /// <summary>Closing while files are still converting asks first, then stops them.</summary>
    private async void OnClosing(AppWindow sender, AppWindowClosingEventArgs args)
    {
        if (_isCloseConfirmed || !ViewModel.HasUnfinishedJobs) return;
        args.Cancel = true;

        var localization = _services.Localization;
        var dialog = new ContentDialog
        {
            XamlRoot = Content.XamlRoot,
            Title = localization.Get("Queue_ConfirmTitle"),
            Content = localization.Format("Queue_ConfirmMessage", ViewModel.Jobs.Count(job => job.IsUnfinished)),
            PrimaryButtonText = localization.Get("Queue_ConfirmStop"),
            CloseButtonText = localization.Get("Queue_ConfirmKeep"),
            DefaultButton = ContentDialogButton.Close,
            RequestedTheme = ((FrameworkElement)Content).ActualTheme
        };

        if (await dialog.ShowAsync() != ContentDialogResult.Primary) return;
        ViewModel.CancelAll();
        await WaitForCancellationCleanupAsync();
        _isCloseConfirmed = true;
        Close();
    }

    /// <summary>Gives cancelled conversions a moment to delete their temporary files before the process exits.</summary>
    private async Task WaitForCancellationCleanupAsync()
    {
        var deadline = DateTime.UtcNow + CancellationCleanupTimeout;
        while (ViewModel.HasUnfinishedJobs && DateTime.UtcNow < deadline) await Task.Delay(CleanupPollInterval);
    }
}
