// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using FediaMorge.Common.Services;
using FediaMorge.Desktop.Helpers;
using FediaMorge.Desktop.Models;
using FediaMorge.Desktop.ViewModels;
using FediaMorge.Music.Models;

namespace FediaMorge.Desktop.Views;

/// <summary>The playlists and their tracks.</summary>
public sealed partial class PlaylistView : UserControl
{
    /// <summary>Creates the view.</summary>
    public PlaylistView()
    {
        InitializeComponent();
    }

    private PlaylistViewModel Playlist => (PlaylistViewModel)DataContext!;

    private List<PlaylistEntryViewModel> Selection =>
        TrackList.SelectedItems?.OfType<PlaylistEntryViewModel>().ToList() ?? [];

    private async void OnNewClick(object? sender, RoutedEventArgs args)
    {
        if (await AskNameAsync("Music_NewPlaylist", null) is { } name) await Playlist.CreateAsync(name);
    }

    private async void OnRenameClick(object? sender, RoutedEventArgs args)
    {
        if (await AskNameAsync("Music_RenamePlaylist", Playlist.ActivePlaylist.Name) is { } name)
            await Playlist.RenameAsync(name);
    }

    private async void OnDeleteClick(object? sender, RoutedEventArgs args)
    {
        var question = LocalizationService.Instance.Format("Music_DeletePlaylistConfirm", Playlist.ActivePlaylist.Name);
        if (await PromptWindow.ConfirmAsync(this, "Music_DeletePlaylist", question)) await Playlist.DeleteAsync();
    }

    private async void OnImportClick(object? sender, RoutedEventArgs args)
    {
        var path = await FileDialogs.OpenAsync(this, LocalizationService.Instance.Get("Music_Playlist"),
            Playlist.FileFormats.SelectMany(format => format.Extensions).ToList());
        if (path is not null) await Playlist.ImportAsync(path);
    }

    private async void OnExportClick(object? sender, RoutedEventArgs args)
    {
        var path = await FileDialogs.SaveAsync(this, Playlist.ActivePlaylist.Name, Playlist.FileFormats);
        if (path is not null) await Playlist.ExportAsync(path);
    }

    private async void OnAddFilesClick(object? sender, RoutedEventArgs args)
    {
        await Playlist.AddAsync(await FileDialogs.OpenManyAsync(this), false);
    }

    private async void OnAddFolderClick(object? sender, RoutedEventArgs args)
    {
        if (await FileDialogs.FolderAsync(this) is { } folder) await Playlist.AddAsync([folder], false);
    }

    private async void OnAddStreamClick(object? sender, RoutedEventArgs args)
    {
        var answers = await PromptWindow.AskAsync(this, "Music_AddStream",
            new PromptField("Music_StreamAddress", null, IsAddress), new PromptField("Music_StreamTitle"));
        if (answers is [var address, var title]) Playlist.AddStream(address, title);
    }

    private void OnRemoveClick(object? sender, RoutedEventArgs args)
    {
        Playlist.Remove(Selection);
    }

    private void OnTrackDoubleTapped(object? sender, TappedEventArgs args)
    {
        PlaySelection();
    }

    private void OnTracksKeyDown(object? sender, KeyEventArgs args)
    {
        if (args.Key == Key.Enter) PlaySelection();
        else if (args.Key == Key.Delete) Playlist.Remove(Selection);
    }

    private void PlaySelection()
    {
        if (Selection is [.., var track]) Playlist.Play(track);
    }

    private async Task<string?> AskNameAsync(string titleKey, string? name)
    {
        var answers = await PromptWindow.AskAsync(this, titleKey,
            new PromptField("Music_PlaylistName", name, text => text.Length > 0));
        return answers?[0];
    }

    /// <summary>True for a complete web address.</summary>
    internal static bool IsAddress(string text)
    {
        return PlaylistEntry.IsStreamAddress(text) && Uri.TryCreate(text, UriKind.Absolute, out _);
    }
}
