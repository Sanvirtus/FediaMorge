// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Music.Helpers.Generation.Synthesis;

namespace FediaMorge.Music.Models.Generation;

/// <summary>
///     A playable instrument: how to build its voices plus its default place in the mix (level, pan, reverb and delay
///     sends). A song picks one preset per track from its style's candidates; the track allocates
///     <see cref="Polyphony" /> voices from <see cref="Create" /> up front.
/// </summary>
public sealed record InstrumentPreset
{
    /// <summary>Display name.</summary>
    public required string Name { get; init; }

    /// <summary>Builds one voice; the argument is a per-voice seed for its noise and phase randomness.</summary>
    public required Func<int, SynthesizerVoice> Create { get; init; }

    /// <summary>Voices allocated for the track.</summary>
    public int Polyphony { get; init; } = 8;

    /// <summary>One voice, legato and glide between overlapping notes: basses, acid, solo leads.</summary>
    public bool Mono { get; init; }

    /// <summary>Track level.</summary>
    public float Gain { get; init; } = 1f;

    /// <summary>Stereo position (−1 left, 1 right).</summary>
    public float Pan { get; init; }

    /// <summary>Reverb send.</summary>
    public float Reverb { get; init; } = 0.2f;

    /// <summary>Delay send.</summary>
    public float Delay { get; init; }

    /// <summary>The amplifier the whole track goes through, or null.</summary>
    public AmplifierPatch? Amplifier { get; init; }
}
