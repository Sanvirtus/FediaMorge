// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.Json;
using FediaMorge.App.Helpers;
using FediaMorge.App.Helpers.Chrome;
using FediaMorge.App.Helpers.Diagnostics;
using FediaMorge.App.Helpers.Music;
using FediaMorge.App.Services;
using FediaMorge.App.ViewModels.Skins;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace FediaMorge.App.Views.Skins;

/// <summary>The skin gallery section of Settings.</summary>
public sealed partial class SkinGalleryView : UserControl, INotifyPropertyChanged
{
    private static readonly string[] PackageExtensions = [".fmskin", ".zip", ".json"];
    private readonly Window _owner;

    private readonly AppServices _services;
    private string? _errorText;

    /// <summary>Creates the gallery for <paramref name="owner" />'s settings page.</summary>
    public SkinGalleryView(SkinGalleryViewModel viewModel, AppServices services, Window owner)
    {
        ViewModel = viewModel;
        _services = services;
        _owner = owner;
        InitializeComponent();
        Unloaded += (_, _) => viewModel.Detach();
    }

    public SkinGalleryViewModel ViewModel { get; }

    /// <summary>The skin format guide in the repository.</summary>
    public Uri GuideUri { get; } = new(ProductInfo.SourceRepository + "/blob/main/docs/SKINS.md");

    /// <summary>The last install/copy/delete problem, shown under the gallery.</summary>
    public string? ErrorText
    {
        get => _errorText;
        private set
        {
            _errorText = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ErrorText)));
        }
    }

    /// <inheritdoc />
    public event PropertyChangedEventHandler? PropertyChanged;

    /// <summary>x:Bind helper.</summary>
    public Visibility VisibleWhenText(string? text)
    {
        return string.IsNullOrEmpty(text) ? Visibility.Collapsed : Visibility.Visible;
    }

    private void OnSkinClick(object sender, ItemClickEventArgs args)
    {
        if (args.ClickedItem is SkinOptionViewModel option) ViewModel.Select(option);
    }

    private async void OnInstallClick(object sender, RoutedEventArgs e)
    {
        var path = await _services.FilePicker.PickFileAsync(WindowHelper.GetHandle(_owner), PackageExtensions);
        if (path is not null) await RunAsync(() => ViewModel.InstallAsync(path));
    }

    private async void OnCreateCopyClick(object sender, RoutedEventArgs e)
    {
        var name = await MusicDialogs.PromptAsync(XamlRoot, "Skins_CreateCopy", "Skins_NewName",
            ViewModel.ActiveName + " 2");
        if (name is null) return;
        await RunAsync(async () => ShellLauncher.OpenFile(await ViewModel.CreateCopyAsync(name)));
    }

    private void OnOpenFolderClick(object sender, RoutedEventArgs e)
    {
        Directory.CreateDirectory(ViewModel.SkinsDirectory);
        ShellLauncher.OpenFile(ViewModel.SkinsDirectory);
    }

    private async void OnDeleteClick(object sender, RoutedEventArgs e)
    {
        var message = _services.Localization.Format("Skins_DeleteConfirm", ViewModel.ActiveName);
        if (await MusicDialogs.ConfirmAsync(XamlRoot, "Skins_Delete", message))
        {
            await RunAsync(() =>
            {
                ViewModel.DeleteActive();
                return Task.CompletedTask;
            });
        }
    }

    /// <summary>Shows what went wrong (a broken skin.json, a locked file) instead of failing silently.</summary>
    private async Task RunAsync(Func<Task> action, [CallerMemberName] string? caller = null)
    {
        ErrorText = null;
        try
        {
            await action();
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException
                                              or InvalidDataException or JsonException or InvalidOperationException)
        {
            DiagnosticLog.WriteError($"skin action {caller} failed", exception);
            ErrorText = exception.Message;
        }
    }
}
