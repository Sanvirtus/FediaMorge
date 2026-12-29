// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Common.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace FediaMorge.App.Helpers.Music;

/// <summary>Small Fluent dialogs used by the music player: name prompts, the station editor and confirmations.</summary>
public static class MusicDialogs
{
    private const double FieldWidth = 420;

    private static LocalizationService Localization => LocalizationService.Instance;

    /// <summary>Asks for one line of text; returns null when cancelled or left empty.</summary>
    public static async Task<string?> PromptAsync(XamlRoot xamlRoot, string titleKey, string labelKey,
        string? initialText = null)
    {
        var input = new TextBox
            { Header = Localization.Get(labelKey), Text = initialText ?? string.Empty, Width = FieldWidth };
        input.SelectAll();
        var dialog = CreateDialog(xamlRoot, titleKey, input);
        var result = await dialog.ShowAsync();
        return result == ContentDialogResult.Primary && !string.IsNullOrWhiteSpace(input.Text)
            ? input.Text.Trim()
            : null;
    }

    /// <summary>
    ///     Asks for a stream address and an optional title. The address must be http:// or https://.
    ///     Returns null when cancelled.
    /// </summary>
    public static async Task<(string Address, string? Title)?> PromptForStreamAsync(XamlRoot xamlRoot)
    {
        var address = new TextBox
            { Header = Localization.Get("Music_StreamAddress"), PlaceholderText = "https://", Width = FieldWidth };
        var title = new TextBox { Header = Localization.Get("Music_StreamTitle"), Width = FieldWidth };
        var dialog = CreateDialog(xamlRoot, "Music_AddStream",
            new StackPanel { Spacing = 12, Children = { address, title } });
        address.TextChanged += (_, _) =>
            dialog.IsPrimaryButtonEnabled = PlaylistEntry.IsStreamAddress(address.Text.Trim());
        dialog.IsPrimaryButtonEnabled = false;

        return await dialog.ShowAsync() == ContentDialogResult.Primary ? (address.Text.Trim(), title.Text) : null;
    }

    /// <summary>Edits a radio station (or creates one when <paramref name="station" /> is null); null when cancelled.</summary>
    public static async Task<RadioStation?> EditStationAsync(XamlRoot xamlRoot, RadioStation? station)
    {
        var name = new TextBox
        {
            Header = Localization.Get("Music_StationName"), Text = station?.Name ?? string.Empty, Width = FieldWidth
        };
        var address = new TextBox
        {
            Header = Localization.Get("Music_StreamAddress"), Text = station?.StreamAddress ?? string.Empty,
            PlaceholderText = "https://", Width = FieldWidth
        };
        var genre = new TextBox
        {
            Header = Localization.Get("Music_StationGenre"), Text = station?.Genre ?? string.Empty, Width = FieldWidth
        };
        var description = new TextBox
        {
            Header = Localization.Get("Music_StationDescription"), Text = station?.Description ?? string.Empty,
            Width = FieldWidth, AcceptsReturn = true, TextWrapping = TextWrapping.Wrap, Height = 72
        };
        var fields = new StackPanel { Spacing = 12, Children = { name, address, genre, description } };
        var dialog = CreateDialog(xamlRoot, station is null ? "Music_AddStation" : "Music_EditStation", fields);

        void Validate()
        {
            dialog.IsPrimaryButtonEnabled =
                name.Text.Trim().Length > 0 && PlaylistEntry.IsStreamAddress(address.Text.Trim());
        }

        name.TextChanged += (_, _) => Validate();
        address.TextChanged += (_, _) => Validate();
        Validate();

        if (await dialog.ShowAsync() != ContentDialogResult.Primary) return null;
        return new RadioStation
        {
            Name = name.Text.Trim(),
            StreamAddress = address.Text.Trim(),
            Genre = EmptyToNull(genre.Text),
            Description = EmptyToNull(description.Text)
        };
    }

    /// <summary>Asks a yes/no question; true when confirmed.</summary>
    public static async Task<bool> ConfirmAsync(XamlRoot xamlRoot, string titleKey, string message)
    {
        var dialog = CreateDialog(xamlRoot, titleKey,
            new TextBlock { Text = message, TextWrapping = TextWrapping.Wrap, MaxWidth = FieldWidth });
        dialog.DefaultButton = ContentDialogButton.Close;
        return await dialog.ShowAsync() == ContentDialogResult.Primary;
    }

    private static ContentDialog CreateDialog(XamlRoot xamlRoot, string titleKey, object content)
    {
        return new ContentDialog
        {
            XamlRoot = xamlRoot,
            Title = Localization.Get(titleKey),
            Content = content,
            PrimaryButtonText = Localization.Get("Common_OK"),
            CloseButtonText = Localization.Get("Common_Cancel"),
            DefaultButton = ContentDialogButton.Primary,
            RequestedTheme = (xamlRoot.Content as FrameworkElement)?.ActualTheme ?? ElementTheme.Default,
            FlowDirection = Localization.IsRightToLeft ? FlowDirection.RightToLeft : FlowDirection.LeftToRight
        };
    }

    private static string? EmptyToNull(string text)
    {
        return string.IsNullOrWhiteSpace(text) ? null : text.Trim();
    }
}
