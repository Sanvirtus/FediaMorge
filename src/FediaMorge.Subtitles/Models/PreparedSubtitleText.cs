// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Subtitles.Models;

/// <summary>A cue split into independently translatable segments.</summary>
/// <param name="Segments">Plain-text segments to translate.</param>
/// <param name="IsDialogue">Each segment is a speaker line that is prefixed with "- " again after translation.</param>
/// <param name="IsItalic">The whole cue was italic.</param>
public sealed record PreparedSubtitleText(IReadOnlyList<string> Segments, bool IsDialogue, bool IsItalic);
