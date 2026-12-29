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

/// <summary>Jazz from the small club to the ballroom.</summary>
public static class JazzStyles
{
    /// <summary>
    ///     Small-combo swing: a walking upright bass, a ride cymbal that sings, rootless comping behind the
    ///     beat, a catchy head and choruses improvised from a bebop vocabulary.
    /// </summary>
    public static readonly MusicStyle Jazz = new()
    {
        TempoMinimum = 132, TempoMaximum = 176, Swing = 0.72f, Humanize = 0.008f, TonicLow = 48, TonicHigh = 57,
        ExtensionChance = 1f, TritoneSubstitutionChance = 0.3f,
        Progressions =
        [
            new ProgressionTemplate(MusicalMode.Ionian, "ii7 | V7 | Imaj7 | Imaj7 | ii7 | V7 | Imaj7 | VI7"),
            new ProgressionTemplate(MusicalMode.Ionian,
                "Imaj7 vi7 | ii7 V7 | iii7 VI7 | ii7 V7 | Imaj7 vi7 | ii7 V7 | Imaj7 | ii7 V7"),
            new ProgressionTemplate(MusicalMode.Ionian, "iii7 | VI7 | ii7 | V7 | Imaj7 | IV7 | iii7 VI7 | ii7 V7"),
            new ProgressionTemplate(MusicalMode.Aeolian, "iiø7 | V7 | i7 | i7 | iiø7 | V7 | i7 | bVI7 V7")
        ],
        Forms =
        [
            [
                Section(Intro, 4, 0.35f, Drums | Bass | Chords),
                Section(Verse, 8, 0.6f, Drums | Bass | Chords | Lead),
                Section(Verse, 8, 0.65f, Drums | Bass | Chords | Lead, B),
                Section(Solo, 8, 0.75f, Drums | Bass | Chords | Lead) with { Solo = true },
                Section(Solo, 8, 0.85f, Drums | Bass | Chords | Lead, B) with { Solo = true, Fill = true },
                Section(Verse, 8, 0.7f, Drums | Bass | Chords | Lead),
                Section(Outro, 4, 0.4f, Drums | Bass | Chords)
            ]
        ],
        Chords = [GrandPiano, CleanGuitar], RootlessComp = true,
        CompingPatterns = ["X..X.... / ...X..X.", "...X.... / .X...X..", "X.....x. / ...X...."], ChordLow = 0,
        ChordHigh = 17, Bass = [RoundUprightBass], BassMode = BassLineMode.Walking,
        Lead = [MutedTrumpet, Saxophone, Trumpet, Vibes],
        Melody = new MelodySettings
        {
            Hooks =
            [
                "5 - 6 - 1' - . 6 | 5 - - 3 - . . .", ". 1 3 5 6 - 5 . | . 6 . 5 3 - - .",
                "3 - . 3 . 2 - 1 | 2 - . 2 . 1 - .", "5 . 5 . 6 5 . 3 | 5 - - - . 1' - ."
            ],
            Licks =
            [
                "1 2 3 5 7 6 5 3 | 4 2 7, 2 1 - . .", ". 5 6 7 1' 7 6 5 | #4 4 3 1 2 - . .",
                "3' 1' 6 5 3 5 6 1' | 2' b2' 1' 7 5 - . .", "5 - 3 5 - 7 - 6 | 5 #4 4 2 3 - . .",
                ". . 1' 7 b7 6 b6 5 | 3 5 1 2 3 - . .", "1 3 5 7 9 7 5 3 | 2 4 6 1' 7 - . ."
            ],
            RangeLow = 12, RangeHigh = 31, Legato = 0.86f, Ornaments = 0.05f, Slides = 0.1f
        },
        Kit = DrumKits.Swing, Fill = DrumFillKind.None,
        FillPatterns =
        [
            "Y:X...........|S:...xxxX.xx.X|K:X.....x..x..",
            "S:X.xx.xX.x...|U:.........xx.|L:..........xx|H:...X.....X.."
        ],
        Grooves =
        [
            new Groove(0f, "Y:X..X.xX..X.x|H:...X.....X.."),
            new Groove(0.55f,
                "Y:X..X.xX..X.x|H:...X.....X..|K:o..o..o..o..|S:.....?.....? / Y:X..X.xX..X.x|H:...X.....X..|" +
                "K:o..o..o..o..|S:..o.....?..."),
            new Groove(0.8f,
                "Y:X..X.xX..X.x|H:...X.....X..|K:o..o.xo..o..|S:..o..x...o.? / Y:X..X.xX..X.x|H:...X.....X..|" +
                "K:x..o..o..o.x|S:.....o..x...")
        ],
        ReverbRoom = 0.55f, ReverbReturn = 0.22f, DelayReturn = 0f, Ending = EndingKind.Ring,
        MasterTrimDecibels = 1f
    };

