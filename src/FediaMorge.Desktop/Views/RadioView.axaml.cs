// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using FediaMorge.Common.Services;
using FediaMorge.Desktop.Models;
using FediaMorge.Desktop.ViewModels;
using FediaMorge.Music.Models;

namespace FediaMorge.Desktop.Views;

/// <summary>The list of radio stations.</summary>
public sealed partial class RadioView : UserControl
{
    /// <summary>Creates the view.</summary>
    public RadioView()
    {
        InitializeComponent();
    }

    private RadioViewModel Radio => (RadioViewModel)DataContext!;

    private RadioStationViewModel? Selected => StationList.SelectedItem as RadioStationViewModel;

    private async void OnAddClick(object? sender, RoutedEventArgs args)
    {
        if (await AskStationAsync("Music_AddStation", null) is { } station) await Radio.AddAsync(station);
    }

    private async void OnEditClick(object? sender, RoutedEventArgs args)
    {
        if (Selected is not { } selected) return;
        if (await AskStationAsync("Music_EditStation", selected.Station) is { } station)
            await Radio.ChangeAsync(selected, station);
    }

    private async void OnRemoveClick(object? sender, RoutedEventArgs args)
    {
        if (Selected is not { } selected) return;
        var question = LocalizationService.Instance.Format("Music_RemoveStationConfirm", selected.Name);
        if (await PromptWindow.ConfirmAsync(this, "Music_RemoveStation", question)) await Radio.RemoveAsync(selected);
    }

    private void OnStationDoubleTapped(object? sender, TappedEventArgs args)
    {
        if (Selected is { } station) Radio.Play(station);
    }

    private void OnStationsKeyDown(object? sender, KeyEventArgs args)
    {
        if (args.Key == Key.Enter && Selected is { } station) Radio.Play(station);
    }

    private async Task<RadioStation?> AskStationAsync(string titleKey, RadioStation? station)
    {
        var answers = await PromptWindow.AskAsync(this, titleKey,
            new PromptField("Music_StationName", station?.Name, text => text.Length > 0),
            new PromptField("Music_StreamAddress", station?.StreamAddress, PlaylistView.IsAddress),
            new PromptField("Music_StationGenre", station?.Genre),
            new PromptField("Music_StationDescription", station?.Description));
        return answers is [var name, var address, var genre, var description]
            ? new RadioStation { Name = name, StreamAddress = address, Genre = genre, Description = description }
            : null;
    }
}
