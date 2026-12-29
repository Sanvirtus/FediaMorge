// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.App.Helpers.Chrome;
using FediaMorge.App.Helpers.Diagnostics;
using FediaMorge.App.Helpers.Skins;
using FediaMorge.App.Services;
using FediaMorge.App.ViewModels.Settings;
using Microsoft.UI.Xaml;

namespace FediaMorge.App.Views.Settings;

/// <summary>The settings window; its content is rebuilt when the UI language changes.</summary>
public sealed partial class SettingsWindow : Window
{
    private const int InitialWidth = 880;
    private const int InitialHeight = 900;

    private readonly AppServices _services;
    private readonly SkinWindowDecorator _skin = null!;
    private bool _isClosed;

    /// <summary>Creates the window.</summary>
    public SettingsWindow(AppServices services)
    {
        _services = services;
        InitializeComponent();
        BuildContent();
        WindowHelper.ConfigureChrome(this, WindowTitleBar, InitialWidth, InitialHeight, nameof(SettingsWindow),
            services.Settings);
        _skin = SkinWindowDecorator.Attach(this, services.Skins, services.Settings);

        EventHandler languageChanged = (_, _) => DispatcherQueue.EnqueueGuarded(() =>
        {
            if (_isClosed) return;
            BuildContent();
            _skin.Refresh();
        });
        services.Localization.LanguageChanged += languageChanged;
        // Callbacks queued just before closing must not touch this closed window (WinUI remembers such errors and
        // terminates the process when the app exits).
        Closed += (_, _) =>
        {
            _isClosed = true;
            services.Localization.LanguageChanged -= languageChanged;
        };
    }

    private void BuildContent()
    {
        Title = _services.Localization.Get("Settings_Title");
        WindowTitleBar.Text = Title;
        ContentHost.Content = new SettingsView(new SettingsViewModel(_services), _services, this);
    }
}
