// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Desktop.Enums;

namespace FediaMorge.Desktop.ViewModels;

/// <summary>Which page shows, and full screen.</summary>
public sealed partial class MainViewModel
{
    private bool _isFullScreen;
    private MainPage _page = MainPage.Generator;

    /// <summary>The page that shows; a video does not play on behind another one.</summary>
    public MainPage Page
    {
        get => _page;
        set
        {
            if (!SetProperty(ref _page, value)) return;
            foreach (var page in Enum.GetNames<MainPage>()) OnPropertyChanged($"Is{page}");
            OnPropertyChanged(nameof(IsPlayerVisible));
            if (value == MainPage.Viewer) return;
            IsFullScreen = false;
            Video.Pause();
        }
    }

    public bool IsPlaylist
    {
        get => Page == MainPage.Playlist;
        set => ShowWhen(value, MainPage.Playlist);
    }

    public bool IsRadio
    {
        get => Page == MainPage.Radio;
        set => ShowWhen(value, MainPage.Radio);
    }

    public bool IsGenerator
    {
        get => Page == MainPage.Generator;
        set => ShowWhen(value, MainPage.Generator);
    }

    public bool IsViewer
    {
        get => Page == MainPage.Viewer;
        set => ShowWhen(value, MainPage.Viewer);
    }

    public bool IsConvert
    {
        get => Page == MainPage.Convert;
        set => ShowWhen(value, MainPage.Convert);
    }

    public bool IsArchive
    {
        get => Page == MainPage.Archive;
        set => ShowWhen(value, MainPage.Archive);
    }

    public bool IsCompress
    {
        get => Page == MainPage.Compress;
        set => ShowWhen(value, MainPage.Compress);
    }

    public bool IsSettings
    {
        get => Page == MainPage.Settings;
        set => ShowWhen(value, MainPage.Settings);
    }

    /// <summary>True while the open picture or video fills the screen.</summary>
    public bool IsFullScreen
    {
        get => _isFullScreen;
        set
        {
            if (SetProperty(ref _isFullScreen, value && HasOpenFile)) OnPropertyChanged(nameof(IsPlayerVisible));
        }
    }

    /// <summary>A page button was checked; the one that is unchecked at the same time reports false.</summary>
    private void ShowWhen(bool isChecked, MainPage page)
    {
        if (isChecked) Page = page;
    }
}
