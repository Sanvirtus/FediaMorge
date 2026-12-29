// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Avalonia.Platform.Storage;
using Avalonia.Threading;
using FediaMorge.Desktop.Helpers;
using FediaMorge.Desktop.Services;
using FediaMorge.Desktop.ViewModels;
using FediaMorge.Desktop.Views;

namespace FediaMorge.Desktop;

/// <summary>The application: creates the services and the main window.</summary>
public sealed class App : Application
{
    private MainViewModel? _main;

    /// <inheritdoc />
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    /// <inheritdoc />
    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop) Start(desktop);
        base.OnFrameworkInitializationCompleted();
    }

    private void Start(IClassicDesktopStyleApplicationLifetime desktop)
    {
        var services = DesktopServices.Create();
        new SkinApplier(this, services).Start();
        var main = new MainViewModel(services);
        _main = main;
        Dispatcher.UIThread.UnhandledException += (_, args) =>
        {
            DesktopLog.Write(args.Exception);
            services.ShowError(args.Exception.Message);
            args.Handled = true;
        };
        desktop.MainWindow = new MainWindow(main, services);
        desktop.Exit += (_, _) => services.Close(main);
        if (desktop.Args is { Length: > 0 } arguments) main.OpenPaths(arguments);
        FollowFilesOpenedFromFinder();
    }

    /// <summary>macOS does not pass a double-clicked file as an argument but sends it to the running program.</summary>
    private void FollowFilesOpenedFromFinder()
    {
        if (this.TryGetFeature<IActivatableLifetime>() is not { } lifetime) return;
        lifetime.Activated += (_, args) =>
        {
            if (args is FileActivatedEventArgs files)
                _main?.OpenPaths(files.Files.Select(file => file.TryGetLocalPath()).OfType<string>().ToList());
        };
    }
}
