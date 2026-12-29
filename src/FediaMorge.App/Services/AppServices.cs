// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.App.Helpers;
using FediaMorge.App.Helpers.Diagnostics;
using FediaMorge.App.Interfaces;
using FediaMorge.Archives.Services;
using FediaMorge.Common.Services;
using FediaMorge.Imaging.Services;
using FediaMorge.Media.Services;
using FediaMorge.Music.Services;
using FediaMorge.Shell.Services;
using FediaMorge.Skins.Services;
using FediaMorge.Subtitles.Services;
using FediaMorge.Translation.Services;

namespace FediaMorge.App.Services;

/// <summary>
///     Composition root: creates every service once and wires dependencies by hand (no DI container package needed).
/// </summary>
public sealed class AppServices : IPresentationServices
{
    private AppServices(INotificationService notifications)
    {
        Notifications = notifications;
        Settings = new SettingsService();
        Localization = LocalizationService.Instance;
        Images = new ImageConversionService();
        Subtitles = new SubtitleSourceService();
        TranslationModels =
            new TranslationModelManager(Settings, new HttpClient { Timeout = TimeSpan.FromMinutes(30) });
        Translation = new LocalTranslationService(TranslationModels);
        Videos = new VideoConversionService(Subtitles, Translation);
        Conversion = new MediaConversionService(Settings, Images, Videos);
        Shell = new ShellIntegrationService();
        FilePicker = new FilePickerService();
        ShellMenu = new ShellMenuUpdater(Shell, Settings, Images);

        var radioClient = CreateRadioHttpClient();
        AudioTags = new AudioTagService(new WindowsAudioTagReader());
        PlaylistFiles = new PlaylistFileService();
        PlaylistLibrary = new PlaylistLibraryService();
        RadioStations = new RadioStationService();
        StreamMetadata = new StreamMetadataService(radioClient);
        StreamAddresses = new StreamAddressResolver(radioClient);
        MusicGenerator = new MusicGeneratorService(new WindowsAudioFileEncoder(Videos));
        Skins = new SkinManager(new SkinService(), Settings);
        Archives = new ArchiveService();
    }

    /// <summary>The services of this process (set once at startup).</summary>
    public static AppServices Current { get; private set; } = null!;

    public IMediaConversionService Conversion { get; }

    public IShellIntegrationService Shell { get; }

    public IFilePickerService FilePicker { get; }

    public INotificationService Notifications { get; }

    public ShellMenuUpdater ShellMenu { get; }

    public IAudioTagService AudioTags { get; }

    public IPlaylistFileService PlaylistFiles { get; }

    public IPlaylistLibraryService PlaylistLibrary { get; }

    public IRadioStationService RadioStations { get; }

    public IStreamMetadataService StreamMetadata { get; }

    public IStreamAddressResolver StreamAddresses { get; }

    /// <summary>The procedural music generator.</summary>
    public IMusicGeneratorService MusicGenerator { get; }

    /// <summary>The active skin (initialized on the UI thread by the app).</summary>
    public SkinManager Skins { get; }

    public ISettingsService Settings { get; }

    public ILocalizationService Localization { get; }

    public IImageConversionService Images { get; }

    public ISubtitleSourceService Subtitles { get; }

    public ITranslationModelManager TranslationModels { get; }

    public ILocalTranslationService Translation { get; }

    public IVideoConversionService Videos { get; }

    /// <summary>Opens, unpacks and creates archives.</summary>
    public IArchiveService Archives { get; }

    /// <inheritdoc />
    public void OpenFolder(string path)
    {
        ShellLauncher.RevealInExplorer(path);
    }

    /// <inheritdoc />
    public void RevealFile(string path)
    {
        ShellLauncher.RevealInExplorer(path);
    }

    /// <inheritdoc />
    public void ReportFailure(Task task)
    {
        task.ReportFailure();
    }

    /// <summary>
    ///     HTTP client for radio: some stations refuse requests without a user agent. The timeout only covers
    ///     connecting and the response headers, so endless metadata streams keep running.
    /// </summary>
    private static HttpClient CreateRadioHttpClient()
    {
        var client = new HttpClient { Timeout = TimeSpan.FromSeconds(20) };
        client.DefaultRequestHeaders.UserAgent.ParseAdd("FediaMorge/1.0");
        return client;
    }

    /// <summary>Creates the services, loads settings and applies the saved UI language.</summary>
    public static async Task<AppServices> CreateAsync(INotificationService notifications)
    {
        var services = new AppServices(notifications);
        await services.Settings.LoadAsync().ConfigureAwait(false);
        services.Localization.SetLanguage(services.Settings.Current.UiLanguage);
        Current = services;
        return services;
    }
}
