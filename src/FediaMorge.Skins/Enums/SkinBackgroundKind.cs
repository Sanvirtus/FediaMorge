// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Skins.Enums;

/// <summary>How a skin paints the window background.</summary>
public enum SkinBackgroundKind
{
    /// <summary>The Windows Mica material (follows the desktop wallpaper).</summary>
    Mica,

    /// <summary>Translucent, blurred desktop acrylic.</summary>
    Acrylic,

    /// <summary>One solid color.</summary>
    Solid,

    /// <summary>A linear gradient, optionally with radial glows.</summary>
    Gradient,

    /// <summary>A picture from the skin folder over the gradient.</summary>
    Image
}