    /// <summary>A late-night jazz ballad: brushes, long chords and a breathy horn taking its time.</summary>
    public static readonly MusicStyle JazzBallad = Jazz with
    {
        TempoMinimum = 58, TempoMaximum = 72, Swing = 0.6f, Chords = [GrandPiano, ElectricPiano],
        CompingPatterns = ["X-------", "X---x---", "X----X--"], BassMode = BassLineMode.Pattern,
        BassPatterns = ["R---5---", "R--.5-7-", "R-----5-"], Lead = [Saxophone, MutedTrumpet],
        Melody = new MelodySettings
        {
            Hooks =
            [
                "5 - - 3' - - 2' 1' | 7 - - - 6 - 5 .", "3 - 5 - 7 - - 6 | 5 - - - - - . .",
                "1' - 7 6 5 - - - | 6 - 5 3 2 - - .", ". 5 6 7 3' - - 2' | 1' - - 6 5 - - ."
            ],
            Licks =
            [
                "1 2 3 5 7 6 5 3 | 4 2 7, 2 1 - . .", ". 5 6 7 1' 7 6 5 | #4 4 3 1 2 - . .",
                "3' 1' 6 5 3 5 6 1' | 2' b2' 1' 7 5 - . ."
            ],
            RangeLow = 12, RangeHigh = 30, Legato = 0.97f, Ornaments = 0.15f, Slides = 0.3f
        },
        Kit = DrumKits.Brushes,
        Grooves =
        [
            new Groove(0f, "Y:X..x.xX..x.x"),
            new Groove(0.5f, "Y:X..x.xX..x.x|H:...x.....x..|S:o..x..o..x..|K:o.....o.....")
        ]
    };

