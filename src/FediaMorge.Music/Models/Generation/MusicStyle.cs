// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Music.Helpers.Generation;

namespace FediaMorge.Music.Models.Generation;

/// <summary>
///     Everything that defines one genre: tempo and feel, the harmonic vocabulary, song forms, instrument candidates
///     per track, drum grooves, bass, comp and arpeggio patterns, melody behaviour and the mix and effects space.
///     Every song rolls fresh choices from these pools (key, mode, tempo, progressions, instruments, patterns, form),
///     so the same style never produces the same track twice.
/// </summary>
public sealed record MusicStyle
{
    /// <summary>Slowest tempo, beats per minute.</summary>
    public float TempoMinimum { get; init; } = 90;

    /// <summary>Fastest tempo, beats per minute.</summary>
    public float TempoMaximum { get; init; } = 110;

    /// <summary>Ticks per bar (12 per quarter note): 48 = 4/4, 36 = 3/4 or 6/8.</summary>
    public int BarTicks { get; init; } = MusicEngineConstants.CommonTimeBarTicks;

    /// <summary>0 = straight, 1 = full triplet swing.</summary>
    public float Swing { get; init; }

    /// <summary>12 = swung eighth notes, 6 = swung sixteenths.</summary>
    public int SwingPairTicks { get; init; } = 12;

    /// <summary>Random timing offset per note, seconds: 0 for machine-tight electronic styles.</summary>
    public float Humanize { get; init; } = 0.006f;

    /// <summary>Lowest MIDI note the song's tonic (and with it the chord register) may land on.</summary>
    public int TonicLow { get; init; } = 48;

    /// <summary>Highest MIDI note the song's tonic may land on.</summary>
    public int TonicHigh { get; init; } = 58;

    /// <summary>Chord progressions to pick from.</summary>
    public required ProgressionTemplate[] Progressions { get; init; }

    /// <summary>Chance to upgrade triads to seventh and ninth chords (jazz, lo-fi, liquid).</summary>
    public float ExtensionChance { get; init; }

    /// <summary>Chance to replace a resolving dominant by its tritone substitute.</summary>
    public float TritoneSubstitutionChance { get; init; }

    /// <summary>Song forms to pick from.</summary>
    public required SectionPlan[][] Forms { get; init; }

    /// <summary>Bass instrument candidates.</summary>
    public InstrumentPreset[] Bass { get; init; } = [];

    /// <summary>Comping instrument candidates.</summary>
    public InstrumentPreset[] Chords { get; init; } = [];

    /// <summary>Pad instrument candidates.</summary>
    public InstrumentPreset[] Pad { get; init; } = [];

    /// <summary>Lead instrument candidates.</summary>
    public InstrumentPreset[] Lead { get; init; } = [];

    /// <summary>Arpeggio instrument candidates.</summary>
    public InstrumentPreset[] Arpeggio { get; init; } = [];

    /// <summary>The drum kit, or null for no drums.</summary>
    public DrumKit? Kit { get; init; }

    /// <summary>Drum grooves per energy level.</summary>
    public Groove[] Grooves { get; init; } = [];

    /// <summary>The fill the drummer plays into new sections.</summary>
    public DrumFillKind Fill { get; init; } = DrumFillKind.SnareRoll;

    /// <summary>
    ///     Written one-bar fills in the <see cref="Groove" /> notation; a fill plays its steps from the point where the
    ///     groove stops. They replace <see cref="Fill" /> when there are any.
    /// </summary>
    public string[] FillPatterns { get; init; } = [];

    /// <summary>Seconds the snare and claps drag behind the beat (hip-hop, soul); negative rushes.</summary>
    public float SnareDelay { get; init; }

    /// <summary>Drum reverb send: high for the 80s gated snare and the cinematic hall.</summary>
    public float DrumReverb { get; init; } = 0.12f;

    /// <summary>Drum echo send: reggae's rim shots ringing off into the dub delay.</summary>
    public float DrumDelay { get; init; }

    /// <summary>How the bass line is written.</summary>
    public BassLineMode BassMode { get; init; } = BassLineMode.Pattern;

    /// <summary>Bass patterns; see the bass generator for the tokens.</summary>
    public string[] BassPatterns { get; init; } = [];

