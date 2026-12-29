// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Music.Models.Generation;

/// <summary>Sound design for the drawbar organ voice (also used for accordion-like reeds).</summary>
public sealed class OrganPatch
{
    /// <summary>
    ///     Levels for the 16', 8', 5⅓', 4', 2⅔', 2', 1⅗' and 1' drawbars (sub-octave up to the fourth octave).
    /// </summary>
    public float[] Drawbars { get; init; } = [0.6f, 1f, 0.5f, 0.4f, 0f, 0.2f, 0f, 0f];

    /// <summary>Decaying 4' "percussion" blip on the attack: the classic tonewheel pop.</summary>
    public float Percussion { get; init; } = 0.3f;

    /// <summary>Level of the key-contact click.</summary>
    public float KeyClick { get; init; } = 0.08f;

    /// <summary>Attack, seconds (slow for reeds and bellows).</summary>
    public float Attack { get; init; } = 0.004f;

    /// <summary>Release, seconds.</summary>
    public float Release { get; init; } = 0.06f;

    /// <summary>Rotary-speaker wobble speed, hertz.</summary>
    public float RotaryRate { get; init; } = 6f;

    /// <summary>Rotary-speaker wobble depth.</summary>
    public float RotaryDepth { get; init; } = 0.25f;

    /// <summary>Detune of a second reed bank, cents (0 = none; accordion "musette" when above zero).</summary>
    public float ReedDetuneCents { get; init; }

    /// <summary>Output level.</summary>
    public float Gain { get; init; } = 0.12f;
}
