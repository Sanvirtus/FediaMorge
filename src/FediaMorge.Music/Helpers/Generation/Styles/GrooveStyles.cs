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

/// <summary>Music for dancing in good shoes: funk, disco, soul and gospel.</summary>
public static class GrooveStyles
{
    /// <summary>
    ///     Funk: everything on the one, a slapped bass line and muted sixteenth guitar interlocking around a
    ///     dry, syncopated break, with horn stabs instead of a melody.
    /// </summary>
    public static readonly MusicStyle Funk = new()
    {
        TempoMinimum = 98, TempoMaximum = 112, Swing = 0.12f, SwingPairTicks = 6, Humanize = 0.004f,
        TonicLow = 45, TonicHigh = 52, ExtensionChance = 0.6f,
        Progressions =
        [
            new ProgressionTemplate(MusicalMode.Dorian, "i9 | % | % | %"),
            new ProgressionTemplate(MusicalMode.Mixolydian, "I9 | % | % | %"),
            new ProgressionTemplate(MusicalMode.Dorian, "i7 | % | IV9 | %"),
            new ProgressionTemplate(MusicalMode.Mixolydian, "I9 | % | IV9 | I9")
        ],
        Forms =
        [
            [
                Section(Intro, 4, 0.55f, Drums | Bass),
                Section(Verse, 8, 0.7f, Drums | Bass | Chords | Arpeggio) with { Fill = true },
                Section(Chorus, 8, 0.9f, Drums | Bass | Chords | Lead | Arpeggio, B) with { Crash = true, Fill = true },
                Section(Verse, 8, 0.75f, Drums | Bass | Chords | Arpeggio) with { Fill = true },
                Section(Solo, 8, 0.85f, Drums | Bass | Chords | Lead, C) with { Solo = true, Fill = true },
                Section(Chorus, 8, 1f, Drums | Bass | Chords | Lead | Arpeggio, B) with { Crash = true },
                Section(Outro, 4, 0.6f, Drums | Bass)
            ]
        ],
        Chords = [FunkGuitar, Clavinet],
        CompingPatterns =
        [
            "..xX..xX..xX.xx. / ..xX..xX.xX.X...", "X..x..xX.xx..x.. / X..x..xX.x.xX.x.",
            ".x.X.xx..x.X.xx. / .x.X.xx.X..X...."
        ],
        ChordLow = 2, ChordHigh = 19, ChordMaximumNotes = 3, Bass = [SlapBass],
        BassPatterns =
        [
            "R..R......O.7.O. / R..R..3.4..5..7.", "R...R.O...R.7.5. / R...R.O.3.4.R...",
            "R.R...O...7R..5. / R.R...O...5.4.3."
        ],
        Lead = [BrassStab, Saxophone],
        Melody = new MelodySettings
        {
            Hooks =
            [
                "1' . 1' . . . 7 1' . . . . . . . . | . . . . . . . . 5 7 1' . 1' . . .",
                ". . . . 1' . . 1' . . 7 . 5 . . . | . . . . . . . . . . 5 7 1' . . .",
                "5 . 5 7 . 5 . . 1' . . . . . . . | 5 . 5 7 . 5 . . 4 . 3 . 1 . . ."
            ],
            Licks =
            [
                "1 . 3 4 . 5 . 7 . 5 4 . 3 . 1 . | . . 5 7 1' . 7 5 7 . 5 4 5 . . .",
                "1' . 1' 7 . 5 7 . 5 4 . 3 1 . . . | . 1 3 4 . 3 4 5 . 7 5 . 1' - - ."
            ],
            RangeLow = 10, RangeHigh = 27, Legato = 0.55f, Slides = 0.1f, HarmonySteps = [-2]
        },
        Arpeggio = [], ArpeggioMode = ArpeggioMode.None, ArpeggioPatterns = ["0 0 1 0", "0 1 0 2 0 1"],
        Kit = DrumKits.Studio, Fill = DrumFillKind.TomRun,
        FillPatterns =
        [
            "K:X.x.......X.....|S:....X..x.xXxX.Xx",
            "K:X..X..X.........|S:..x..x.xXxX.....|U:............X.x.|L:..............xX"
        ],
        Grooves =
        [
            new Groove(0f,
                "K:X.x.......X..x..|S:....X..o.o..X..o|H:X.x.X.x.X.x.X.x. / K:X.x...x...X.....|" +
                "S:....X..o.o..X.o.|H:X.x.X.x.X.x.X.x."),
            new Groove(0.75f,
                "K:X.x....x..X..x..|S:....X..o.o.oX..o|H:XxxxXxxxXxxxXxxx|O:......x......... / " +
                "K:X.x....x..Xx....|S:....X..o.o.oX.o.|H:XxxxXxxxXxxxXx..|O:..............X.")
        ],
        DrumReverb = 0.05f, ReverbRoom = 0.45f, ReverbReturn = 0.08f, DelayBeats = 0.5f, DelayFeedback = 0.2f,
        DelayReturn = 0.1f, Ending = EndingKind.Stinger
    };

