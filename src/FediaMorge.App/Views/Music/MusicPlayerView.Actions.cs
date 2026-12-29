// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.App.Helpers.Chrome;
using FediaMorge.App.Helpers.Music;
using Microsoft.UI.Xaml;

namespace FediaMorge.App.Views.Music;

/// <summary>Toolbar actions that need a dialog or a file picker before the view model can act.</summary>
public sealed partial class MusicPlayerView
{
    private nint OwnerHandle => WindowHelper.GetHandle(_owner);

    private async void OnAddFilesClick(object sender, RoutedEventArgs e)
    {
        var paths = await _services.FilePicker.PickAudioFilesAsync(OwnerHandle);
        if (paths.Count > 0) await RunAsync(() => ViewModel.AddFilesAsync(paths, false));
    }

    private async void OnAddFolderClick(object sender, RoutedEventArgs e)
    {
        var folder = await _services.FilePicker.PickFolderAsync(OwnerHandle);
        if (folder is not null) await RunAsync(() => ViewModel.AddFilesAsync(new[] { folder }, false));
    }

    private async void OnAddStreamClick(object sender, RoutedEventArgs e)
    {
        if (await MusicDialogs.PromptForStreamAsync(XamlRoot) is { } stream)
            await RunAsync(() => ViewModel.AddStreamAsync(stream.Address, stream.Title, true));
    }

    private async void OnImportClick(object sender, RoutedEventArgs e)
    {
        var path = await _services.FilePicker.PickPlaylistFileAsync(OwnerHandle);
        if (path is not null) await RunAsync(() => ViewModel.ImportPlaylistAsync(path, false));
    }

    private async void OnExportClick(object sender, RoutedEventArgs e)
    {
        var path = await _services.FilePicker.PickSaveFileAsync(OwnerHandle, ViewModel.ActivePlaylistName,
            ViewModel.ExportFileTypes);
        if (path is not null) await RunAsync(() => ViewModel.ExportActivePlaylistAsync(path));
    }

    private async void OnNewPlaylistClick(object sender, RoutedEventArgs e)
    {
        var name = await MusicDialogs.PromptAsync(XamlRoot, "Music_NewPlaylist", "Music_PlaylistName");
        if (name is not null) await RunAsync(() => ViewModel.CreatePlaylistAsync(name));
    }

    private async void OnRenamePlaylistClick(object sender, RoutedEventArgs e)
    {
        var name = await MusicDialogs.PromptAsync(XamlRoot, "Music_RenamePlaylist", "Music_PlaylistName",
            ViewModel.ActivePlaylistName);
        if (name is not null) await RunAsync(() => ViewModel.RenameActivePlaylistAsync(name));
    }

    private async void OnDeletePlaylistClick(object sender, RoutedEventArgs e)
    {
        var message = _services.Localization.Format("Music_DeletePlaylistConfirm", ViewModel.ActivePlaylistName);
        if (await MusicDialogs.ConfirmAsync(XamlRoot, "Music_DeletePlaylist", message))
            await RunAsync(ViewModel.DeleteActivePlaylistAsync);
    }

    private async void OnAddStationClick(object sender, RoutedEventArgs e)
    {
        if (await MusicDialogs.EditStationAsync(XamlRoot, null) is { } station)
            await RunAsync(() => ViewModel.AddStationAsync(station));
    }

    private async void OnEditStationClick(object sender, RoutedEventArgs e)
    {
        if (StationList.SelectedItem is not RadioStationViewModel selected) return;
        if (await MusicDialogs.EditStationAsync(XamlRoot, selected.Station) is { } edited)
            await RunAsync(() => ViewModel.UpdateStationAsync(selected, edited));
    }

    private async void OnSaveSongClick(object sender, RoutedEventArgs e)
    {
        var path = await _services.FilePicker.PickSaveFileAsync(OwnerHandle, ViewModel.SuggestedSongName,
            ViewModel.SaveFileTypes);
        if (path is not null) await RunAsync(() => ViewModel.SaveGeneratedSongAsync(path));
    }

    private async void OnRemoveStationClick(object sender, RoutedEventArgs e)
    {
        if (StationList.SelectedItem is not RadioStationViewModel selected) return;
        var message = _services.Localization.Format("Music_RemoveStationConfirm", selected.Name);
        if (await MusicDialogs.ConfirmAsync(XamlRoot, "Music_RemoveStation", message))
            await RunAsync(() => ViewModel.RemoveStationAsync(selected));
    }
}
