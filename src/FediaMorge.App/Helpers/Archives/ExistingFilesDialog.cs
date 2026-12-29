// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Archives.Enums;
using FediaMorge.Common.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace FediaMorge.App.Helpers.Archives;

/// <summary>Asks what to do when files with the same names are already in the folder an archive is unpacked into.</summary>
public static class ExistingFilesDialog
{
    /// <summary>The choices in the order shown; the first, which loses nothing, is preselected.</summary>
    private static readonly (ExistingFileAction Action, string TextKey)[] Choices =
    [
        (ExistingFileAction.KeepBoth, "Archive_ExistingKeepBoth"),
        (ExistingFileAction.Replace, "Archive_ExistingReplace"),
        (ExistingFileAction.Skip, "Archive_ExistingSkip")
    ];

    /// <summary>Shows the question; returns null when the user cancels unpacking.</summary>
    public static async Task<ExistingFileAction?> AskAsync(XamlRoot xamlRoot, ElementTheme theme, int existingFileCount)
    {
        var localization = LocalizationService.Instance;
        var options = new RadioButtons { SelectedIndex = 0 };
        foreach (var (_, textKey) in Choices) options.Items.Add(localization.Get(textKey));
        var question = new TextBlock
        {
            Text = localization.Format("Archive_ExistingMessage", existingFileCount), TextWrapping = TextWrapping.Wrap
        };
        var dialog = new ContentDialog
        {
            XamlRoot = xamlRoot,
            Title = localization.Get("Archive_ExistingTitle"),
            Content = new StackPanel { Spacing = 12, Children = { question, options } },
            PrimaryButtonText = localization.Get("Common_OK"),
            CloseButtonText = localization.Get("Common_Cancel"),
            DefaultButton = ContentDialogButton.Primary,
            RequestedTheme = theme,
            FlowDirection = localization.IsRightToLeft ? FlowDirection.RightToLeft : FlowDirection.LeftToRight
        };
        return await dialog.ShowAsync() == ContentDialogResult.Primary
            ? Choices[Math.Max(0, options.SelectedIndex)].Action
            : null;
    }
}
