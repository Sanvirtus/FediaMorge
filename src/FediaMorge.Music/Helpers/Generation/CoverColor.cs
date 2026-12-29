// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Music.Helpers.Generation;

/// <summary>An RGB colour with components from 0 to 1 (unclamped while mixing).</summary>
public readonly record struct CoverColor(float Red, float Green, float Blue)
{
    /// <summary>Adds two colours.</summary>
    public static CoverColor operator +(CoverColor first, CoverColor second)
    {
        return new CoverColor(first.Red + second.Red, first.Green + second.Green, first.Blue + second.Blue);
    }

    /// <summary>Scales a colour.</summary>
    public static CoverColor operator *(CoverColor color, float factor)
    {
        return new CoverColor(color.Red * factor, color.Green * factor, color.Blue * factor);
    }
}
