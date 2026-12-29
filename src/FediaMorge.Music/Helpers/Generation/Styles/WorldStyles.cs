// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using FediaMorge.Music.Helpers.Generation.Instruments;
using FediaMorge.Music.Models.Generation;
using static FediaMorge.Music.Enums.ArrangementLayers;
using static FediaMorge.Music.Enums.SectionSlot;
using static FediaMorge.Music.Enums.SongSectionKind;
using static FediaMorge.Music.Helpers.Generation.Instruments.InstrumentLibrary;
using static FediaMorge.Music.Helpers.Generation.Styles.StyleSections;

namespace FediaMorge.Music.Helpers.Generation.Styles;

/// <summary>Further afield: the Middle East, India and East Asia.</summary>
public static class WorldStyles
{
    /// <summary>
    ///     Middle Eastern: a darbuka playing the maqsum, an oud answering string unisons in the Hijaz mode,
    ///     ornaments on every long note, finger cymbals and a held drone instead of chord changes.
    /// </summary>
    public static readonly MusicStyle MiddleEastern = new()
    {
        TempoMinimum = 96, TempoMaximum = 120, Humanize = 0.008f, TonicLow = 47, TonicHigh = 54,
        Progressions =
        [
            new ProgressionTemplate(MusicalMode.PhrygianDominant, "I5 | % | bII | I5"),
            new ProgressionTemplate(MusicalMode.PhrygianDominant, "I5 | % | % | bII"),
            new ProgressionTemplate(MusicalMode.PhrygianDominant, "I5 | iv | bII | I5"),
            new ProgressionTemplate(MusicalMode.HarmonicMinor, "i5 | % | V | i5")
        ],
        Forms =
        [
            [
                Section(Intro, 4, 0.35f, Bass | Lead),
                Section(Verse, 8, 0.6f, Bass | Lead | Drums | Chords),
                Section(Chorus, 8, 0.85f, Bass | Lead | Drums | Chords | Pad, B) with { Fill = true },
                Section(Solo, 8, 0.8f, Bass | Lead | Drums, C) with { Solo = true },
                Section(Chorus, 8, 0.9f, Bass | Lead | Drums | Chords | Pad, B) with { Fill = true },
                Section(Outro, 4, 0.35f, Bass | Lead)
            ]
        ],
        Chords = [Oud], CompingPatterns = ["B..B..5.B...5.5.", "B..B....B...B.5."], Strum = 0.01f, ChordLow = 0,
        ChordHigh = 14, ChordMaximumNotes = 3, Bass = [Cello], BassMode = BassLineMode.Pattern,
        BassPatterns = ["R..R....R...5...", "R..R..R.R...R..."], Pad = [],
        Lead = [DiscoStrings, Oud, DoubleReed, Clarinet],
        Melody = new MelodySettings
        {
            Hooks =
            [
                "1 . 1 2 3 - 2 . 1 . 2 3 4 - 3 . | 2 . 2 3 4 3 2 1 1 - - - . . . .",
                "5 - 4 5 6 5 4 3 4 - 3 4 5 4 3 2 | 3 - 2 3 4 3 2 1 1 - - - . . . .",
                "1' - - 7 1' 2' 1' 7 6 - 5 - . . . . | 6 5 4 5 6 5 4 3 2 - 1 - - - . ."
            ],
            RangeLow = 12, RangeHigh = 28, Legato = 0.88f, Ornaments = 0.55f, Slides = 0.4f, CallAndResponse = 0.2f
        },
        Arpeggio = [], Kit = DrumKits.Latin, Fill = DrumFillKind.None,
        FillPatterns = ["D:X.xxX.xxXxxxXxXx|T:X...X...X.X.XXXX"],
        Grooves =
        [
            new Groove(0f, "D:X.x...x.X...x..."),
            new Groove(0.55f,
                "D:Xxx..xx.X.o.x.oo|T:....X...x...X...|F:x.x.x.x.x.x.x.x. / D:Xxx..xx.X.o.xxxx|" +
                "T:....X...x...X..x|F:x.x.x.x.x.x.x.x.")
        ],
        ReverbRoom = 0.7f, ReverbReturn = 0.28f, DelayBeats = 0.75f, DelayFeedback = 0.3f, DelayReturn = 0.15f,
        Ending = EndingKind.Stinger, MasterTrimDecibels = 2f
    };

