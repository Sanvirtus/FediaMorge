// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Skins.Enums;

/// <summary>How ambient particles move.</summary>
public enum ParticleMotion
{
    /// <summary>Drift upwards.</summary>
    Rise,

    /// <summary>Drift downwards, swaying.</summary>
    Fall,

    /// <summary>Stay in place and fade in and out, like stars.</summary>
    Twinkle,

    /// <summary>Fly diagonally across the window.</summary>
    Streak,

    /// <summary>Roam from point to point, glowing on and off (fireflies, bats).</summary>
    Wander,

    /// <summary>Fall fast and straight, slightly slanted (rain, digital rain).</summary>
    Rain,

    /// <summary>Drift very slowly and breathe (bokeh, aurora, fog).</summary>
    Float,

    /// <summary>Blow across the window from left to right, tumbling (leaves, dust, snow storms).</summary>
    Wind,

    /// <summary>Rise and flicker, dying out on the way up (embers, sparks, steam).</summary>
    Ember
}