    /// <summary>
    ///     Big band swing: brass and saxophone sections trading riffs over a driving walking bass, with four-
    ///     to-the-bar guitar, stabs, drum breaks and a final shout chorus.
    /// </summary>
    public static readonly MusicStyle BigBand = new()
    {
        TempoMinimum = 144, TempoMaximum = 184, Swing = 0.72f, TonicLow = 46, TonicHigh = 53,
        ExtensionChance = 0.4f,
        Progressions =
        [
            new ProgressionTemplate(MusicalMode.Ionian, "I6 | I6 | ii7 | V7 | ii7 | V7 | I6 | V7"),
            new ProgressionTemplate(MusicalMode.Mixolydian,
                "I7 | IV7 | I7 | I7 | IV7 | IV7 | I7 | I7 | V7 | IV7 | I7 | V7"),
            new ProgressionTemplate(MusicalMode.Ionian,
                "I6 vi7 | ii7 V7 | I6 vi7 | ii7 V7 | I7 | IV7 | I6 V7 | I6")
        ],
        Forms =
        [
            [
                Section(Intro, 4, 0.7f, Drums | Bass | Chords) with { Fill = true },
                Section(Verse, 8, 0.75f, Drums | Bass | Chords | Lead) with { Fill = true },
                Section(Verse, 8, 0.8f, Drums | Bass | Chords | Lead | Arpeggio) with { Fill = true },
                Section(Solo, 8, 0.75f, Drums | Bass | Lead) with { Solo = true, Fill = true },
                Section(Bridge, 8, 0.85f, Drums | Bass | Chords | Lead | Arpeggio, C) with { Fill = true },
                Section(Chorus, 8, 1f, Drums | Bass | Chords | Lead | Arpeggio, B)
                    with
                    {
                        Crash = true, Fill = true, KeyShift = 1
                    },
                Section(Outro, 4, 0.9f, Drums | Bass | Chords) with { KeyShift = 1 }
            ],
            [
                Section(Intro, 4, 0.7f, Drums | Bass | Chords) with { Fill = true },
                Section(Verse, 12, 0.75f, Drums | Bass | Chords | Lead) with { Fill = true },
                Section(Solo, 12, 0.8f, Drums | Bass | Lead) with { Solo = true, Fill = true },
                Section(Chorus, 12, 1f, Drums | Bass | Chords | Lead | Arpeggio, B)
                    with
                    {
                        Crash = true, Fill = true
                    },
                Section(Outro, 4, 0.9f, Drums | Bass | Chords)
            ]
        ],
        Chords = [BrassStab],
        CompingPatterns = ["...X...X / X......X", "X..X.... / ......X-", ".X.X..X- / ........"], ChordLow = 5,
        ChordHigh = 26, ChordMaximumNotes = 5, Bass = [RoundUprightBass], BassMode = BassLineMode.Walking,
        Lead = [Trumpet, Clarinet, Saxophone],
        Melody = new MelodySettings
        {
            Hooks =
            [
                "5 . 5 6 . 1' . . | 5 . 5 6 . 3 . .", "1' - . 6 . 5 3 5 | 6 - . . . . . .",
                ". 5 1' 5 . 6 - 5 | 3 - 1 - . . . .", "3 #3 . 5 . 6 . 1' | . 1' . 6 5 - . ."
            ],
            Licks =
            [
                "1 2 3 5 7 6 5 3 | 4 2 7, 2 1 - . .", ". 5 6 7 1' 7 6 5 | #4 4 3 1 2 - . .",
                "3' 1' 6 5 3 5 6 1' | 2' b2' 1' 7 5 - . .", "5 - 3 5 - 7 - 6 | 5 #4 4 2 3 - . .",
                ". . 1' 7 b7 6 b6 5 | 3 5 1 2 3 - . .", "1 3 5 7 9 7 5 3 | 2 4 6 1' 7 - . ."
            ],
            RangeLow = 14, RangeHigh = 33, Legato = 0.75f, Slides = 0.15f, CallAndResponse = 0.5f, HarmonySteps = [-2]
        },
        Arpeggio = [CleanGuitar], ArpeggioMode = ArpeggioMode.Pattern, ArpeggioStepTicks = 12,
        ArpeggioPatterns = ["1 2 1 2"], Kit = DrumKits.Swing,
        FillPatterns =
        [
            "S:X.xX.xX.xXXX|K:X..X..X..X..", "S:XXX......X..|U:...XXX......|L:......XXX...|K:X..X..X..X.X"
        ],
        Grooves =
        [
            new Groove(0f, "Y:X..X.xX..X.x|H:...X.....X..|K:x..x..x..x.."),
            new Groove(0.8f,
                "Y:X..X.xX..X.x|H:...X.....X..|K:X..x..X..x..|S:...X.....X.x / Y:X..X.xX..X.x|H:...X.....X..|" +
                "K:X..x..X..x..|S:.....X...X.X")
        ],
        DrumReverb = 0.2f, ReverbRoom = 0.75f, ReverbReturn = 0.24f, Ending = EndingKind.Stinger
    };
}
