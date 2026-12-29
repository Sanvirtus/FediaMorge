// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Common.Services;
using FediaMorge.Subtitles.Services;
using FediaMorge.Translation.Services;

namespace FediaMorge.SelfTest.Helpers;

/// <summary>Real service instances wired the same way as in the app, with settings isolated to the test folder.</summary>
internal static class TestServices
{
    private static readonly Lazy<SettingsService> LazySettings =
        new(() => new SettingsService(TestFiles.PathFor("settings.json")));

    public static SettingsService Settings => LazySettings.Value;

    public static SubtitleSourceService Subtitles { get; } = new();

    public static TranslationModelManager Models => new(Settings, new HttpClient());

    public static LocalTranslationService Translation => new(Models);
}
