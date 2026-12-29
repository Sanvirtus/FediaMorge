// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Skins.Models;

/// <summary>Where the main parts of the window are placed.</summary>
public sealed record SkinLayout
{
    public NavigationPlacement Navigation { get; init; } = NavigationPlacement.Top;

    public CoverSide CoverSide { get; init; } = CoverSide.Left;

    public TransportPlacement Transport { get; init; } = TransportPlacement.UnderCover;

    public CoverShape CoverShape { get; init; } = CoverShape.Rounded;

    /// <summary>Turn the cover slowly while music plays (best with <see cref="CoverShape.Circle" />).</summary>
    public bool SpinCover { get; init; }
}
