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

/// <summary>Fiddles, whistles and campfires: folk, Celtic, medieval and polka.</summary>
public static class FolkStyles
{
    /// <summary>
    ///     Singer-songwriter folk: a finger-picked steel guitar with an alternating thumb, a soft bass, a tune
    ///     plain enough to learn at once, and a voice, harmonica or fiddle carrying it.
    /// </summary>
    public static readonly MusicStyle Folk = new()
    {
        TempoMinimum = 88, TempoMaximum = 112, Humanize = 0.008f, TonicLow = 45, TonicHigh = 52,
        Progressions =
        [
            new ProgressionTemplate(MusicalMode.Ionian, "I | V | vi | IV"),
            new ProgressionTemplate(MusicalMode.Ionian, "I | IV | I | V"),
            new ProgressionTemplate(MusicalMode.Ionian, "I | iii | IV | V"),
            new ProgressionTemplate(MusicalMode.Dorian, "i | bVII | IV | i"),
            new ProgressionTemplate(MusicalMode.Aeolian, "i | bVII | bVI | bVII")
        ],
        Forms =
        [
            [
                Section(Intro, 4, 0.4f, Chords),
                Section(Verse, 8, 0.5f, Chords | Lead),
                Section(Chorus, 8, 0.7f, Chords | Lead | Bass, B),
                Section(Verse, 8, 0.55f, Chords | Lead | Bass),
                Section(Chorus, 8, 0.75f, Chords | Lead | Bass, B),
                Section(Verse, 8, 0.6f, Chords | Lead | Bass),
                Section(Outro, 4, 0.4f, Chords)
            ]
        ],
        Chords = [SteelGuitar], CompingPatterns = ["B.2.5.32B.2.5.3.", "B3252325", "B.3.5.3.B.3.53.."],
        Strum = 0.01f, ChordLow = 0, ChordHigh = 19, Bass = [UprightBass],
        BassPatterns = ["R---5---", "R-----5-"], Lead = [Voice, Harmonica, Fiddle],
        Melody = new MelodySettings
        {
            Hooks =
            [
                "5 - 6 1' - 6 5 - | 3 - 5 - 2 - - .", "1' - 1' 7 6 - 5 - | 6 - 5 3 5 - - .",
                "3 - 3 5 6 - 1' - | 6 - 5 3 2 - 1 -", ". 5 5 6 5 - 3 - | . 2 3 2 1 - - ."
            ],
            RangeLow = 12, RangeHigh = 27, Legato = 0.92f, Ornaments = 0.12f, Slides = 0.2f, HarmonySteps = [-2]
        },
        ReverbRoom = 0.6f, ReverbReturn = 0.16f
    };

    /// <summary>
    ///     An Irish session jig: fiddle, tin whistle and mandolin racing through the same ornamented tune over
    ///     a galloping guitar and a bodhran.
    /// </summary>
    public static readonly MusicStyle CelticJig = new()
    {
        TempoMinimum = 170, TempoMaximum = 192, BarTicks = MusicEngineConstants.TripleTimeBarTicks,
        Humanize = 0.004f, TonicLow = 48, TonicHigh = 55,
        Progressions =
        [
            new ProgressionTemplate(MusicalMode.Ionian, "I | IV | I | V"),
            new ProgressionTemplate(MusicalMode.Mixolydian, "I | bVII | I | bVII"),
            new ProgressionTemplate(MusicalMode.Dorian, "i | bVII | i | bVII"),
            new ProgressionTemplate(MusicalMode.Ionian, "I | V | vi | IV")
        ],
        Forms =
        [
            [
                Section(Intro, 4, 0.5f, Drums | Chords),
                Section(Verse, 8, 0.65f, Chords | Lead | Bass),
                Section(Verse, 8, 0.7f, Drums | Chords | Lead | Bass),
                Section(Chorus, 8, 0.85f, Drums | Chords | Lead | Bass | Arpeggio, B) with { Fill = true },
                Section(Verse, 8, 0.75f, Drums | Chords | Lead | Bass | Arpeggio),
                Section(Chorus, 8, 0.95f, Drums | Chords | Lead | Bass | Arpeggio, B) with { Fill = true },
                Section(Verse, 8, 1f, Drums | Chords | Lead | Bass | Arpeggio, C) with { KeyShift = 2 },
                Section(Outro, 4, 0.6f, Drums | Chords | Bass) with { KeyShift = 2 }
            ]
        ],
        Chords = [Harp], CompingPatterns = ["B.xX.x", "X.xX.x"], Strum = 0.008f, Bass = [Cello],
        BassPatterns = ["R--5--", "R-----"], Lead = [TinWhistle],
        Melody = new MelodySettings
        {
            Hooks =
            [
                "1' 5 3 5 3 5 | 1' 2' 3' 2' 1' 7", "5 6 5 5 3 1 | 2 3 2 2 5 6", "3' 2' 1' 5' 3' 1' | 2' 1' 7 1' - 5",
                "1 3 5 6 5 3 | 5 6 1' 5 3 2"
            ],
            RangeLow = 12, RangeHigh = 31, Legato = 0.8f, Ornaments = 0.4f
        },
        Arpeggio = [Mandolin, Harp], ArpeggioMode = ArpeggioMode.Pattern, ArpeggioStepTicks = 6,
        ArpeggioPatterns = ["0 1 2", "2 1 0"], Kit = DrumKits.Folk,
        Grooves =
        [
            new Groove(0f, "L:X.xX.x"),
            new Groove(0.7f, "L:X.xX.x|T:..xX.x|A:X.....")
        ],
        ReverbRoom = 0.7f, ReverbReturn = 0.2f, Ending = EndingKind.Stinger
    };