    /// <summary>
    ///     Disco: a four-on-the-floor kick with sizzling off-beat hats, a bass jumping in octaves, a scratching
    ///     sixteenth guitar, sweeping violins that answer the tune and a backing choir.
    /// </summary>
    public static readonly MusicStyle Disco = new()
    {
        TempoMinimum = 114, TempoMaximum = 124, Humanize = 0.003f, TonicLow = 45, TonicHigh = 53,
        ExtensionChance = 0.7f,
        Progressions =
        [
            new ProgressionTemplate(MusicalMode.Dorian, "i7 | IV7 | i7 | IV7"),
            new ProgressionTemplate(MusicalMode.Aeolian, "i7 | iv7 | bVII7 | bIIImaj7"),
            new ProgressionTemplate(MusicalMode.Ionian, "IVmaj7 | iii7 | ii7 | Imaj7"),
            new ProgressionTemplate(MusicalMode.Ionian, "Imaj7 | vi7 | ii7 | V7")
        ],
        Forms =
        [
            [
                Section(Intro, 8, 0.55f, Drums | Bass),
                Section(Verse, 8, 0.7f, Drums | Bass | Chords | Arpeggio) with { Fill = true },
                Section(Chorus, 8, 0.9f, Drums | Bass | Chords | Lead | Pad | Arpeggio, B) with
                {
                    Crash = true, Fill = true
                },
                Section(Verse, 8, 0.75f, Drums | Bass | Chords | Arpeggio) with { Fill = true },
                Section(Breakdown, 8, 0.5f, Drums | Pad | Lead, C),
                Section(Chorus, 8, 1f, Drums | Bass | Chords | Lead | Pad | Arpeggio, B) with { Crash = true },
                Section(Outro, 8, 0.55f, Drums | Bass)
            ]
        ],
        Chords = [FunkGuitar, DancePiano],
        CompingPatterns = ["x.xXx.xXx.xXx.x. / x.xXx.xXx.X.X.x.", "..xX..xX..xX.xX.", "xxXx.xXx.xXxx.X."],
        ChordLow = 0, ChordHigh = 17, Bass = [ElectricBass, SawBass],
        BassPatterns = ["R.O.R.O.R.O.R.O.", "R.OOR.OOR.OO5.7.", "R.O.R.O.5.O.7.O. / R.O.R.O.3.4.5.O."],
        Pad = [DiscoStrings], Lead = [DiscoStrings, BackingVocals],
        Melody = new MelodySettings
        {
            Hooks =
            [
                "5 - - . 5 6 . 7 . 1' - - . . . . | 5' 4' 3' 2' 1' 7 6 5 6 - - - . . . .",
                "3' - 2' 1' - . 6 - 1' - 6 5 - - . . | . . . . 5 6 1' 2' 3' - - - . . . .",
                "1' . 1' 1' . 7 . 1' - - . . 5 - 6 - | 1' . 1' 1' . 2' . 3' - - - - . . . .",
                "5' - - - - - 3' - 4' - - - - - 2' - | 3' 2' 1' 7 6 - - - 5 - - - . . . ."
            ],
            RangeLow = 12, RangeHigh = 33, Legato = 0.88f, Slides = 0.1f
        },
        Arpeggio = [ElectricPiano], ArpeggioMode = ArpeggioMode.Pattern, ArpeggioPatterns = ["0 2 1 3"],
        Kit = DrumKits.Studio, Fill = DrumFillKind.TomRun,
        FillPatterns =
        [
            "K:X...X...X...X...|S:....X...XxxxXxXx",
            "K:X...X...X...X...|U:........XX......|M:..........XX....|L:............XXXX"
        ],
        Grooves =
        [
            new Groove(0f, "K:X...X...X...X...|O:..X...X...X...X."),
            new Groove(0.6f,
                "K:X...X...X...X...|S:....X.......X...|O:..X...X...X...X.|H:X..xX..xX..xX..x / " +
                "K:X...X...X...X...|S:....X.......X..x|O:..X...X...X...X.|H:X..xX..xX..xX..x"),
            new Groove(0.85f,
                "K:X...X...X...X...|S:....X.......X...|C:....X.......X...|O:..X...X...X...X.|" +
                "H:XxxxXxxxXxxxXxxx|T:x.xxx.xxx.xxx.xx|G:..xx..x...xx..x.")
        ],
        Sidechain = 0.15f, ReverbRoom = 0.65f, ReverbReturn = 0.2f, DelayBeats = 0.5f, DelayFeedback = 0.25f,
        DelayReturn = 0.12f, Ending = EndingKind.Stinger
    };

