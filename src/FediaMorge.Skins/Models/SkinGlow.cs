// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Skins.Models;

/// <summary>A soft radial glow painted over the background gradient.</summary>
public sealed record SkinGlow
{
    /// <summary>The glow color at its center ("#AARRGGBB"; it fades to transparent).</summary>
    public string Color { get; init; } = "#40FFFFFF";

    /// <summary>Horizontal center, 0 (left edge) to 1 (right edge).</summary>
    public double CenterX { get; init; } = 0.5;

    /// <summary>Vertical center, 0 (top) to 1 (bottom).</summary>
    public double CenterY { get; init; } = 0.5;

    /// <summary>Radius relative to the window size (0.5 = half the window).</summary>
    public double Radius { get; init; } = 0.5;
}