    /// <summary>
    ///     Lowest MIDI note of the bass line; the line stays within about an octave and a third above it.
    /// </summary>
    public int BassLow { get; init; } = 28;

    /// <summary>
    ///     Written riffs for the chord instrument and the bass in unison (see <c>RiffPlayer</c>); all of the same
    ///     length.
    /// </summary>
    public string[] Riffs { get; init; } = [];

    /// <summary>True to keep the riff going under choruses too.</summary>
    public bool RiffInChorus { get; init; }

    /// <summary>The lead track plays an acid-style 16-step sequence instead of a written melody.</summary>
    public bool AcidLead { get; init; }

    /// <summary>Comping patterns; see the chord generator for the tokens.</summary>
    public string[] CompingPatterns { get; init; } = ["X---------------"];

    /// <summary>Lowest comp note, semitones from the tonic.</summary>
    public int ChordLow { get; init; } = -3;

    /// <summary>Highest comp note, semitones from the tonic.</summary>
    public int ChordHigh { get; init; } = 17;

    /// <summary>Most notes in a comp voicing.</summary>
    public int ChordMaximumNotes { get; init; } = 4;

    /// <summary>Leave the root out of comp voicings when the bass has it covered (jazz rootless voicings).</summary>
    public bool RootlessComp { get; init; }

    /// <summary>Comp with root-fifth-octave power chords (rock, punk, metal).</summary>
    public bool PowerChords { get; init; }

    /// <summary>Delay per note when a chord is strummed (guitar), seconds.</summary>
    public float Strum { get; init; }

    /// <summary>How the arpeggio track plays.</summary>
    public ArpeggioMode ArpeggioMode { get; init; } = ArpeggioMode.None;

    /// <summary>Ticks per arpeggio step (3 = sixteenths).</summary>
    public int ArpeggioStepTicks { get; init; } = 3;

    /// <summary>Arpeggio patterns for <see cref="ArpeggioMode.Pattern" />.</summary>
    public string[] ArpeggioPatterns { get; init; } = [];

    /// <summary>How the lead melody behaves.</summary>
    public MelodySettings Melody { get; init; } = new();

    /// <summary>Reverb room size (0–1).</summary>
    public float ReverbRoom { get; init; } = 0.75f;

    /// <summary>Reverb high-frequency damping (0–1).</summary>
    public float ReverbDamp { get; init; } = 0.4f;

    /// <summary>Reverb return level.</summary>
    public float ReverbReturn { get; init; } = 0.3f;

    /// <summary>Delay time, beats.</summary>
    public float DelayBeats { get; init; } = 0.75f;

    /// <summary>Delay feedback (0–1).</summary>
    public float DelayFeedback { get; init; } = 0.35f;

    /// <summary>Low-pass in the delay feedback loop, hertz.</summary>
    public float DelayTone { get; init; } = 3500f;

    /// <summary>Delay return level.</summary>
    public float DelayReturn { get; init; } = 0.35f;

    /// <summary>Tape wow, vinyl crackle and a dull top end.</summary>
    public bool LoFi { get; init; }

    /// <summary>The lo-fi low-pass, hertz.</summary>
    public float LoFiCutoff { get; init; } = 6500f;

    /// <summary>Bit depth of the master bitcrusher (0 = off; 6–8 for chiptune grit).</summary>
    public int CrushBits { get; init; }

    /// <summary>How deeply the kick ducks bass, pads and chords.</summary>
    public float Sidechain { get; init; }

    /// <summary>Electronic intros and outros open and close a low-pass on the music, and build-ups sweep it.</summary>
    public bool FilterSweeps { get; init; }

    /// <summary>
    ///     Wobble-bass rhythms, one digit per beat: filter cycles in that beat (1, 2, 3 triplet, 4, 6; 0 holds it
    ///     open). Empty for no wobble.
    /// </summary>
    public string[] WobblePatterns { get; init; } = [];

    /// <summary>How the song stops.</summary>
    public EndingKind Ending { get; init; } = EndingKind.Ring;

    /// <summary>Master level adjustment, decibels.</summary>
    public float MasterTrimDecibels { get; init; }
}
