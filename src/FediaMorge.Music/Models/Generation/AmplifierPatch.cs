// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Music.Models.Generation;

/// <summary>
///     A guitar amplifier and speaker cabinet for a whole track. Distorting the summed strings, rather than each one,
///     makes the notes of a chord modulate each other: that growl is the sound of a power chord.
/// </summary>
public sealed class AmplifierPatch
{
    /// <summary>Preamp gain: about 3 is crunch, 30 is metal.</summary>
    public float Drive { get; init; } = 10f;

    /// <summary>Bass cut before the distortion in hertz; higher is tighter.</summary>
    public float Tightness { get; init; } = 110f;

    /// <summary>Top of the speaker cabinet in hertz.</summary>
    public float CabinetCutoff { get; init; } = 4600f;

    /// <summary>Level of the bite around 2.5 kHz.</summary>
    public float Presence { get; init; } = 0.6f;

    /// <summary>True to play the part twice, one take on each side, as on a rock record.</summary>
    public bool DoubleTracked { get; init; }

    /// <summary>Output level.</summary>
    public float Level { get; init; } = 0.3f;
}
