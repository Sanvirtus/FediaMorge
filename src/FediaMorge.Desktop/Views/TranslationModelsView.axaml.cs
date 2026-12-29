// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using Avalonia.Controls;
using Avalonia.Interactivity;
using FediaMorge.Desktop.Helpers;

namespace FediaMorge.Desktop.Views;

/// <summary>Downloads and removes the offline translation models.</summary>
public sealed partial class TranslationModelsView : UserControl
{
    /// <summary>Creates the view.</summary>
    public TranslationModelsView()
    {
        InitializeComponent();
    }

    private TranslationModelsViewModel Models => (TranslationModelsViewModel)DataContext!;

    private void OnOpenFolderClick(object? sender, RoutedEventArgs args)
    {
        Directory.CreateDirectory(Models.ModelsDirectory);
        FileManager.Open(Models.ModelsDirectory);
    }

    private async void OnDownloadAllClick(object? sender, RoutedEventArgs args)
    {
        var pairs = Models.MissingPairs();
        if (pairs.Count == 0 || await PromptWindow.ConfirmAsync(this, "Settings_DownloadAll",
                Models.DownloadAllQuestion(pairs)))
            await Models.DownloadAllAsync(pairs);
    }
}
