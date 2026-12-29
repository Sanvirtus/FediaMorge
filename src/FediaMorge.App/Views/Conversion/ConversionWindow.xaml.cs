// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.App.Helpers.Chrome;
using FediaMorge.App.Helpers.Diagnostics;
using FediaMorge.App.Helpers.Skins;
using FediaMorge.App.Services;
using FediaMorge.Common.Helpers;
using FediaMorge.Common.Services;
using Microsoft.UI.Xaml;

namespace FediaMorge.App.Views.Conversion;

/// <summary>Converts one file with full control over format, tracks and subtitle translation.</summary>
public sealed partial class ConversionWindow : Window
{
    private const int InitialWidth = 820;
    private const int InitialHeight = 860;
    private static readonly string[] TrackModeKeys = ["Convert_KeepAll", "Convert_KeepSelected", "Convert_RemoveAll"];

    private readonly AppServices _services;

    /// <summary>Creates the window; <paramref name="initialFile" /> pre-fills the input.</summary>
    public ConversionWindow(AppServices services, string? initialFile)
    {
        _services = services;
        ViewModel = new ConversionViewModel(services);
        InitializeComponent();
        Title = LocalizationService.Instance.Get("Convert_Title");
        LocalizeTrackModes();
        WindowHelper.ConfigureChrome(this, WindowTitleBar, InitialWidth, InitialHeight, nameof(ConversionWindow),
            services.Settings);
        SkinWindowDecorator.Attach(this, services.Skins, services.Settings);
        if (initialFile is not null) ViewModel.LoadInputAsync(initialFile).ReportFailure();

        // Closing the window stops the conversion; the half-written temporary file is removed by the converter.
        Closed += (_, _) => ViewModel.CancelCommand.Execute(null);

        var taskbar = new TaskbarProgress(this);
        ViewModel.PropertyChanged += (_, args) =>
        {
            if (args.PropertyName is nameof(ConversionViewModel.ProgressValue)
                or nameof(ConversionViewModel.TaskbarState))
                taskbar.Show(ViewModel.ProgressValue / 100, ViewModel.TaskbarState);
        };
    }

    public ConversionViewModel ViewModel { get; }

    /// <summary>x:Bind helper.</summary>
    public bool HasText(string? text)
    {
        return !string.IsNullOrEmpty(text);
    }

    /// <summary>
    ///     Fills the "keep all / keep selected / remove all" choices (in <see cref="TrackMode" /> order) with localized
    ///     labels.
    /// </summary>
    private void LocalizeTrackModes()
    {
        var labels = TrackModeKeys.Select(LocalizationService.Instance.Get).ToList();
        foreach (var radioButtons in new[] { AudioModes, SubtitleModes })
        foreach (var label in labels)
            radioButtons.Items.Add(label);
    }

    private async void OnBrowseInput(object sender, RoutedEventArgs e)
    {
        var path = await _services.FilePicker.PickMediaFileAsync(WindowHelper.GetHandle(this));
        if (path is not null) await ViewModel.LoadInputAsync(path);
    }

    private async void OnBrowseOutput(object sender, RoutedEventArgs e)
    {
        if (ViewModel.InputPath is null || ViewModel.SelectedTargetIndex < 0) return;
        var target = ViewModel.Targets[ViewModel.SelectedTargetIndex];
        var suggested = OutputPathHelper.GetConvertedPath(ViewModel.InputPath, target.Extension);
        var path = await _services.FilePicker.PickSaveFileAsync(WindowHelper.GetHandle(this), suggested,
            target.Extension, target.DisplayName);
        if (path is not null) ViewModel.OutputPath = path;
    }
}