    /// <summary>An Irish reel: the same band in a flat-out four-four.</summary>
    public static readonly MusicStyle CelticReel = CelticJig with
    {
        TempoMinimum = 184, TempoMaximum = 208, BarTicks = MusicEngineConstants.CommonTimeBarTicks,
        CompingPatterns = ["B.xxX.xx", "X.xXx.X."], BassPatterns = ["R---5---", "R---R-5-"],
        Melody = new MelodySettings
        {
            Hooks =
            [
                "1' 5 3 5 1' 5 3 5 | 1' 2' 3' 1' 2' 7 5 7", "5 - 5 6 5 3 1 3 | 5 6 1' 6 5 3 2 -",
                "3' - 1' 3' 5' 3' 1' 3' | 2' 3' 2' 1' 7 5 6 7", "1 - 1 3 5 3 1 3 | 7, - 7, 2 5 2 7, 2"
            ],
            RangeLow = 12, RangeHigh = 31, Legato = 0.8f, Ornaments = 0.35f
        },
        ArpeggioPatterns = ["0 1 2 1"],
        Grooves =
        [
            new Groove(0f, "L:X.xxX.xx"),
            new Groove(0.7f, "L:X.xxX.xx|T:..x...x.|A:X.......")
        ]
    };

    /// <summary>
    ///     A medieval estampie: a shawm, recorder or fiddle over an open-fifth drone, a lute, a frame drum and
    ///     a jingling tambourine, in modes with no leading note.
    /// </summary>
    public static readonly MusicStyle Medieval = new()
    {
        TempoMinimum = 120, TempoMaximum = 150, BarTicks = MusicEngineConstants.TripleTimeBarTicks,
        Humanize = 0.01f, TonicLow = 48, TonicHigh = 55,
        Progressions =
        [
            new ProgressionTemplate(MusicalMode.Dorian, "i5 | % | bVII5 | i5"),
            new ProgressionTemplate(MusicalMode.Mixolydian, "I5 | bVII5 | I5 | %"),
            new ProgressionTemplate(MusicalMode.Dorian, "i5 | bVII5 | bVI5 | bVII5"),
            new ProgressionTemplate(MusicalMode.Aeolian, "i5 | % | v5 | i5")
        ],
        Forms =
        [
            [
                Section(Intro, 4, 0.35f, Bass | Chords),
                Section(Verse, 8, 0.6f, Bass | Chords | Lead | Drums),
                Section(Chorus, 8, 0.8f, Bass | Chords | Lead | Drums | Pad, B) with { Fill = true },
                Section(Verse, 8, 0.65f, Bass | Chords | Lead | Drums),
                Section(Chorus, 8, 0.85f, Bass | Chords | Lead | Drums | Pad, B) with { Fill = true },
                Section(Outro, 4, 0.35f, Bass | Chords)
            ]
        ],
        Chords = [Oud, Harp, Mandolin], CompingPatterns = ["X..x..", "B.3B.3", "X.xX.x"], Strum = 0.01f,
        ChordLow = 0, ChordHigh = 14, ChordMaximumNotes = 3, Bass = [SubDrone], BassMode = BassLineMode.Drone,
        Pad = [Harmonium, Choir], Lead = [DoubleReed, TinWhistle, Fiddle],
        Melody = new MelodySettings
        {
            Hooks =
            [
                "1 - 2 3 - 2 | 1 - 7, 5, - - | 1 - 2 3 - 4 | 5 - - - - .",
                "5 - 5 4 - 3 | 4 - 3 2 - 1 | 5 - 5 6 - 5 | 4 - 3 1 - .",
                "1' - 7 5 - 6 | 7 - 5 4 - 3 | 5 - 4 3 2 1 | 2 - - 1 - ."
            ],
            RangeLow = 12, RangeHigh = 26, Legato = 0.88f, Ornaments = 0.4f
        },
        Kit = DrumKits.Folk, Fill = DrumFillKind.None,
        Grooves =
        [
            new Groove(0f, "L:X.....|T:...x.."),
            new Groove(0.7f, "L:X..x..|T:..xX.x|D:...o.o")
        ],
        ReverbRoom = 0.88f, ReverbDamp = 0.45f, ReverbReturn = 0.35f, DelayReturn = 0f, Ending = EndingKind.Ring,
        MasterTrimDecibels = 2f
    };

