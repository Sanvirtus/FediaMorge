// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Translation.Models;

/// <summary>
///     Requests that a subtitle track is translated offline. The translated track is written as
///     <c>name_converted.&lt;lang&gt;.srt</c> next to the output video.
/// </summary>
/// <param name="SourceSubtitleId">
///     Id of a <see cref="SubtitleTrackInfo" /> from <c>MediaInfo.Subtitles</c>
///     (FediaMorge.Media).
/// </param>
/// <param name="SourceLanguage">ISO 639-1 code of the subtitle language.</param>
/// <param name="TargetLanguage">ISO 639-1 code (or culture name) to translate to.</param>
public sealed record SubtitleTranslationRequest(int SourceSubtitleId, string SourceLanguage, string TargetLanguage);
