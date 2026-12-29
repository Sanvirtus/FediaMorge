// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Skins.Models;

/// <summary>Corner radii and button shapes.</summary>
public sealed record SkinShape
{
    /// <summary>Corner radius of cards, panels and the cover art, in pixels.</summary>
    public double CornerRadius { get; init; } = 8;

    /// <summary>Corner radius of standard controls (buttons, boxes, lists), in pixels.</summary>
    public double ControlCornerRadius { get; init; } = 4;

    /// <summary>Shape of the player's transport buttons.</summary>
    public ButtonShape ButtonShape { get; init; } = ButtonShape.Round;
}
