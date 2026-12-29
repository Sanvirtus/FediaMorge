// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Security;
using FediaMorge.App.Enums;
using FediaMorge.App.Helpers.Diagnostics;
using FediaMorge.App.Models;
using FediaMorge.App.Services;
using FediaMorge.App.ViewModels.Main;
using FediaMorge.App.Views.Archives;
using FediaMorge.App.Views.Conversion;
using FediaMorge.App.Views.Main;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;

namespace FediaMorge.App;

/// <summary>
///     The WinUI application object: the main window, the progress window for Explorer-menu conversions, or the
///     "Compress" window for Explorer's "Add to archive".
/// </summary>
public partial class App : Application
{
    private readonly MusicInstanceHost _musicHost = new();
    private readonly AppNotificationService _notifications;
    private readonly LaunchOptions _options;
    private Window? _window;

    /// <summary>Creates the application.</summary>
    public App(LaunchOptions options, AppNotificationService notifications)
    {
        _options = options;
        _notifications = notifications;
        InitializeComponent();
        var dispatcherQueue = DispatcherQueue.GetForCurrentThread();
        ErrorReporter.Handler = exception =>
        {
            if (dispatcherQueue.HasThreadAccess) OnUnexpectedError(exception);
            else dispatcherQueue.EnqueueGuarded(() => OnUnexpectedError(exception));
        };
        UnhandledException += (_, args) =>
        {
            args.Handled = true; // never lose the user's session to a stray UI exception
            OnUnexpectedError(args.Exception);
        };
    }

    /// <summary>
    ///     With a window open the app keeps running and shows the error there. Without one it could only linger
    ///     invisibly, so it says what happened and closes.
    /// </summary>
    private void OnUnexpectedError(Exception exception)
    {
        if (_window is { Content: FrameworkElement { XamlRoot: not null } } window)
        {
            _ = ErrorReporter.ReportAsync(exception, window);
            return;
        }

        ErrorReporter.ReportFatal(exception);
        Exit();
    }

    /// <inheritdoc />
    protected override async void OnLaunched(LaunchActivatedEventArgs args)
    {
        var services = await AppServices.CreateAsync(_notifications);
        services.Skins.Initialize();
        if (_options.Mode == LaunchMode.BackgroundConversion)
        {
            ShowConversionQueue(services);
            return;
        }

        if (_options.Mode == LaunchMode.CreateArchive)
        {
            ShowCreateArchive(services);
            return;
        }

        TryRefreshShellMenu(services);
        var viewModel = new MainViewModel(services);
        var mainWindow = new MainWindow(viewModel);
        _window = mainWindow;
        mainWindow.Activate();
        _musicHost.Start(viewModel, mainWindow.BringToFront);
        if (_options.Mode == LaunchMode.ExtractArchive && _options.FilePath is not null)
            await viewModel.ExtractHereAsync(_options.FilePath);
        else if (_options.FilePath is not null) await viewModel.OpenFileAsync(_options.FilePath);
    }

    private static void TryRefreshShellMenu(AppServices services)
    {
        try
        {
            services.ShellMenu.RefreshIfOutdated();
        }
        catch (Exception exception) when (exception is UnauthorizedAccessException or IOException or SecurityException)
        {
            // A locked-down registry must not stop the app from opening; Settings can retry later.
        }
    }

    /// <summary>Explorer-menu launch: a compact progress window that also receives files from later launches.</summary>
    private void ShowConversionQueue(AppServices services)
    {
        var queueWindow = new ConversionQueueWindow(services);
        new BackgroundConversionHost().Start(queueWindow.ViewModel, _options);
        queueWindow.Closed += (_, _) => Exit();
        _window = queueWindow;
        queueWindow.Activate();
    }

    /// <summary>Explorer "Add to archive": the "Compress" window, which also receives the items of later launches.</summary>
    private void ShowCreateArchive(AppServices services)
    {
        var window = new CreateArchiveWindow(services, new[] { _options.FilePath! });
        new ArchiveInstanceHost().Start(window.ViewModel);
        window.Closed += (_, _) => Exit();
        _window = window;
        window.Activate();
    }
}
