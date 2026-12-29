// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Presentation.Interfaces;

/// <summary>What the shared screens need from the program they run in.</summary>
public interface IPresentationServices
{
    IArchiveService Archives { get; }

    ILocalizationService Localization { get; }

    ISettingsService Settings { get; }

    IImageConversionService Images { get; }

    IVideoConversionService Videos { get; }

    ISubtitleSourceService Subtitles { get; }

    ILocalTranslationService Translation { get; }

    ITranslationModelManager TranslationModels { get; }

    /// <summary>Opens a folder in the file manager of the system.</summary>
    void OpenFolder(string path);

    /// <summary>Shows a file in the file manager of the system, selected where that is possible.</summary>
    void RevealFile(string path);

    /// <summary>Watches a task nobody waits for, and tells the user when it fails.</summary>
    void ReportFailure(Task task);
}
