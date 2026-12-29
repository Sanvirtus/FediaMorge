// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using Avalonia.Controls;
using Avalonia.Interactivity;
using FediaMorge.Common.Helpers;
using FediaMorge.Common.Services;
using FediaMorge.Desktop.Helpers;

namespace FediaMorge.Desktop.Views;

/// <summary>Converts a picture, a video or a sound file.</summary>
public sealed partial class ConvertView : UserControl
{
    /// <summary>Creates the view.</summary>
    public ConvertView()
    {
        InitializeComponent();
    }

    private ConversionViewModel Conversion => (ConversionViewModel)DataContext!;

    private async void OnBrowseInputClick(object? sender, RoutedEventArgs args)
    {
        var path = await FileDialogs.OpenAsync(this, LocalizationService.Instance.Get("Convert_Input"),
        [
            .. MediaFormats.ImageInputExtensions, .. MediaFormats.VideoInputExtensions,
            .. MediaFormats.AudioInputExtensions
        ]);
        if (path is not null) await Conversion.LoadInputAsync(path);
    }

    private async void OnBrowseOutputClick(object? sender, RoutedEventArgs args)
    {
        if (Conversion.InputPath is not { } input || Conversion.SelectedTargetIndex < 0) return;
        var target = Conversion.Targets[Conversion.SelectedTargetIndex];
        var name = Path.GetFileName(OutputPathHelper.GetConvertedPath(input, target.Extension));
        var path = await FileDialogs.SaveAsync(this, name, target.DisplayName, target.Extension);
        if (path is not null) Conversion.OutputPath = path;
    }
}
