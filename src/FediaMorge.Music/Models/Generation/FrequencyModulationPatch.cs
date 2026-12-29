// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Music.Models.Generation;

/// <summary>
///     Two-operator FM sound (plus an optional high "tine" partial): the classic route to electric piano, vibraphone,
///     bells, marimba and kalimba. The modulator's index envelope makes the attack bright and the tail mellow, which is
///     what makes these read as struck or mallet instruments.
/// </summary>
public sealed class FrequencyModulationPatch
{
    /// <summary>Carrier frequency as a multiple of the note frequency.</summary>
    public float CarrierRatio { get; init; } = 1f;

    /// <summary>Modulator frequency as a multiple of the note frequency.</summary>
    public float ModulatorRatio { get; init; } = 1f;

    /// <summary>Peak modulation index (radians): higher = brighter, more metallic attack.</summary>
    public float Index { get; init; } = 2f;

    /// <summary>Seconds for the modulation index to fall from its peak.</summary>
    public float IndexDecay { get; init; } = 0.6f;

    /// <summary>Fraction of the peak index that remains while the note is held.</summary>
    public float IndexSustain { get; init; } = 0.15f;

    /// <summary>How much harder playing brightens the attack.</summary>
    public float VelocityToIndex { get; init; } = 0.6f;

    /// <summary>Frequency of the tine partial as a multiple of the note frequency.</summary>
    public float TineRatio { get; init; } = 14f;

    /// <summary>Level of the tine partial.</summary>
    public float TineMix { get; init; }

    /// <summary>Seconds for the tine to fade.</summary>
    public float TineDecay { get; init; } = 0.2f;

    /// <summary>Amp attack, seconds.</summary>
    public float Attack { get; init; } = 0.002f;

    /// <summary>Amp decay, seconds.</summary>
    public float Decay { get; init; } = 2f;

    /// <summary>Amp sustain level.</summary>
    public float Sustain { get; init; }

    /// <summary>Amp release, seconds.</summary>
    public float Release { get; init; } = 0.4f;

    /// <summary>Output level.</summary>
    public float Gain { get; init; } = 0.25f;

    /// <summary>Stereo autopan speed, hertz (Rhodes "suitcase" tremolo, vibraphone motor).</summary>
    public float TremoloRate { get; init; }

    /// <summary>Stereo autopan depth.</summary>
    public float TremoloDepth { get; init; }

    /// <summary>Left/right carrier detune for width, cents.</summary>
    public float StereoDetuneCents { get; init; } = 3f;
}
