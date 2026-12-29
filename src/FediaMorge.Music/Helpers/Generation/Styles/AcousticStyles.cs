// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Music.Models.Generation;
using static FediaMorge.Music.Enums.ArrangementLayers;
using static FediaMorge.Music.Enums.SectionSlot;
using static FediaMorge.Music.Enums.SongSectionKind;
using static FediaMorge.Music.Helpers.Generation.Instruments.InstrumentLibrary;
using static FediaMorge.Music.Helpers.Generation.Styles.StyleSections;

namespace FediaMorge.Music.Helpers.Generation.Styles;

/// <summary>The concert hall: classical and baroque.</summary>
public static class AcousticStyles
{
    /// <summary>
    ///     A sonata movement for solo piano in the Viennese manner: a broken-chord accompaniment, a graceful
    ///     theme in balanced four-bar phrases with turns, a stormier middle and a return.
    /// </summary>
    public static readonly MusicStyle Classical = new()
    {
        TempoMinimum = 96, TempoMaximum = 128, Humanize = 0.012f, TonicLow = 48, TonicHigh = 57,
        Progressions =
        [
            new ProgressionTemplate(MusicalMode.Ionian, "I | IV | V | I"),
            new ProgressionTemplate(MusicalMode.Ionian, "I | vi | ii | V"),
            new ProgressionTemplate(MusicalMode.Ionian, "I | V | vi | iii | IV | I | IV | V"),
            new ProgressionTemplate(MusicalMode.Ionian, "I | IV | ii | V7 | I | vi | IV | V7"),
            new ProgressionTemplate(MusicalMode.HarmonicMinor, "i | iv | V7 | i"),
            new ProgressionTemplate(MusicalMode.HarmonicMinor, "i | bVI | iv | V7"),
            new ProgressionTemplate(MusicalMode.Aeolian, "i | iv | bVII | bIII | bVI | iiø7 | V7 | i")
        ],
        Forms =
        [
            [
                Section(Verse, 8, 0.55f, Chords | Lead),
                Section(Verse, 8, 0.65f, Chords | Lead),
                Section(Bridge, 8, 0.85f, Chords | Lead, B),
                Section(Bridge, 8, 0.75f, Chords | Lead, C),
                Section(Verse, 8, 0.7f, Chords | Lead),
                Section(Outro, 2, 0.5f, Chords | Lead)
            ]
        ],
        Chords = [GrandPiano], CompingPatterns = ["13231323", "B323B323", "1323132313231323"], ChordLow = -12,
        ChordHigh = 9, ChordMaximumNotes = 3, Bass = [], BassPatterns = ["R-------", "R---5---"], Pad = [],
        Lead = [GrandPiano],
        Melody = new MelodySettings
        {
            Hooks =
            [
                "5 - 3 1' - 7 6 5 | 4 - 2 4 3 - - .", "1' - - 7 1' 2' 1' - | 6 - 1' - 5 - - .",
                "3' - 3' 4' 5' - 3' - | 2' - 1' 7 1' - - .", "5 1' 3' 1' 5 1' 3' 1' | 4 6 2' 6 5 - - ."
            ],
            RangeLow = 12, RangeHigh = 33, Legato = 0.88f, Ornaments = 0.25f
        },
        ReverbRoom = 0.7f, ReverbDamp = 0.5f, ReverbReturn = 0.2f, DelayReturn = 0f
    };

    /// <summary>
    ///     A string quartet: the first violin sings, the inner voices pulse in repeated eighths and the cello
    ///     walks underneath.
    /// </summary>
    public static readonly MusicStyle StringQuartet = Classical with
    {
        TempoMinimum = 88, TempoMaximum = 116,
        Forms =
        [
            [
                Section(Verse, 8, 0.55f, Chords | Lead | Bass),
                Section(Verse, 8, 0.7f, Chords | Lead | Bass),
                Section(Bridge, 8, 0.85f, Chords | Lead | Bass | Pad, B),
                Section(Bridge, 8, 0.6f, Chords | Lead | Bass, C),
                Section(Verse, 8, 0.8f, Chords | Lead | Bass | Pad),
                Section(Outro, 4, 0.5f, Chords | Bass)
            ]
        ],
        Chords = [StringsStaccato, Pizzicato], CompingPatterns = ["23232323", ".XXX.XXX", "X.XXX.XX"],
        ChordLow = -4, ChordHigh = 16, Bass = [Cello], BassPatterns = ["R-3-5-3-", "R---5---", "R-..R-5-"],
        Pad = [Strings], Lead = [Fiddle],
        Melody = new MelodySettings
        {
            Hooks =
            [
                "5 - 3 1' - 7 6 5 | 4 - 2 4 3 - - .", "1' - - 7 1' 2' 1' - | 6 - 1' - 5 - - .",
                "3' - 3' 4' 5' - 3' - | 2' - 1' 7 1' - - .", "5 - 6 7 1' - 5 - | 6 - 4 - 3 - - ."
            ],
            RangeLow = 12, RangeHigh = 33, Legato = 0.95f, Ornaments = 0.25f, Slides = 0.1f, HarmonySteps = [-2]
        },
        ReverbReturn = 0.26f
    };

