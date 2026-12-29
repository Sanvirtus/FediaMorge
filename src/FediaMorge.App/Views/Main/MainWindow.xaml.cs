// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.App.Helpers.Chrome;
using FediaMorge.App.Helpers.Diagnostics;
using FediaMorge.App.Helpers.Skins;
using FediaMorge.App.ViewModels.Main;
using FediaMorge.App.Views.Archives;
using FediaMorge.App.Views.Conversion;
using FediaMorge.App.Views.Settings;
using Microsoft.UI.Xaml;

namespace FediaMorge.App.Views.Main;

/// <summary>The main window: hosts the shell and opens the conversion and settings windows.</summary>
public sealed partial class MainWindow : Window
{
    private const int InitialWidth = 1200;
    private const int InitialHeight = 780;
    private readonly SkinWindowDecorator _skin = null!;

    private readonly MainViewModel _viewModel;
    private bool _isClosed;
    private SettingsWindow? _settingsWindow;
    private MainShellView _shell = null!;

    /// <summary>Creates the window.</summary>
    public MainWindow(MainViewModel viewModel)
    {
        _viewModel = viewModel;
        InitializeComponent();
        BuildShell();
        WindowHelper.ConfigureChrome(this, _shell.TitleBarElement, InitialWidth, InitialHeight, nameof(MainWindow),
            viewModel.Services.Settings);
        _skin = SkinWindowDecorator.Attach(this, viewModel.Services.Skins, viewModel.Services.Settings);
        _skin.Applied += (_, _) => _shell.ApplySkin(viewModel.Services.Skins.Current);
        _shell.ApplySkin(viewModel.Services.Skins.Current);

        viewModel.OpenFileRequested += async (_, _) => await PickAndOpenAsync();
        viewModel.ConvertRequested += (_, _) =>
            new ConversionWindow(viewModel.Services, viewModel.CurrentFilePath).Activate();
        viewModel.CompressRequested += (_, _) => new CreateArchiveWindow(viewModel.Services, []).Activate();
        viewModel.SettingsRequested += (_, _) => ShowSettings();
        viewModel.Services.Localization.LanguageChanged += OnLanguageChanged;
        Closed += OnClosed;
        InitializeTray();
        InitializeMiniPlayer();
        Closed += (_, _) =>
            viewModel.Music.Shutdown(); // last: the tray and mini player handlers above still use the player
        AppWindow.Changed += (_, change) =>
        {
            if (change.DidPresenterChange) _shell.SetFullScreen(WindowHelper.IsFullScreen(this));
        };
    }

    private void BuildShell()
    {
        // Only the shell is replaced; the skin's painted background underneath stays.
        if (_shell is not null) RootHost.Children.Remove(_shell);
        _shell = new MainShellView(_viewModel, this);
        RootHost.Children.Add(_shell);
    }

    /// <summary>A new shell for another language; playback and open files live in the view models and continue.</summary>
    private void RebuildShell()
    {
        BuildShell();
        WindowHelper.SetTitleBar(this, _shell.TitleBarElement);
        _shell.SetFullScreen(WindowHelper.IsFullScreen(this));
    }

    /// <summary>
    ///     Closing the main window ends the app: the settings window closes too, and the services (which outlive the
    ///     window) stop calling back into it. Queued callbacks check <see cref="_isClosed" />.
    /// </summary>
    private void OnClosed(object sender, WindowEventArgs args)
    {
        _isClosed = true;
        _viewModel.Services.Localization.LanguageChanged -= OnLanguageChanged;
        _viewModel.VideoPlayer.Close();
        _viewModel.Services.Archives.DeleteViewingFiles();
        _settingsWindow?.Close();
    }

    private void OnLanguageChanged(object? sender, EventArgs args)
    {
        DispatcherQueue.EnqueueGuarded(RebuildForLanguage);
    }

    private void RebuildForLanguage()
    {
        if (_isClosed) return;
        RebuildShell();
        _skin.Refresh();
        _shell.ApplySkin(_viewModel.Services.Skins.Current);
        _shell.SetFullScreen(WindowHelper.IsFullScreen(this));
    }

    private async Task PickAndOpenAsync()
    {
        var path = await _viewModel.Services.FilePicker.PickMediaFileAsync(WindowHelper.GetHandle(this));
        if (path is not null) await _viewModel.OpenFileAsync(path);
    }

    private void ShowSettings()
    {
        if (_settingsWindow is null)
        {
            _settingsWindow = new SettingsWindow(_viewModel.Services);
            _settingsWindow.Closed += (_, _) => _settingsWindow = null;
        }

        _settingsWindow.Activate();
    }
}
