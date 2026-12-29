// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Common.Helpers;
using FediaMorge.Common.Services;

namespace FediaMorge.App.Services;

/// <summary>Keeps the Explorer context menu in sync with the user's settings and UI language.</summary>
public sealed class ShellMenuUpdater(
    IShellIntegrationService shell,
    ISettingsService settings,
    IImageConversionService images)
{
    /// <summary>Installs the menu when enabled, removes it otherwise.</summary>
    public void Apply()
    {
        if (settings.Current.ShellIntegrationEnabled) shell.Register(BuildRegistration());
        else shell.Unregister();
    }

    /// <summary>
    ///     Re-installs an enabled menu when it is outdated: when it launches a different FediaMorge.exe (another build
    ///     configuration, or a copy that was moved), or when it was installed by a version without the music player
    ///     or the archiver (no entries for audio files or archives yet).
    /// </summary>
    public void RefreshIfOutdated()
    {
        const string AudioProbeExtension = ".mp3";
        const string ArchiveProbeExtension = ".zip";
        if (!settings.Current.ShellIntegrationEnabled) return;
        var registeredPath = shell.GetRegisteredExecutablePath();
        var launchesThisExecutable = registeredPath is not null &&
                                     string.Equals(registeredPath, Environment.ProcessPath,
                                         StringComparison.OrdinalIgnoreCase);
        var archivesCurrent = !settings.Current.ShellArchiveVerbs || shell.IsRegisteredFor(ArchiveProbeExtension);
        if (launchesThisExecutable && shell.IsRegisteredFor(AudioProbeExtension) && archivesCurrent) return;
        shell.Register(BuildRegistration());
    }

    /// <summary>Installs the menu regardless of the setting (used by "--register-shell").</summary>
    public void Register()
    {
        shell.Register(BuildRegistration());
    }

    private ShellRegistration BuildRegistration()
    {
        var localization = LocalizationService.Instance;
        var imageTargets = images.GetAvailableTargets()
            .Where(format => settings.Current.ShellImageFormats.Contains(format.Id)).ToList();
        var videoTargets = MediaFormats.VideoTargets
            .Where(format => settings.Current.ShellVideoFormats.Contains(format.Id)).ToList();
        var audioTargets = MediaFormats.AudioTargets
            .Where(format => settings.Current.ShellAudioFormats.Contains(format.Id)).ToList();
        var executable = Environment.ProcessPath ??
                         throw new InvalidOperationException("Cannot determine FediaMorge.exe location.");
        return new ShellRegistration(executable, localization.Get("Shell_ConvertTo"),
            localization.Get("Shell_OpenWith"), imageTargets, videoTargets,
            audioTargets, localization.Get("Shell_ExtractHere"), localization.Get("Shell_Compress"),
            settings.Current.ShellArchiveVerbs,
            settings.Current.ShellCompressVerb);
    }
}
