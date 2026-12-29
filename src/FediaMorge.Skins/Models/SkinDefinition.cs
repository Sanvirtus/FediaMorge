// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Text.Json.Serialization;

namespace FediaMorge.Skins.Models;

/// <summary>
///     A skin ("theme", like Winamp and AIMP skins): colors, background, shapes, fonts, layout and an animated effect.
///     Read from a skin.json file; every part is optional and falls back to the classic look.
/// </summary>
public sealed record SkinDefinition
{
    /// <summary>Unique identifier, e.g. "neon" (lower-case letters, digits and "-").</summary>
    public string Id { get; init; } = string.Empty;

    /// <summary>Name shown in the skin gallery.</summary>
    public string Name { get; init; } = string.Empty;

    public string? Author { get; init; }

    public string? Version { get; init; }

    public string? Description { get; init; }

    /// <summary>Light or dark controls; <see cref="AppTheme.System" /> follows the user's theme setting.</summary>
    public AppTheme BaseTheme { get; init; } = AppTheme.System;

    public SkinColors Colors { get; init; } = new();

    public SkinBackground Background { get; init; } = new();

    public SkinShape Shape { get; init; } = new();

    public SkinFonts Fonts { get; init; } = new();

    public SkinLayout Layout { get; init; } = new();

    /// <summary>Animated layers behind the content, drawn in order (at most three).</summary>
    public List<SkinEffect> Effects { get; init; } = [];

    /// <summary>The folder the skin was loaded from (null for built-in skins); images and fonts are relative to it.</summary>
    [JsonIgnore]
    public string? Directory { get; init; }

    /// <summary>Built-in skins ship inside Fedia Morge and cannot be deleted.</summary>
    [JsonIgnore]
    public bool IsBuiltIn { get; init; }
}
