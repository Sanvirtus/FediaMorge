// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

namespace FediaMorge.Music.Helpers.Generation;

/// <summary>Output format and processing granularity shared by the whole music generator.</summary>
public static class MusicEngineConstants
{
    /// <summary>Samples per second of the rendered audio.</summary>
    public const int SampleRate = 44100;

    /// <summary>Stereo.</summary>
    public const int Channels = 2;

    /// <summary>
    ///     Samples per processing block. Note starts, mix automation and sidechain steps happen at this granularity:
    ///     32 samples is about 0.7 ms, far below audible timing, while keeping per-block overhead negligible.
    /// </summary>
    public const int BlockSize = 32;

    /// <summary>
    ///     Ticks per quarter note on the composer's timeline: divisible by 2, 3 and 4, so 8ths, 16ths and triplets land
    ///     on whole ticks.
    /// </summary>
    public const int TicksPerBeat = 12;

    /// <summary>Ticks in a 4/4 bar.</summary>
    public const int CommonTimeBarTicks = 48;

    /// <summary>Ticks in a 3/4 or 6/8 bar.</summary>
    public const int TripleTimeBarTicks = 36;

    /// <summary>Semitones in an octave.</summary>
    public const int OctaveSemitones = 12;
}
