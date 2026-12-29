// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Common.Helpers;
using FediaMorge.Desktop.Enums;
using FediaMorge.Desktop.Helpers;
using FediaMorge.Desktop.Services;

namespace FediaMorge.Desktop.ViewModels;

/// <summary>The main window: its pages, and what happens with files dropped or opened.</summary>
public sealed partial class MainViewModel : ObservableObject
{
    private readonly DesktopServices _services;
    private string? _errorMessage;

    /// <summary>Creates the pages.</summary>
    public MainViewModel(DesktopServices services)
    {
        _services = services;
        Player = new PlayerViewModel(services);
        Playlist = new PlaylistViewModel(services, Player);
        Radio = new RadioViewModel(services, Player);
        Generator = new GeneratorViewModel(services, Player);
        Player.FirstOwner = Generator;
        Image = new ImageViewModel(services);
        Video = new VideoViewModel(services);
        Player.Starting += (_, _) => Video.Pause();
        Video.Starting += (_, _) => Player.Pause();
        Video.PropertyChanged += (_, args) =>
        {
            if (args.PropertyName == nameof(VideoViewModel.FileName)) NotifyOpenFile();
        };
        Image.PropertyChanged += (_, args) =>
        {
            if (args.PropertyName == nameof(ImageViewModel.FileName)) NotifyOpenFile();
        };
        Conversion = new ConversionViewModel(services);
        Archive = new ArchiveViewerViewModel(services);
        Compress = new CreateArchiveViewModel(services, []);
        Settings = new SettingsViewModel(services);
        CloseErrorCommand = new RelayCommand(() => ErrorMessage = null);
        ConvertOpenFileCommand = new RelayCommand(() => Convert(OpenFile!), () => HasOpenFile);
        services.ErrorOccurred += (_, message) => ErrorMessage = message;
        Archive.OpenFileRequested += (_, path) => OpenUnpackedFile(path);
    }

    public PlayerViewModel Player { get; }

    public PlaylistViewModel Playlist { get; }

    public RadioViewModel Radio { get; }

    public GeneratorViewModel Generator { get; }

    public ImageViewModel Image { get; }

    public VideoViewModel Video { get; }

    public ConversionViewModel Conversion { get; private set; }

    public ArchiveViewerViewModel Archive { get; }

    public CreateArchiveViewModel Compress { get; private set; }

    public SettingsViewModel Settings { get; }

    public RelayCommand CloseErrorCommand { get; }

    /// <summary>Takes the picture or video that shows to the page that converts.</summary>
    public RelayCommand ConvertOpenFileCommand { get; }

    /// <summary>The picture or video that shows, or null.</summary>
    public string? OpenFile => Video.FilePath ?? Image.FilePath;

    public string? OpenFileName => Path.GetFileName(OpenFile);

    public bool HasOpenFile => OpenFile is not null;

    public bool IsImageOpen => Image.FilePath is not null;

    public bool IsVideoOpen => Video.FilePath is not null;

    /// <summary>A video has controls of its own; the player of the music would only confuse below it.</summary>
    public bool IsPlayerVisible => !IsFullScreen && !(IsViewer && IsVideoOpen);

    /// <summary>An error for the bar at the top, or null.</summary>
    public string? ErrorMessage
    {
        get => _errorMessage;
        private set
        {
            if (SetProperty(ref _errorMessage, value)) OnPropertyChanged(nameof(HasError));
        }
    }

    public bool HasError => !string.IsNullOrEmpty(ErrorMessage);

