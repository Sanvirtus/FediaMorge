// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Music.Helpers.Generation;

/// <summary>The random choices behind one cover: colours, where the orb sits, how the shapes move.</summary>
public sealed class CoverScene
{
    private const int BarCount = 16;
    private const float WhiteMix = 0.45f;

    /// <summary>Rolls a scene from <paramref name="random" /> around <paramref name="accent" />.</summary>
    public CoverScene(Random random, CoverColor accent)
    {
        Accent = accent;
        Complement = new CoverColor(1f - accent.Blue, accent.Red, 1f - accent.Green);
        Highlight = accent * (1f - WhiteMix) + new CoverColor(1f, 1f, 1f) * WhiteMix;
        OrbX = Next(random, 0.25f, 0.75f);
        OrbY = Next(random, 0.2f, 0.55f);
        OrbRadius = Next(random, 0.08f, 0.16f);
        RibbonBase = Next(random, 0.55f, 0.7f);
        RibbonAmplitude = Next(random, 0.03f, 0.09f);
        RibbonFrequency = Next(random, 6f, 16f);
        RibbonPhase = Next(random, 0.4f, 1.6f);
        RingFade = Next(random, 0.9f, 1.6f);
        BarHeights = new float[BarCount];
        for (var bar = 0; bar < BarCount; bar++) BarHeights[bar] = Next(random, 0.1f, 0.55f);
    }

    /// <summary>The genre colour.</summary>
    public CoverColor Accent { get; }

    /// <summary>A contrasting tint for the sky.</summary>
    public CoverColor Complement { get; }

    /// <summary>The bright colour of the shapes.</summary>
    public CoverColor Highlight { get; }

    /// <summary>Orb centre, across.</summary>
    public float OrbX { get; }

    /// <summary>Orb centre, down.</summary>
    public float OrbY { get; }

    /// <summary>Orb radius.</summary>
    public float OrbRadius { get; }

    /// <summary>Height of the first ribbon.</summary>
    public float RibbonBase { get; }

    /// <summary>Ribbon wave height.</summary>
    public float RibbonAmplitude { get; }

    /// <summary>Ribbon waves across the cover, radians.</summary>
    public float RibbonFrequency { get; }

    /// <summary>Phase step between ribbons.</summary>
    public float RibbonPhase { get; }

    /// <summary>How fast the rings fade out from the orb.</summary>
    public float RingFade { get; }

    /// <summary>Equalizer bar heights.</summary>
    public float[] BarHeights { get; }

    private static float Next(Random random, float minimum, float maximum)
    {
        return minimum + (float)random.NextDouble() * (maximum - minimum);
    }
}