    /// <summary>
    ///     A Viennese ballroom waltz: a strong first beat, two light ones, sweeping violins and a melody that
    ///     leans into every bar.
    /// </summary>
    public static readonly MusicStyle ClassicalWaltz = new()
    {
        TempoMinimum = 150, TempoMaximum = 174, BarTicks = MusicEngineConstants.TripleTimeBarTicks,
        Humanize = 0.012f, TonicLow = 48, TonicHigh = 57,
        Progressions =
        [
            new ProgressionTemplate(MusicalMode.Ionian, "I | IV | V | I"),
            new ProgressionTemplate(MusicalMode.Ionian, "I | vi | ii | V"),
            new ProgressionTemplate(MusicalMode.Ionian, "I | V | vi | iii | IV | I | IV | V"),
            new ProgressionTemplate(MusicalMode.Ionian, "I | IV | ii | V7 | I | vi | IV | V7"),
            new ProgressionTemplate(MusicalMode.HarmonicMinor, "i | iv | V7 | i"),
            new ProgressionTemplate(MusicalMode.HarmonicMinor, "i | bVI | iv | V7"),
            new ProgressionTemplate(MusicalMode.Aeolian, "i | iv | bVII | bIII | bVI | iiø7 | V7 | i")
        ],
        Forms =
        [
            [
                Section(Verse, 8, 0.5f, Chords | Lead),
                Section(Verse, 8, 0.6f, Chords | Lead | Bass),
                Section(Bridge, 8, 0.75f, Chords | Lead | Bass | Pad, B),
                Section(Verse, 8, 0.8f, Chords | Lead | Bass | Pad),
                Section(Outro, 4, 0.4f, Chords | Bass)
            ]
        ],
        Chords = [StringsStaccato, GrandPiano], CompingPatterns = ["..X.X.", "B.X.X."], ChordLow = 0,
        ChordHigh = 16, ChordMaximumNotes = 3, Bass = [Cello], BassPatterns = ["R-.... / 5-....", "R-...."],
        Pad = [Strings], Lead = [Fiddle, DiscoStrings, Clarinet],
        Melody = new MelodySettings
        {
            Hooks =
            [
                "5 - - 3' - 1' | 5 - - - - . | 6 - - 4' - 2' | 7 - - - - .",
                "3' - 2' 1' - 7 | 1' - - 5 - - | 4 - 5 6 - 7 | 1' - - - - .",
                "1' 7 1' 2' 1' 7 | 3' - - - 5 - | 2' 1' 2' 3' 2' 1' | 7 - - - - ."
            ],
            RangeLow = 12, RangeHigh = 33, Legato = 0.95f, Ornaments = 0.15f, Slides = 0.15f, HarmonySteps = [-2]
        },
        ReverbRoom = 0.9f, ReverbDamp = 0.5f, ReverbReturn = 0.4f, DelayReturn = 0f, Ending = EndingKind.Stinger
    };

    /// <summary>
    ///     Baroque chamber music: harpsichord figuration that never pauses, a cello continuo walking in
    ///     eighths, circle-of-fifths harmony, trills, and a violin spinning one motif through sequences.
    /// </summary>
    public static readonly MusicStyle Baroque = new()
    {
        TempoMinimum = 88, TempoMaximum = 112, Humanize = 0.004f, TonicLow = 48, TonicHigh = 57,
        Progressions =
        [
            new ProgressionTemplate(MusicalMode.Ionian, "I | IV | viiø7 | iii | vi | ii | V | I"),
            new ProgressionTemplate(MusicalMode.HarmonicMinor, "i | iv | bVII | bIII | bVI | iiø7 | V | i"),
            new ProgressionTemplate(MusicalMode.Ionian, "I | V | vi | iii | IV | I | IV | V"),
            new ProgressionTemplate(MusicalMode.HarmonicMinor, "i | V | i | iv | V | i | iv | V")
        ],
        Forms =
        [
            [
                Section(Verse, 8, 0.55f, Chords | Bass | Lead),
                Section(Verse, 8, 0.65f, Chords | Bass | Lead, B),
                Section(Bridge, 8, 0.75f, Chords | Bass | Lead | Pad, C),
                Section(Verse, 8, 0.7f, Chords | Bass | Lead),
                Section(Outro, 4, 0.45f, Chords | Bass)
            ]
        ],
        Chords = [Harpsichord], CompingPatterns = ["1323132313231323", "X...X...X...X...", "1232123212321232"],
        ChordLow = 0, ChordHigh = 16, ChordMaximumNotes = 3, Bass = [Cello], BassMode = BassLineMode.Walking,
        BassPatterns = ["R.5.O.5.", "R.3.5.3."], Pad = [Strings], Lead = [StringsStaccato, Harpsichord, Fiddle],
        Melody = new MelodySettings
        {
            Hooks =
            [
                "1' 7 1' 5 3 5 1 3 5 1' 7 1' 2' 1' 7 6 | 7 5 6 7 1' 7 6 5 4 3 2 4 3 - - -",
                "5 6 5 4 5 1' 7 6 5 4 3 4 5 3 2 1 | 6 7 6 5 6 2' 1' 7 6 5 4 5 6 4 3 2",
                "3' - 2' 3' 4' 3' 2' 1' 7 1' 2' 7 5 - 5 - | 1' - 7 1' 2' 1' 7 6 5 6 7 5 3 - - -",
                "1 3 5 1' 5 3 5 1' 3' 1' 5 1' 3' 5' 3' 1' | 7, 2 5 7 5 2 5 7 2' 7 5 7 2' 4' 2' 7"
            ],
            RangeLow = 12, RangeHigh = 33, Legato = 0.8f, Ornaments = 0.3f
        },
        ReverbRoom = 0.8f, ReverbDamp = 0.5f, ReverbReturn = 0.3f, DelayReturn = 0f, Ending = EndingKind.Ring
    };
}
