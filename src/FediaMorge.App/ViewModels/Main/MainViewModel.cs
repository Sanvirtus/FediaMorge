// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Text.Json;
using FediaMorge.App.Enums;
using FediaMorge.App.Helpers.Diagnostics;
using FediaMorge.App.Services;
using FediaMorge.App.ViewModels.ImageViewer;
using FediaMorge.App.ViewModels.Music;
using FediaMorge.App.ViewModels.VideoPlayer;
using FediaMorge.Common.Helpers;

namespace FediaMorge.App.ViewModels.Main;

/// <summary>State of the main window: which file is open and which viewer shows it.</summary>
public sealed partial class MainViewModel : ObservableObject
{
    private string? _currentFilePath;
    private string? _errorMessage;
    private bool _isBusy;
    private ViewerKind _viewerBeforeMusic = ViewerKind.Empty;
    private ViewerKind _viewerKind = ViewerKind.Empty;

    /// <summary>Creates the view model and its child viewers.</summary>
    public MainViewModel(AppServices services)
    {
        Services = services;
        ImageViewer = new ImageViewerViewModel(services.Images);
        VideoPlayer = new VideoPlayerViewModel(services);
        Music = new MusicPlayerViewModel(services);
        ArchiveViewer = new ArchiveViewerViewModel(services);
        ArchiveViewer.OpenFileRequested += OnArchiveFileRequested;
        BackToArchiveCommand = new RelayCommand(ReturnToArchive);
        DismissErrorCommand = new RelayCommand(() => ErrorMessage = null);
        OpenCommand = new RelayCommand(RequestOpenFile);
        ConvertCommand = new RelayCommand(RequestConvert);
        CompressCommand = new RelayCommand(() => CompressRequested?.Invoke(this, EventArgs.Empty));
        SettingsCommand = new RelayCommand(RequestSettings);
    }

    public RelayCommand OpenCommand { get; }

    public RelayCommand ConvertCommand { get; }

    public RelayCommand SettingsCommand { get; }

    public AppServices Services { get; }

    public ImageViewerViewModel ImageViewer { get; }

    public VideoPlayerViewModel VideoPlayer { get; }

    public MusicPlayerViewModel Music { get; }

    public RelayCommand DismissErrorCommand { get; }

    public ViewerKind ViewerKind
    {
        get => _viewerKind;
        private set
        {
            if (!SetProperty(ref _viewerKind, value)) return;
            OnPropertyChanged(nameof(IsWelcomeVisible));
            OnPropertyChanged(nameof(IsImageViewerVisible));
            OnPropertyChanged(nameof(IsVideoPlayerVisible));
            OnPropertyChanged(nameof(IsMusicVisible));
            OnPropertyChanged(nameof(IsArchiveViewerVisible));
            OnPropertyChanged(nameof(CanReturnToArchive));
        }
    }

    public bool IsWelcomeVisible => ViewerKind == ViewerKind.Empty;

    public bool IsImageViewerVisible => ViewerKind == ViewerKind.Image;

    public bool IsVideoPlayerVisible => ViewerKind == ViewerKind.Video;

    /// <summary>Whether the music and radio player is shown; switching it off returns to the previous viewer.</summary>
    public bool IsMusicVisible
    {
        get => ViewerKind == ViewerKind.Music;
        set
        {
            if (value == IsMusicVisible) return;
            if (value) ShowMusicAsync().ReportFailure();
            else ViewerKind = _viewerBeforeMusic;
        }
    }

    public string? CurrentFilePath
    {
        get => _currentFilePath;
        private set
        {
            if (SetProperty(ref _currentFilePath, value)) OnPropertyChanged(nameof(CurrentFileName));
        }
    }

    /// <summary>File name shown in the title bar.</summary>
    public string CurrentFileName => CurrentFilePath is null ? string.Empty : Path.GetFileName(CurrentFilePath);

    /// <summary>A user-facing error, shown in an info bar; null when there is none.</summary>
    public string? ErrorMessage
    {
        get => _errorMessage;
        set => SetProperty(ref _errorMessage, value);
    }