    /// <summary>
    ///     Sixties and seventies soul: a singing lead with bends and turns, a warm electric bass that walks
    ///     between chords, gospel keys, a tambourine on the backbeat and voices answering every line.
    /// </summary>
    public static readonly MusicStyle Soul = new()
    {
        TempoMinimum = 84, TempoMaximum = 104, Swing = 0.1f, SwingPairTicks = 6, Humanize = 0.008f,
        SnareDelay = 0.008f, TonicLow = 46, TonicHigh = 54, ExtensionChance = 0.6f,
        Progressions =
        [
            new ProgressionTemplate(MusicalMode.Ionian, "I | iii7 | IV | V7"),
            new ProgressionTemplate(MusicalMode.Ionian, "Imaj7 | vi7 | ii7 | V7"),
            new ProgressionTemplate(MusicalMode.Ionian, "I | I7 | IV | iv"),
            new ProgressionTemplate(MusicalMode.Ionian, "I | vi7 | IVmaj7 ii7 | V7"),
            new ProgressionTemplate(MusicalMode.Dorian, "i7 | IV9 | i7 | IV9")
        ],
        Forms =
        [
            [
                Section(Intro, 4, 0.35f, Chords | Pad),
                Section(Verse, 8, 0.55f, Drums | Bass | Chords | Lead),
                Section(Chorus, 8, 0.8f, Drums | Bass | Chords | Pad | Lead, B) with { Crash = true, Fill = true },
                Section(Verse, 8, 0.6f, Drums | Bass | Chords | Lead | Pad),
                Section(Chorus, 8, 0.85f, Drums | Bass | Chords | Pad | Lead, B) with { Crash = true, Fill = true },
                Section(Bridge, 8, 0.7f, Drums | Bass | Chords | Pad | Lead, C) with { KeyShift = 1 },
                Section(Chorus, 8, 0.95f, Drums | Bass | Chords | Pad | Lead, B) with { Crash = true, KeyShift = 1 },
                Section(Outro, 4, 0.35f, Chords | Pad) with { KeyShift = 1 }
            ]
        ],
        Chords = [ElectricPiano, CleanGuitar],
        CompingPatterns = ["X...x..X...x..x.", "X-..x-X-..x-x...", "..X.x...X..xx..."], ChordLow = 0,
        ChordHigh = 17, Bass = [ElectricBass],
        BassPatterns = ["R..R..5.R.3.4.5. / R..R..5.O.7.5.3.", "R-....R.5-..6.O.", "R..5..O.R..5.67."],
        Pad = [BackingVocals, GospelOrgan], Lead = [Voice, Saxophone],
        Melody = new MelodySettings
        {
            Hooks =
            [
                "5 - 6 . 1' - - - 6 5 - - 3 - . . | . . 5 6 5 3 - - 2 - 1 - - - . .",
                "3' - - - 2' 1' - . 6 - 1' - . . . . | 6 - 5 - 3 - 5 - - - - - . . . .",
                ". . 1' - 1' 2' - 3' - - 2' - 1' - . . | . . 6 - 1' 6 - 5 - - - - . . . .",
                "5 . 5 . 6 - 5 3 - - . . 5 - 6 - | 1' - - 6 5 - 3 - 2 - - - . . . ."
            ],
            RangeLow = 12, RangeHigh = 29, Legato = 0.94f, Ornaments = 0.12f, Slides = 0.35f, CallAndResponse = 0.3f
        },
        Kit = DrumKits.Studio, Fill = DrumFillKind.None,
        FillPatterns = ["K:X.......X.......|S:....X..xX.xxX...|L:.............xxX"],
        Grooves =
        [
            new Groove(0f, "K:X..x....X.x.....|S:....X.......X...|H:X.x.X.x.X.x.X.x."),
            new Groove(0.7f,
                "K:X..x....X.x.....|S:....X..o....X..o|H:X.x.X.x.X.x.X.x.|T:....X.......X... / " +
                "K:X..x..x.X.x.....|S:....X..o....X.o.|H:X.x.X.x.X.x.X...|O:..............x.|" +
                "T:....X.......X...")
        ],
        ReverbRoom = 0.65f, ReverbReturn = 0.25f, DelayReturn = 0f, MasterTrimDecibels = 1f
    };