    /// <summary>
    ///     Polka: an accordion galloping over tuba on the beat and chords off it, clarinets in thirds and a
    ///     snare that cannot sit still.
    /// </summary>
    public static readonly MusicStyle Polka = new()
    {
        TempoMinimum = 116, TempoMaximum = 132, Humanize = 0.004f, TonicLow = 46, TonicHigh = 53,
        Progressions =
        [
            new ProgressionTemplate(MusicalMode.Ionian, "I | V7 | V7 | I"),
            new ProgressionTemplate(MusicalMode.Ionian, "I | IV | V7 | I"),
            new ProgressionTemplate(MusicalMode.Ionian, "I | I | V7 | V7 | V7 | V7 | I | I")
        ],
        Forms =
        [
            [
                Section(Intro, 4, 0.7f, Drums | Bass | Chords),
                Section(Verse, 8, 0.75f, Drums | Bass | Chords | Lead) with { Fill = true },
                Section(Chorus, 8, 0.9f, Drums | Bass | Chords | Lead, B) with { Fill = true },
                Section(Verse, 8, 0.8f, Drums | Bass | Chords | Lead) with { Fill = true },
                Section(Bridge, 8, 0.85f, Drums | Bass | Chords | Lead, C) with { KeyShift = 5, Fill = true },
                Section(Chorus, 8, 1f, Drums | Bass | Chords | Lead, B) with { KeyShift = 5 },
                Section(Outro, 2, 0.8f, Drums | Bass | Chords) with { KeyShift = 5 }
            ]
        ],
        Chords = [Accordion], CompingPatterns = ["..X...X...X...X.", "..X...X...X.x.X."], ChordLow = 0,
        ChordHigh = 16, Bass = [Tuba], BassPatterns = ["R...5...R...5...", "R...L...R...5..."],
        Lead = [Clarinet, Accordion, Trumpet],
        Melody = new MelodySettings
        {
            Hooks =
            [
                "5 . 5 6 5 . 3 . | 5 . 3 . 1 . . .", "1' . 1' 7 6 . 5 . | 6 6 6 5 4 . . .",
                "3' 3' 2' 1' 7 . 2' . | 2' 2' 1' 7 1' . . .", "1 3 5 3 6 . 5 . | 4 2 4 2 3 . 1 ."
            ],
            RangeLow = 12, RangeHigh = 30, Legato = 0.65f, Ornaments = 0.2f, HarmonySteps = [-2]
        },
        Kit = DrumKits.Folk, FillPatterns = ["S:X.xxX.xxXxxxX...|K:X...X...X...X..."],
        Grooves =
        [
            new Groove(0f, "K:X...X...X...X...|S:..X...X...X...X.|H:x.x.x.x.x.x.x.x."),
            new Groove(0.8f, "K:X...X...X...X...|S:..X...Xx..X...Xx|H:x.x.x.x.x.x.x.x.|T:..x...x...x...x.")
        ],
        ReverbRoom = 0.5f, ReverbReturn = 0.14f, Ending = EndingKind.Stinger
    };
}