    public bool IsBusy
    {
        get => _isBusy;
        private set => SetProperty(ref _isBusy, value);
    }

    /// <summary>Raised when the view should show the open-file dialog.</summary>
    public event EventHandler? OpenFileRequested;

    /// <summary>Raised when the view should open the conversion window for <see cref="CurrentFilePath" />.</summary>
    public event EventHandler? ConvertRequested;

    /// <summary>Raised when the view should open the settings window.</summary>
    public event EventHandler? SettingsRequested;

    /// <summary>Asks the view to show the open dialog.</summary>
    public void RequestOpenFile()
    {
        OpenFileRequested?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>Asks the view to open the conversion window.</summary>
    public void RequestConvert()
    {
        ConvertRequested?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>Asks the view to open settings.</summary>
    public void RequestSettings()
    {
        SettingsRequested?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>
    ///     Opens dropped files: audio files, folders and playlists go to the music player together;
    ///     otherwise the first file opens in its viewer.
    /// </summary>
    public async Task OpenFilesAsync(IReadOnlyList<string> paths)
    {
        var musicPaths = paths.Where(path =>
            Directory.Exists(path) || MediaFormats.DetectKind(path) is MediaKind.Audio or MediaKind.Playlist).ToList();
        if (musicPaths.Count == 0)
        {
            if (paths.Count > 0) await OpenFileAsync(paths[0]);
            return;
        }

        await ShowMusicAsync();
        await RunMusicActionAsync(() => Music.AddFilesAsync(musicPaths, true));
    }

    /// <summary>
    ///     A song or playlist opened from Explorer while this window is open: it joins the current playlist and only
    ///     starts playing when nothing else is playing.
    /// </summary>
    public async Task AddMusicFromExplorerAsync(string path)
    {
        await ShowMusicAsync();
        var play = !Music.IsPlaying;
        await RunMusicActionAsync(() => MediaFormats.DetectKind(path) == MediaKind.Playlist
            ? Music.ImportPlaylistAsync(path, play)
            : Music.AddFilesAsync(new[] { path }, play));
    }

    /// <summary>Shows the music player (loading the playlists and stations the first time).</summary>
    public async Task ShowMusicAsync()
    {
        if (ViewerKind != ViewerKind.Music) _viewerBeforeMusic = ViewerKind;
        VideoPlayer.Player.Pause();
        ViewerKind = ViewerKind.Music;
        await RunMusicActionAsync(Music.InitializeAsync);
    }

    /// <summary>Opens an image or video in the matching viewer, or an audio/playlist file in the music player.</summary>
    public async Task OpenFileAsync(string path)
    {
        if (Services.Archives.IsArchive(path))
        {
            await OpenArchiveAsync(path);
            return;
        }

        var kind = MediaFormats.DetectKind(path);
        if (kind == MediaKind.Unknown)
        {
            ErrorMessage = Services.Localization.Format("Main_UnsupportedFile", Path.GetFileName(path));
            return;
        }

        IsBusy = true;
        ErrorMessage = null;
        try
        {
            await ShowInViewerAsync(path, kind);
            CurrentFilePath = path;
        }
        catch (Exception exception)
        {
            ErrorMessage = exception.Message;
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task RunMusicActionAsync(Func<Task> action)
    {
        try
        {
            await action();
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException
                                              or NotSupportedException or InvalidDataException or JsonException)
        {
            ErrorMessage = exception.Message;
        }
    }

    private async Task ShowInViewerAsync(string path, MediaKind kind)
    {
        if (kind is MediaKind.Audio or MediaKind.Playlist)
        {
            await ShowMusicAsync();
            await (kind == MediaKind.Audio
                ? Music.AddFilesAsync(new[] { path }, true)
                : Music.ImportPlaylistAsync(path, true));
            return;
        }

        Music.Pause();
        if (kind == MediaKind.Image)
        {
            VideoPlayer.Close();
            await ImageViewer.LoadAsync(path);
            ViewerKind = ViewerKind.Image;
            return;
        }

        await VideoPlayer.OpenAsync(path);
        ImageViewer.Clear();
        ViewerKind = ViewerKind.Video;
    }
}
