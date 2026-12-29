// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Skins.Models;

/// <summary>
///     Font families: an installed font name ("Bahnschrift") or a font file in the skin folder followed by "#" and the
///     family name ("fonts/Orbitron.ttf#Orbitron"). Empty values keep the Windows font.
/// </summary>
public sealed record SkinFonts
{
    /// <summary>Body text and controls.</summary>
    public string? Text { get; init; }

    /// <summary>Headings and the title of the playing track.</summary>
    public string? Heading { get; init; }

    /// <summary>Times and numbers.</summary>
    public string? Numbers { get; init; }
}
