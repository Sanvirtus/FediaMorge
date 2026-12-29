// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using FediaMorge.Archives.Enums;
using FediaMorge.Common.Services;

namespace FediaMorge.Desktop.Views;

/// <summary>Asks what to do with files that already exist; the choice that loses nothing is preselected.</summary>
public sealed partial class ExistingFilesWindow : Window
{
    /// <summary>Creates the window.</summary>
    public ExistingFilesWindow()
    {
        InitializeComponent();
    }

    /// <summary>Shows the question; returns null when the user cancels unpacking.</summary>
    public static Task<ExistingFileAction?> AskAsync(Visual owner, int existingFileCount)
    {
        var window = new ExistingFilesWindow();
        window.Question.Text = LocalizationService.Instance.Format("Archive_ExistingMessage", existingFileCount);
        return window.ShowDialog<ExistingFileAction?>((Window)GetTopLevel(owner)!);
    }

    private void OnOkClick(object? sender, RoutedEventArgs args)
    {
        ExistingFileAction? choice = Replace.IsChecked == true ? ExistingFileAction.Replace
            : Skip.IsChecked == true ? ExistingFileAction.Skip : ExistingFileAction.KeepBoth;
        Close(choice);
    }

    private void OnCancelClick(object? sender, RoutedEventArgs args)
    {
        Close(null);
    }
}
