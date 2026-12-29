// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Skins.Models;

/// <summary>An animated layer behind the content.</summary>
public sealed record SkinEffect
{
    public AmbientEffectKind Kind { get; init; } = AmbientEffectKind.None;

    public ParticleShape Shape { get; init; } = ParticleShape.Circle;

    public ParticleMotion Motion { get; init; } = ParticleMotion.Rise;

    /// <summary>Particle colors ("#AARRGGBB"); each particle picks one.</summary>
    public List<string> Colors { get; init; } = [];

    /// <summary>Number of particles (at most 200).</summary>
    public int Count { get; init; } = 40;

    /// <summary>Smallest particle size in pixels.</summary>
    public double MinSize { get; init; } = 2;

    /// <summary>Largest particle size in pixels.</summary>
    public double MaxSize { get; init; } = 5;

    /// <summary>Speed multiplier (1 = calm, 3 = fast).</summary>
    public double Speed { get; init; } = 1;

    /// <summary>Overall opacity of the layer, 0–1.</summary>
    public double Opacity { get; init; } = 0.8;
}
