// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Skins.Models;

/// <summary>How the window background is painted.</summary>
public sealed record SkinBackground
{
    public SkinBackgroundKind Kind { get; init; } = SkinBackgroundKind.Mica;

    /// <summary>Colors of the linear gradient (or the single color for <see cref="SkinBackgroundKind.Solid" />).</summary>
    public List<string> GradientStops { get; init; } = [];

    /// <summary>Gradient direction in degrees (0 = left to right, 90 = top to bottom).</summary>
    public double GradientAngle { get; init; } = 90;

    /// <summary>Radial glows drawn over the gradient.</summary>
    public List<SkinGlow> Glows { get; init; } = [];

    /// <summary>Color of a fine line grid over the background ("#AARRGGBB"); empty for none.</summary>
    public string? GridColor { get; init; }

    /// <summary>Distance between grid lines in pixels.</summary>
    public double GridSpacing { get; init; } = 40;

    /// <summary>A picture in the skin folder (for <see cref="SkinBackgroundKind.Image" />), e.g. "background.jpg".</summary>
    public string? Image { get; init; }

    /// <summary>Opacity of the picture, 0–1.</summary>
    public double ImageOpacity { get; init; } = 1;
}
