// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Skins.Models;

/// <summary>
///     The colors of a skin, written as "#RRGGBB" or "#AARRGGBB". Empty values keep the Windows theme's own color.
/// </summary>
public sealed record SkinColors
{
    /// <summary>Buttons, sliders, toggles, selection and highlights.</summary>
    public string? Accent { get; init; }

    /// <summary>Accent-colored text and icons (defaults to <see cref="Accent" />).</summary>
    public string? AccentText { get; init; }

    /// <summary>Text and icons on accent-filled buttons.</summary>
    public string? OnAccent { get; init; }

    /// <summary>Cards and panels.</summary>
    public string? Surface { get; init; }

    /// <summary>The outline of cards and panels.</summary>
    public string? SurfaceBorder { get; init; }

    /// <summary>The large content area behind the viewers and the player.</summary>
    public string? Layer { get; init; }

    /// <summary>Secondary text (details, captions, times).</summary>
    public string? TextSecondary { get; init; }
}
