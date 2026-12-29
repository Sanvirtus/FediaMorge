// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Music.Helpers.Generation.Synthesis;
using FediaMorge.Music.Models.Generation;

namespace FediaMorge.Music.Helpers.Generation.Instruments;

/// <summary>
///     Every instrument preset, split by family across the partial files. This file holds the factory helpers that wrap
///     a patch into a playable <see cref="InstrumentPreset" />.
/// </summary>
public static partial class InstrumentLibrary
{
    private const int DefaultPolyphony = 16;
    private const int PluckPolyphony = 12;
    private const int BassPolyphony = 2;
    private const float DefaultReverb = 0.2f;
    private const float KeysReverb = 0.3f;
    private const float StringReverb = 0.25f;

    private static InstrumentPreset Subtractive(string name, SubtractivePatch patch, int polyphony = DefaultPolyphony,
        bool mono = false, float gain = 1f, float pan = 0f, float reverb = DefaultReverb, float delay = 0f)
    {
        return new InstrumentPreset
        {
            Name = name,
            Create = seed => new SubtractiveVoice(patch, seed),
            Polyphony = mono ? 1 : polyphony,
            Mono = mono,
            Gain = gain,
            Pan = pan,
            Reverb = reverb,
            Delay = delay
        };
    }

    private static InstrumentPreset FrequencyModulation(string name, FrequencyModulationPatch patch,
        int polyphony = DefaultPolyphony, float gain = 1f, float pan = 0f, float reverb = KeysReverb, float delay = 0f)
    {
        return new InstrumentPreset
        {
            Name = name,
            Create = seed => new FrequencyModulationVoice(patch, seed),
            Polyphony = polyphony,
            Gain = gain,
            Pan = pan,
            Reverb = reverb,
            Delay = delay
        };
    }

    private static InstrumentPreset Pluck(string name, PluckPatch patch, int polyphony = PluckPolyphony,
        bool mono = false, float gain = 1f, float pan = 0f, float reverb = StringReverb, float delay = 0f,
        AmplifierPatch? amplifier = null)
    {
        return new InstrumentPreset
        {
            Name = name,
            Create = seed => new PluckVoice(patch, seed),
            Amplifier = amplifier,
            Polyphony = mono ? 1 : polyphony,
            Mono = mono,
            Gain = gain,
            Pan = pan,
            Reverb = reverb,
            Delay = delay
        };
    }

    private static InstrumentPreset Piano(string name, PianoPatch patch, float reverb, float delay = 0f)
    {
        return new InstrumentPreset
        {
            Name = name,
            Create = seed => new PianoVoice(patch, seed),
            Polyphony = DefaultPolyphony,
            Reverb = reverb,
            Delay = delay
        };
    }

    private static InstrumentPreset Organ(string name, OrganPatch patch, int polyphony, float pan = 0f,
        float reverb = DefaultReverb, float delay = 0f)
    {
        return new InstrumentPreset
        {
            Name = name,
            Create = seed => new OrganVoice(patch, seed),
            Polyphony = polyphony,
            Pan = pan,
            Reverb = reverb,
            Delay = delay
        };
    }
}