    /// <summary>
    ///     Gospel: a Hammond organ and a rolling piano in a churchy triplet feel, a choir answering the
    ///     soloist, hand claps on two and four and a key that climbs for the last chorus.
    /// </summary>
    public static readonly MusicStyle Gospel = new()
    {
        TempoMinimum = 72, TempoMaximum = 96, Humanize = 0.008f, TonicLow = 46, TonicHigh = 53,
        ExtensionChance = 0.3f,
        Progressions =
        [
            new ProgressionTemplate(MusicalMode.Ionian, "I | I7 | IV | iv | I | II7 | V7 | V7"),
            new ProgressionTemplate(MusicalMode.Ionian, "I I7 | IV #iv°7 | I VI7 | ii7 V7"),
            new ProgressionTemplate(MusicalMode.Ionian, "IV | I | V7 | I"),
            new ProgressionTemplate(MusicalMode.Ionian, "I | IV | I VI7 | II7 V7")
        ],
        Forms =
        [
            [
                Section(Intro, 4, 0.4f, Chords | Pad),
                Section(Verse, 8, 0.6f, Drums | Bass | Chords | Lead) with { Fill = true },
                Section(Chorus, 8, 0.85f, Drums | Bass | Chords | Lead | Pad, B)
                    with
                    {
                        Crash = true, Fill = true
                    },
                Section(Verse, 8, 0.7f, Drums | Bass | Chords | Lead | Pad) with { Fill = true },
                Section(Chorus, 8, 0.9f, Drums | Bass | Chords | Lead | Pad, B) with { Crash = true, Fill = true },
                Section(Chorus, 8, 1f, Drums | Bass | Chords | Lead | Pad, B)
                    with
                    {
                        Crash = true, Fill = true, KeyShift = 1
                    },
                Section(Chorus, 8, 1f, Drums | Bass | Chords | Lead | Pad, B) with { Crash = true, KeyShift = 2 },
                Section(Outro, 4, 0.5f, Chords | Pad) with { KeyShift = 2 }
            ]
        ],
        Chords = [GospelOrgan, GrandPiano], CompingPatterns = ["X.xX.xX.xX.x", "X--..xX--X.x", "B.XX.X5.XX.X"],
        ChordLow = 0, ChordHigh = 19, Bass = [ElectricBass],
        BassPatterns = ["R....55...67", "R..3..4..5..", "R....RO....5"], Pad = [BackingVocals, Choir],
        Lead = [Voice],
        Melody = new MelodySettings
        {
            Hooks =
            [
                "5 - 5 6 - 5 1' - 6 1' - - | 6 - 5 3 - 1 2 - 1 1 - -",
                "1' - 1' 1' - 6 5 - - . . . | 6 - 6 1' - 6 5 - - . . .",
                "3' - 3' 2' - 1' 2' - 1' 6 - 5 | 1' - - - - . 5 - 6 1' - .",
                ". . 5 6 - 1' 3' - - 2' - 1' | . . 1' 6 - 5 1' - - - - ."
            ],
            RangeLow = 12, RangeHigh = 29, Legato = 0.93f, Ornaments = 0.2f, Slides = 0.4f, CallAndResponse = 0.6f
        },
        Kit = DrumKits.Studio,
        FillPatterns =
        [
            "K:X.....X.....|S:...X..xxxXXX", "K:X.....X..X..|S:...XxxXxx...|L:.........XXX"
        ],
        Grooves =
        [
            new Groove(0f, "C:...X.....X..|K:X.....X....."),
            new Groove(0.6f, "K:X.....X..x..|S:...X.....X..|C:...X.....X..|H:X.xX.xX.xX.x"),
            new Groove(0.85f, "K:X....xX..x.x|S:...X.....X..|C:...X.....X..|Y:X.xX.xX.xX.x|T:x.xX.xx.xX.x")
        ],
        DrumReverb = 0.25f, ReverbRoom = 0.85f, ReverbReturn = 0.3f, Ending = EndingKind.Ring
    };
}
