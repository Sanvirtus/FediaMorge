// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Archives.Services;
using FediaMorge.Audio.Services;
using FediaMorge.Common.Services;
using FediaMorge.Desktop.Helpers;
using FediaMorge.Desktop.ViewModels;
using FediaMorge.FFmpeg.Services;
using FediaMorge.Imaging.Interfaces;
using FediaMorge.Media.Interfaces;
using FediaMorge.Music.Services;
using FediaMorge.Skins.Services;
using FediaMorge.Subtitles.Interfaces;
using FediaMorge.Subtitles.Services;
using FediaMorge.Translation.Interfaces;
using FediaMorge.Translation.Services;

namespace FediaMorge.Desktop.Services;

/// <summary>Creates every service once and hands them to the view models.</summary>
public sealed class DesktopServices : IPresentationServices
{
    private static readonly TimeSpan RadioAnswerTime = TimeSpan.FromSeconds(20); // the stream itself may be endless
    private static readonly TimeSpan ModelDownloadTime = TimeSpan.FromMinutes(30);

    private DesktopServices()
    {
        TranslationModels = new TranslationModelManager(Settings, new HttpClient { Timeout = ModelDownloadTime });
        Translation = new LocalTranslationService(TranslationModels);
        Videos = new FFmpegVideoConversionService(Subtitles, Translation);
        MusicGenerator = new MusicGeneratorService(new FFmpegAudioFileEncoder(Videos));
        var radioClient = new HttpClient { Timeout = RadioAnswerTime };
        radioClient.DefaultRequestHeaders.UserAgent
            .ParseAdd("FediaMorge/1.0"); // some stations refuse to answer without
        StreamMetadata = new StreamMetadataService(radioClient);
        StreamAddresses = new StreamAddressResolver(radioClient);
        Tracks = new TrackOpener(StreamAddresses);
    }

    public IMusicGeneratorService MusicGenerator { get; }

    /// <summary>Prepares files and streams for the player.</summary>
    public TrackOpener Tracks { get; }

    public IAudioTagService AudioTags { get; } = new AudioTagService(new FFmpegAudioTagReader());

    public IPlaylistFileService PlaylistFiles { get; } = new PlaylistFileService();

    public IPlaylistLibraryService PlaylistLibrary { get; } = new PlaylistLibraryService();

    public IRadioStationService RadioStations { get; } = new RadioStationService();

    public IStreamMetadataService StreamMetadata { get; }

    public IStreamAddressResolver StreamAddresses { get; }

    public ISkinService Skins { get; } = new SkinService();

    public PcmPlayer Player { get; } = new(PcmDeviceFactory.Open);

    /// <inheritdoc />
    public ISettingsService Settings { get; } = new SettingsService();

    /// <inheritdoc />
    public IImageConversionService Images { get; } = new DesktopImageService();

    /// <inheritdoc />
    public IVideoConversionService Videos { get; }

    /// <inheritdoc />
    public ISubtitleSourceService Subtitles { get; } = new SubtitleSourceService();

    /// <inheritdoc />
    public ILocalTranslationService Translation { get; }

    /// <inheritdoc />
    public ITranslationModelManager TranslationModels { get; }

    /// <inheritdoc />
    public IArchiveService Archives { get; } = new ArchiveService();

    /// <inheritdoc />
    public ILocalizationService Localization => LocalizationService.Instance;

    /// <inheritdoc />
    public void OpenFolder(string path)
    {
        FileManager.Open(path);
    }

    /// <inheritdoc />
    public void RevealFile(string path)
    {
        FileManager.Reveal(path);
    }

    /// <inheritdoc />
    public async void ReportFailure(Task task)
    {
        try
        {
            await task;
        }
        catch (Exception exception)
        {
            DesktopLog.Write(exception);
            ShowError(exception.Message);
        }
    }

    /// <summary>Raised with a message for the user.</summary>
    public event EventHandler<string>? ErrorOccurred;

    /// <summary>Raised when another skin or theme was chosen.</summary>
    public event EventHandler? AppearanceChanged;

    /// <summary>Creates the services with the saved settings and language.</summary>
    public static DesktopServices Create()
    {
        var services = new DesktopServices();
        Task.Run(() => services.Settings.LoadAsync()).GetAwaiter().GetResult(); // a small local file
        services.Localization.SetLanguage(services.Settings.Current.UiLanguage);
        return services;
    }

    /// <summary>Shows <paramref name="message" /> in the main window.</summary>
    public void ShowError(string message)
    {
        ErrorOccurred?.Invoke(this, message);
    }

    /// <summary>Applies a changed skin or theme and saves the choice.</summary>
    public void ChangeAppearance()
    {
        Settings.ScheduleSave();
        AppearanceChanged?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>Stops everything and saves the settings when the program ends.</summary>
    public void Close(MainViewModel main)
    {
        main.Close();
        Player.Dispose();
        Archives.DeleteViewingFiles();
        Task.Run(() => Settings.SaveAsync()).GetAwaiter().GetResult();
    }
}
