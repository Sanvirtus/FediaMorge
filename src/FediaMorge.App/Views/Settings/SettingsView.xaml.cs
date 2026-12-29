// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.App.Helpers;
using FediaMorge.App.Helpers.Diagnostics;
using FediaMorge.App.Services;
using FediaMorge.App.ViewModels.Settings;
using FediaMorge.App.ViewModels.Skins;
using FediaMorge.App.Views.Skins;
using FediaMorge.Common.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace FediaMorge.App.Views.Settings;

/// <summary>The settings page content.</summary>
public sealed partial class SettingsView : UserControl
{
    private readonly Window _owner;
    private readonly AppServices _services;
    private readonly ISettingsService _settings;

    /// <summary>Creates the view.</summary>
    public SettingsView(SettingsViewModel viewModel, AppServices services, Window owner)
    {
        ViewModel = viewModel;
        _services = services;
        _owner = owner;
        _settings = services.Settings;
        InitializeComponent();
        Navigation.SelectedItem = Navigation.MenuItems.Concat(Navigation.FooterMenuItems).OfType<NavigationViewItem>()
            .FirstOrDefault(item => (string)item.Tag == _settings.Current.SettingsPage) ?? Navigation.MenuItems[0];
    }

    public SettingsViewModel ViewModel { get; }

    /// <summary>Shows the chosen page and remembers it for the next time the window opens.</summary>
    private void OnNavigationSelectionChanged(NavigationView sender, NavigationViewSelectionChangedEventArgs args)
    {
        if (args.SelectedItem is not NavigationViewItem { Tag: string page }) return;
        foreach (var candidate in new[]
                     { GeneralPage, SkinsPage, ShellPage, ConversionPage, TranslationPage, AboutPage })
            candidate.Visibility = candidate.Name == page + "Page" ? Visibility.Visible : Visibility.Collapsed;

        // The gallery renders a preview of every skin, so it is built only when its page is first shown.
        if (page == "Skins" && SkinGalleryHost.Content is null)
            SkinGalleryHost.Content = new SkinGalleryView(new SkinGalleryViewModel(_services.Skins), _services, _owner);

        if (_settings.Current.SettingsPage == page) return;
        _settings.Current.SettingsPage = page;
        _settings.ScheduleSave();
    }

    /// <summary>Asks first: all language models together are many gigabytes.</summary>
    private async void OnDownloadAllModels(object sender, RoutedEventArgs e)
    {
        var models = ViewModel.TranslationModels;
        var pairs = models.MissingPairs();
        var localization = LocalizationService.Instance;
        var dialog = new ContentDialog
        {
            XamlRoot = XamlRoot,
            Title = localization.Get("Settings_DownloadAll"),
            Content = pairs.Count == 0
                ? localization.Get("Settings_DownloadAll_Nothing")
                : models.DownloadAllQuestion(pairs),
            PrimaryButtonText = pairs.Count == 0 ? string.Empty : localization.Get("Settings_Download"),
            CloseButtonText = localization.Get("Common_Cancel"),
            DefaultButton = ContentDialogButton.Close,
            RequestedTheme = ActualTheme
        };
        if (await dialog.ShowAsync() == ContentDialogResult.Primary) await models.DownloadAllAsync(pairs);
    }

    private void OnOpenLogFolder(object sender, RoutedEventArgs e)
    {
        ErrorReporter.OpenLogFolder();
    }

    private void OnOpenThirdPartyLicenses(object sender, RoutedEventArgs e)
    {
        ShellLauncher.RevealInExplorer(ProductInfo.ThirdPartyLicensesDirectory);
    }

    private void OnOpenModelsFolder(object sender, RoutedEventArgs e)
    {
        Directory.CreateDirectory(ViewModel.TranslationModels.ModelsDirectory);
        ShellLauncher.RevealInExplorer(ViewModel.TranslationModels.ModelsDirectory);
    }
}
