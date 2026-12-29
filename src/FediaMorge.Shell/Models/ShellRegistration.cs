// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Shell.Models;

/// <summary>What to put into the Explorer context menu.</summary>
/// <param name="ExecutablePath">Full path of FediaMorge.exe.</param>
/// <param name="ConvertToLabel">Localized "Convert to" caption.</param>
/// <param name="OpenLabel">Localized "Open in FediaMorge" caption.</param>
/// <param name="ImageTargets">Image formats offered for image files.</param>
/// <param name="VideoTargets">Video formats offered for video files.</param>
/// <param name="AudioTargets">Audio formats offered for music files.</param>
/// <param name="ExtractHereLabel">Localized "Extract here" caption for archives.</param>
/// <param name="CompressLabel">Localized "Add to archive" caption for files and folders.</param>
/// <param name="ArchiveVerbs">Whether archives get "Open" and "Extract here".</param>
/// <param name="CompressVerb">Whether every file and folder gets "Add to archive".</param>
public sealed record ShellRegistration(
    string ExecutablePath,
    string ConvertToLabel,
    string OpenLabel,
    IReadOnlyList<MediaFormat> ImageTargets,
    IReadOnlyList<MediaFormat> VideoTargets,
    IReadOnlyList<MediaFormat> AudioTargets,
    string ExtractHereLabel,
    string CompressLabel,
    bool ArchiveVerbs = true,
    bool CompressVerb = true);