    /// <summary>
    ///     Hindustani: a tanpura drone that never changes chord, a sitar bending its way into a raga, tabla
    ///     joining halfway through and the pace building to a blaze of fast runs.
    /// </summary>
    public static readonly MusicStyle Indian = new()
    {
        TempoMinimum = 76, TempoMaximum = 96, Humanize = 0.006f, TonicLow = 48, TonicHigh = 52,
        Progressions =
        [
            new ProgressionTemplate(MusicalMode.Mixolydian, "I5 | % | % | %"),
            new ProgressionTemplate(MusicalMode.PhrygianDominant, "I5 | % | % | %"),
            new ProgressionTemplate(MusicalMode.Dorian, "i5 | % | % | %"),
            new ProgressionTemplate(MusicalMode.Lydian, "I5 | % | % | %")
        ],
        Forms =
        [
            [
                Section(Intro, 4, 0.3f, Arpeggio | Bass | Pad),
                Section(Drift, 8, 0.4f, Arpeggio | Bass | Pad | Lead),
                Section(Verse, 8, 0.6f, Arpeggio | Bass | Pad | Lead | Drums),
                Section(Chorus, 8, 0.75f, Arpeggio | Bass | Pad | Lead | Drums, B),
                Section(Solo, 8, 0.85f, Arpeggio | Bass | Pad | Lead | Drums) with { Solo = true },
                Section(Solo, 8, 1f, Arpeggio | Bass | Pad | Lead | Drums, C) with { Solo = true },
                Section(Outro, 2, 0.6f, Arpeggio | Bass | Pad | Drums)
            ]
        ],
        Bass = [SubDrone], BassMode = BassLineMode.Drone, Pad = [Harmonium], Lead = [Sitar],
        Melody = new MelodySettings
        {
            Hooks =
            [
                "1 - - - - 7, 1 2 1 - - - . . . . | ~3 - - - 2 - 1 - 7, - 1 - - - . .",
                "5 - - - ~6 - 5 - 4 3 4 5 - - . . | 6 5 4 3 ~4 - 3 - 2 - 1 - - - . .",
                "1' - - - ~7 - 1' - 2' 1' 7 6 5 - - - | 6 7 6 5 4 5 4 3 2 3 2 1 1 - - -"
            ],
            Licks =
            [
                "1 2 3 4 3 2 3 4 5 4 3 4 5 6 5 4 | 6 5 4 3 5 4 3 2 4 3 2 1 1 - - -",
                "1' 7 6 7 1' 7 6 5 6 5 4 5 6 5 4 3 | 4 3 2 3 4 3 2 1 1 - - - 1 - - -",
                "5 5 6 5 4 4 5 4 3 3 4 3 2 2 3 2 | 1 2 3 4 5 6 7 1' 1' - - - 1 - - -"
            ],
            RangeLow = 12, RangeHigh = 28, Legato = 1f, Ornaments = 0.4f, Slides = 0.5f
        },
        Arpeggio = [Sitar], ArpeggioMode = ArpeggioMode.Pattern, ArpeggioStepTicks = 6,
        ArpeggioPatterns = ["1 2 2 0 0 0 0 0", "1 2 2 0"], Kit = DrumKits.Latin,
        FillPatterns = ["G:XxxXxxXxxXxxXxxX|N:X..X..X..X..X..."],
        Grooves =
        [
            new Groove(0f, "G:X.....x.X.......|N:X.......X......."),
            new Groove(0.55f,
                "G:X.xxX.x.x.xxX.x.|N:X...x.......x...|B:..x...xx..x...xx / G:X.xxX.x.x.xxX.xx|" +
                "N:X...x...........|B:..x...xx..x...xx"),
            new Groove(0.9f, "G:XxxxXxxxXxxxXxxx|N:X...X.....X.X...|B:..xx..xx..xx..xx")
        ],
        ReverbRoom = 0.8f, ReverbReturn = 0.26f, DelayBeats = 1f, DelayFeedback = 0.25f, DelayReturn = 0.1f
    };

    /// <summary>
    ///     East Asian: a pentatonic melody bent and shaken by an erhu or bamboo flute over rippling zither
    ///     runs, open fifths and a few deep drum strokes with silence between them.
    /// </summary>
    public static readonly MusicStyle EastAsian = new()
    {
        TempoMinimum = 72, TempoMaximum = 96, Humanize = 0.012f, TonicLow = 48, TonicHigh = 56,
        Progressions =
        [
            new ProgressionTemplate(MusicalMode.MajorPentatonic, "Isus2 | % | vi | %"),
            new ProgressionTemplate(MusicalMode.MajorPentatonic, "I | vi | I | Vsus4"),
            new ProgressionTemplate(MusicalMode.MinorPentatonic, "i | bIII | bVII | i"),
            new ProgressionTemplate(MusicalMode.MajorPentatonic, "I | % | IVsus2 | I")
        ],
        Forms =
        [
            [
                Section(Intro, 4, 0.3f, Pad | Arpeggio),
                Section(Verse, 8, 0.5f, Pad | Arpeggio | Lead | Bass),
                Section(Chorus, 8, 0.75f, Pad | Arpeggio | Lead | Bass | Drums, B) with { Fill = true },
                Section(Breakdown, 8, 0.4f, Pad | Lead, C),
                Section(Chorus, 8, 0.85f, Pad | Arpeggio | Lead | Bass | Drums, B) with { Fill = true },
                Section(Outro, 4, 0.3f, Pad | Arpeggio)
            ]
        ],
        Bass = [Cello], BassPatterns = ["R-------", "R---5---"], Pad = [], Lead = [Erhu, BreathyFlute, Koto],
        Melody = new MelodySettings
        {
            Hooks =
            [
                "5 - - - 6 - 1' - | 6 - 5 - 3 - - -", "1' - 2' - 3' - - 2' | 1' - 6 - 5 - - .",
                "3 - 5 - 6 - - - | 5 - 3 - 2 - - .", "2 3 5 - 6 1' 2' - | 3' - - 2' 1' - - ."
            ],
            RangeLow = 12, RangeHigh = 30, Legato = 0.98f, Ornaments = 0.35f, Slides = 0.5f
        },
        Arpeggio = [Koto], ArpeggioMode = ArpeggioMode.Pattern, ArpeggioStepTicks = 6,
        ArpeggioPatterns = ["0 1 2 3 4 3 2 1", "0 2 1 3 2 4 3 5", "0 1 2 4"], Kit = DrumKits.Epic,
        Fill = DrumFillKind.Epic,
        Grooves =
        [
            new Groove(0f, "A:X.......x......."),
            new Groove(0.7f,
                "A:X.....x.X...x...|R:....x.......x.xx|L:......x.......x. / A:X.....x.X.x.X...|" +
                "R:....x.......x...|L:......x.....x.x.")
        ],
        DrumReverb = 0.3f, ReverbRoom = 0.88f, ReverbReturn = 0.4f, DelayBeats = 1f, DelayFeedback = 0.35f,
        DelayReturn = 0.2f, MasterTrimDecibels = 2f
    };
}