    /// <summary>
    ///     Opens files by their kind. On the pages that compress and convert, they go on the list or into the
    ///     conversion instead.
    /// </summary>
    public void OpenPaths(IReadOnlyList<string> paths)
    {
        if (paths.Count == 0) return;
        paths = paths.Select(Path.GetFullPath).ToList();
        ErrorMessage = null;
        var kind = MediaFormats.DetectKind(paths[0]);
        if (Page == MainPage.Compress) AddToCompress(paths);
        else if (Page == MainPage.Convert && kind is MediaKind.Image or MediaKind.Video or MediaKind.Audio)
            Convert(paths[0]);
        else if (Page == MainPage.Playlist && paths.Any(Directory.Exists)) AddToPlaylist(paths, false);
        else if (kind is MediaKind.Audio or MediaKind.Playlist) AddToPlaylist(paths, true);
        else if (kind is MediaKind.Image or MediaKind.Video) _services.ReportFailure(OpenMediaAsync(paths[0], kind));
        else if (paths.Count == 1 && File.Exists(paths[0]) && _services.Archives.IsArchive(paths[0]))
            _services.ReportFailure(OpenArchiveAsync(paths[0]));
        else AddToCompress(paths);
    }

    /// <summary>Shows the contents of an archive.</summary>
    public async Task OpenArchiveAsync(string path)
    {
        try
        {
            await Archive.LoadAsync(path);
            Page = MainPage.Archive;
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException
                                              or InvalidDataException or NotSupportedException)
        {
            ErrorMessage = _services.Localization.Format("Archive_CannotOpen", Path.GetFileName(path),
                exception.Message);
        }
    }

    /// <summary>Creates all texts again after the language changed; what runs or is open is kept.</summary>
    public void RefreshTexts()
    {
        Generator.RefreshTexts();
        Playlist.RefreshTexts();
        if (!Conversion.IsRunning) Conversion = new ConversionViewModel(_services);
        if (Compress.IsRunning) return;
        Compress = new CreateArchiveViewModel(_services, Compress.Sources.Select(source => source.FullPath).ToList());
    }

    /// <summary>Stops what is running when the program ends.</summary>
    public void Close()
    {
        Player.Close();
        Video.Close();
        Image.Close();
        Playlist.Close();
        Conversion.CancelCommand.Execute(null);
        Archive.CancelCommand.Execute(null);
        Compress.CancelCommand.Execute(null);
    }

    private async Task OpenMediaAsync(string path, MediaKind kind)
    {
        Page = MainPage.Viewer;
        if (kind == MediaKind.Image)
        {
            Video.Close();
            await Image.OpenAsync(path);
        }
        else
        {
            Image.Close();
            var opening = Video.OpenAsync(path);
            NotifyOpenFile();
            await opening;
        }

        NotifyOpenFile();
    }

    private void NotifyOpenFile()
    {
        OnPropertyChanged(nameof(OpenFile));
        OnPropertyChanged(nameof(OpenFileName));
        OnPropertyChanged(nameof(HasOpenFile));
        OnPropertyChanged(nameof(IsImageOpen));
        OnPropertyChanged(nameof(IsVideoOpen));
        OnPropertyChanged(nameof(IsPlayerVisible));
        ConvertOpenFileCommand.NotifyCanExecuteChanged();
        if (!HasOpenFile) IsFullScreen = false;
    }

    private void Convert(string path)
    {
        Page = MainPage.Convert;
        if (!Conversion.IsRunning) _services.ReportFailure(Conversion.LoadInputAsync(path));
    }

    private void AddToPlaylist(IReadOnlyList<string> paths, bool plays)
    {
        Page = MainPage.Playlist;
        _services.ReportFailure(Playlist.AddAsync(paths, plays));
    }

    private void AddToCompress(IReadOnlyList<string> paths)
    {
        if (Compress.IsRunning) return;
        Compress.AddSources(paths);
        Page = MainPage.Compress;
    }

    /// <summary>What Fedia Morge knows opens here, other files in the program the system has for them.</summary>
    private void OpenUnpackedFile(string path)
    {
        if (_services.Archives.IsArchive(path) || MediaFormats.DetectKind(path) != MediaKind.Unknown) OpenPaths([path]);
        else FileManager.Open(path);
    }
}
