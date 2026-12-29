// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Common.Helpers;

namespace FediaMorge.Common.Models;

/// <summary>User settings persisted as JSON in %APPDATA%\FediaMorge\settings.json.</summary>
public sealed class AppSettings
{
    /// <summary>UI culture name, e.g. "en", "de", "zh-Hans".</summary>
    public string UiLanguage { get; set; } = "en";

    /// <summary>UI color theme.</summary>
    public AppTheme Theme { get; set; } = AppTheme.System;

    /// <summary>Whether the Explorer "Convert to" context menu is installed.</summary>
    public bool ShellIntegrationEnabled { get; set; }

    /// <summary>Image format ids listed in the Explorer menu.</summary>
    public List<string> ShellImageFormats { get; set; } =
        MediaFormats.ImageTargets.Where(format => format.DefaultInContextMenu).Select(format => format.Id).ToList();

    /// <summary>Video format ids listed in the Explorer menu.</summary>
    public List<string> ShellVideoFormats { get; set; } =
        MediaFormats.VideoTargets.Where(format => format.DefaultInContextMenu).Select(format => format.Id).ToList();

    /// <summary>Audio format ids listed in the Explorer menu of music files.</summary>
    public List<string> ShellAudioFormats { get; set; } = ["mp3", "m4a", "flac"];

    /// <summary>Whether archives get "Open in Fedia Morge" and "Extract here".</summary>
    public bool ShellArchiveVerbs { get; set; } = true;

    /// <summary>Whether every file and folder gets "Add to archive".</summary>
    public bool ShellCompressVerb { get; set; } = true;

    /// <summary>Folder containing offline translation models; empty = %LOCALAPPDATA%\FediaMorge\Models.</summary>
    public string? TranslationModelsDirectory { get; set; }

    /// <summary>
    ///     Base URL used to download OPUS-MT (MarianMT) models. {src} and {tgt} are replaced with ISO 639-1 codes, or
    ///     all of "opus-mt-{src}-{tgt}" with the model's name for pairs whose model is named differently.
    ///     The files are plain PyTorch checkpoints read by FediaMorge's own loader.
    /// </summary>
    public string ModelDownloadUrlTemplate { get; set; } =
        "https://huggingface.co/Helsinki-NLP/opus-mt-{src}-{tgt}/resolve/main/";

    /// <summary>Language assumed for subtitles that carry no language tag.</summary>
    public string DefaultSubtitleLanguage { get; set; } = "en";

    /// <summary>Last target language chosen for subtitle translation.</summary>
    public string? PreferredTranslationLanguage { get; set; }

    /// <summary>Default lossy image quality (1–100).</summary>
    public int ImageQuality { get; set; } = 90;

    /// <summary>Copy compatible streams instead of re-encoding.</summary>
    public bool PreferStreamCopy { get; set; } = true;

    /// <summary>Allow Media Foundation to use GPU encoders/decoders.</summary>
    public bool UseHardwareAcceleration { get; set; } = true;

    /// <summary>Player volume, 0–100.</summary>
    public double PlayerVolume { get; set; } = 80;

    /// <summary>Whether the player is muted.</summary>
    public bool PlayerMuted { get; set; }

    /// <summary>Playback speed (1 = normal).</summary>
    public double PlaybackSpeed { get; set; } = 1.0;

    /// <summary>Last target format chosen for images in the conversion window.</summary>
    public string? LastImageTargetFormat { get; set; }

    /// <summary>Last target format chosen for videos in the conversion window.</summary>
    public string? LastVideoTargetFormat { get; set; }

    /// <summary>Whether "translate subtitles" was switched on in the conversion window.</summary>
    public bool TranslateSubtitlesOnConvert { get; set; }

    /// <summary>Close the background progress window automatically when every conversion succeeded.</summary>
    public bool CloseProgressWindowWhenDone { get; set; } = true;

    /// <summary>Remembered window positions and sizes, keyed by window name.</summary>
    public Dictionary<string, WindowPlacement> WindowPlacements { get; set; } = [];

    /// <summary>Identifier of the selected skin.</summary>
    public string SkinId { get; set; } = "classic";

    /// <summary>The settings page shown last (General, Skins, Shell, Conversion, Translation or About).</summary>
    public string SettingsPage { get; set; } = "General";

    /// <summary>Music and radio player state.</summary>
    public MusicPlayerSettings Music { get; set; } = new();

    /// <summary>How many background conversions may run at the same time.</summary>
    public int MaxParallelBackgroundJobs { get; set; } = Math.Clamp(Environment.ProcessorCount / 4, 1, 4);
}
