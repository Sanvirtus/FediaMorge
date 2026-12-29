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

/// <summary>South of the border and across the sea: bossa nova, salsa, tango and flamenco.</summary>
public static class LatinStyles
{
    /// <summary>
    ///     Bossa nova: a nylon guitar whose thumb keeps two while the fingers syncopate, a cross-stick clave,
    ///     shakers, rich sevenths and a melody murmured slightly behind the beat.
    /// </summary>
    public static readonly MusicStyle BossaNova = new()
    {
        TempoMinimum = 122, TempoMaximum = 142, Humanize = 0.008f, TonicLow = 47, TonicHigh = 55,
        ExtensionChance = 1f, TritoneSubstitutionChance = 0.15f,
        Progressions =
        [
            new ProgressionTemplate(MusicalMode.Ionian, "Imaj7 | % | II7 | % | ii7 | bII7 | Imaj7 | %"),
            new ProgressionTemplate(MusicalMode.Ionian, "Imaj7 | vi7 | ii7 | V7"),
            new ProgressionTemplate(MusicalMode.Dorian, "i7 | IV7 | i7 | IV7"),
            new ProgressionTemplate(MusicalMode.Ionian, "ii7 | V7 | Imaj7 | IVmaj7")
        ],
        Forms =
        [
            [
                Section(Intro, 4, 0.35f, Chords | Drums),
                Section(Verse, 8, 0.55f, Chords | Bass | Drums | Lead),
                Section(Chorus, 8, 0.7f, Chords | Bass | Drums | Lead | Pad, B),
                Section(Solo, 8, 0.65f, Chords | Bass | Drums | Lead, C) with { Solo = true },
                Section(Verse, 8, 0.6f, Chords | Bass | Drums | Lead),
                Section(Outro, 4, 0.35f, Chords | Drums)
            ]
        ],
        Chords = [NylonGuitar],
        CompingPatterns = ["B..X..X.5...X..X / B.X...X.5..X..X.", "B.X.X..X5..X..X.", "B..X..X.5..X.X.."],
        Strum = 0.006f, ChordLow = 0, ChordHigh = 16, Bass = [UprightBass],
        BassPatterns = ["R-.5R-.5", "R--5R--5"], Pad = [Strings], Lead = [Flute, Voice, Saxophone],
        Melody = new MelodySettings
        {
            Hooks =
            [
                "3' - . 3' . 2' 3' - . 2' - . 1' - . . | 7 - . 7 . 6 7 - - - - . . . . .",
                "5 5 . 5 . 5 5 - . 6 . 5 - - . . | 4 4 . 4 . 4 4 - . 5 . 4 - - . .",
                ". . 7 - . 1' . 7 - . 5 - - - . . | . . 6 - . 7 . 6 - . 3 - - - . ."
            ],
            RangeLow = 12, RangeHigh = 29, Legato = 0.9f, Slides = 0.15f
        },
        Kit = DrumKits.Latin, Fill = DrumFillKind.None,
        Grooves =
        [
            new Groove(0f, "R:X..X..X...X..X..|Z:XxxxXxxxXxxxXxxx|K:X..xX..xX..xX..x"),
            new Groove(0.6f,
                "R:X..X..X...X..X..|Z:XxxxXxxxXxxxXxxx|K:X..xX..xX..xX..x / R:..X..X..X..X..X.|" +
                "Z:XxxxXxxxXxxxXxxx|K:X..xX..xX..xX..x")
        ],
        ReverbRoom = 0.55f, ReverbReturn = 0.2f, DelayReturn = 0f, MasterTrimDecibels = 2f
    };

    /// <summary>
    ///     Salsa: a piano montuno in octaves, a tumbao bass that anticipates every downbeat, congas, timbales,
    ///     cowbell and clave locked together, and trumpets shouting back at the singer.
    /// </summary>
    public static readonly MusicStyle Salsa = new()
    {
        TempoMinimum = 170, TempoMaximum = 200, Humanize = 0.004f, TonicLow = 46, TonicHigh = 54,
        Progressions =
        [
            new ProgressionTemplate(MusicalMode.Ionian, "I | IV | V7 | IV"),
            new ProgressionTemplate(MusicalMode.HarmonicMinor, "i | iv | V7 | i"),
            new ProgressionTemplate(MusicalMode.Ionian, "ii7 | V7 | I | %"),
            new ProgressionTemplate(MusicalMode.Aeolian, "i | bVII | bVI | V7")
        ],
        Forms =
        [
            [
                Section(Intro, 4, 0.6f, Drums | Chords),
                Section(Verse, 8, 0.7f, Drums | Bass | Chords | Lead),
                Section(Chorus, 8, 0.9f, Drums | Bass | Chords | Lead | Arpeggio, B) with { Crash = true, Fill = true },
                Section(Solo, 8, 0.85f, Drums | Bass | Chords | Lead, C) with { Solo = true },
                Section(Chorus, 8, 1f, Drums | Bass | Chords | Lead | Arpeggio, B) with { Crash = true },
                Section(Outro, 4, 0.6f, Drums | Bass | Chords)
            ]
        ],
        Chords = [DancePiano],
        CompingPatterns =
        [
            "X.3X.X3X.X3X.X3. / X3.X3.X.3X.X3.X.", "X.X.3X.3X.3X.3X. / .3X.3X.3X.3X.3X.", "X.13.31X.13.31X."
        ],
        ChordLow = 0, ChordHigh = 17, Bass = [UprightBass],
        BassPatterns = ["R.....5.....O... / ......5.....R...", "......5.....R..."], Lead = [Trumpet, Trombone],
        Melody = new MelodySettings
        {
            Hooks =
            [
                "5 . . 5 . 6 5 . . 3 . . 5 - - . | . . . . 5 . 6 . 1' . 6 . 5 - . .",
                "1' 1' . 1' . 1' . . 7 . 6 . 5 . . . | 6 6 . 6 . 6 . . 5 . 4 . 3 . . .",
                ". . 1' . . 2' . . 3' . 2' . 1' - . . | . . 7 . . 1' . . 2' . 1' . 7 - . ."
            ],
            Licks =
            [
                "1' 7 6 5 6 7 1' . . 5 . 6 . 1' . . | 2' 1' 7 1' 2' . 3' . . 2' . 1' - - . .",
                "5' . . 5' . . 5' . 3' . 1' . 5 . . . | 6 . 1' . 2' . 3' . 2' 1' 7 6 5 - . ."
            ],
            RangeLow = 12, RangeHigh = 30, Legato = 0.65f, CallAndResponse = 0.6f, HarmonySteps = [-2]
        },
        Arpeggio = [Marimba], ArpeggioMode = ArpeggioMode.UpDown, Kit = DrumKits.Latin,
        Fill = DrumFillKind.TomRun,
        FillPatterns =
        [
            "U:X.X.X.XXX.XXXXXX|K:X...............", "U:..XX..XX........|M:........XX.XX.X.|W:X...X..........."
        ],
        Grooves =
        [
            new Groove(0f, "V:X..X..X...X.X...|G:x.x.X.xxx.x.X.XX|Z:X.xxX.xxX.xxX.xx"),
            new Groove(0.6f,
                "V:X..X..X...X.X...|G:x.x.X.xxx.x.X.XX|N:............x.X.|W:X...X.x.X...X.x.|" +
                "B:X.xxX.xxX.xxX.xx|K:......x.......x. / V:....X...X.......|G:x.x.X.xxx.x.X.XX|" +
                "N:............x.X.|W:X...X.x.X...X.x.|B:X.xxX.xxX.xxX.xx|K:......x.......x.")
        ],
        ReverbRoom = 0.5f, ReverbReturn = 0.18f, DelayReturn = 0f, Ending = EndingKind.Stinger
    };

    /// <summary>
    ///     Argentine tango: a bandoneon snapping between sharp marcato quarters and long sighs, a violin
    ///     sliding into its notes, piano and double bass in dramatic minor, and no drummer.
    /// </summary>
    public static readonly MusicStyle Tango = new()
    {
        TempoMinimum = 116, TempoMaximum = 130, Humanize = 0.006f, TonicLow = 45, TonicHigh = 53,
        Progressions =
        [
            new ProgressionTemplate(MusicalMode.HarmonicMinor, "i | iv | V7 | i"),
            new ProgressionTemplate(MusicalMode.HarmonicMinor, "i | bVI | V7 | %"),
            new ProgressionTemplate(MusicalMode.HarmonicMinor, "i | iv | bVII | bIII | bVI | iiø7 | V7 | i"),
            new ProgressionTemplate(MusicalMode.HarmonicMinor, "iv | V7 | i | %")
        ],
        Forms =
        [
            [
                Section(Intro, 4, 0.6f, Chords | Bass),
                Section(Verse, 8, 0.75f, Chords | Bass | Lead),
                Section(Chorus, 8, 0.95f, Chords | Bass | Lead | Pad, B),
                Section(Bridge, 8, 0.55f, Chords | Lead | Pad, C),
                Section(Verse, 8, 0.8f, Chords | Bass | Lead),
                Section(Chorus, 8, 1f, Chords | Bass | Lead | Pad, B),
                Section(Outro, 2, 0.8f, Chords | Bass)
            ]
        ],
        Chords = [GrandPiano, StringsStaccato],
        CompingPatterns = ["X...X...X...X.x.", "X.....X.X...X...", "X...X...X...XxXx / X.....X.X......."],
        ChordLow = 0, ChordHigh = 17, ChordMaximumNotes = 4, Bass = [RoundUprightBass],
        BassPatterns = ["R...5...R...5.R.", "R.....R.5...R...", "R...R...R...R.7."], Pad = [Strings],
        Lead = [Bandoneon, Fiddle],
        Melody = new MelodySettings
        {
            Hooks =
            [
                "5 - 5 5 1' - 7 6 | 5 . #4 . 5 - - .", "1' . 7 1' 2' . 1' 7 | 6 . 5 6 7 - - .",
                ". 5 6 7 1' . 1' . | . 3' 2' 1' 7 . 5 .", "3' - - 2' 1' 7 1' 6 | 5 - - . . 5 6 7"
            ],
            RangeLow = 12, RangeHigh = 30, Legato = 0.72f, Ornaments = 0.25f, Slides = 0.3f
        },
        Kit = null, ReverbRoom = 0.6f, ReverbReturn = 0.22f, DelayReturn = 0f, Ending = EndingKind.Stinger,
        MasterTrimDecibels = 2f
    };

    /// <summary>
    ///     Flamenco: a nylon guitar attacking with rasgueado strums and lightning scale runs over the
    ///     Andalusian descent, palmas clapping the accents of the compas, a cajon and a wailing voice.
    /// </summary>
    public static readonly MusicStyle Flamenco = new()
    {
        TempoMinimum = 100, TempoMaximum = 124, Humanize = 0.008f, TonicLow = 47, TonicHigh = 55,
        Progressions =
        [
            new ProgressionTemplate(MusicalMode.PhrygianDominant, "iv | bIII | bII | I"),
            new ProgressionTemplate(MusicalMode.PhrygianDominant, "I | bII | bIII | bII"),
            new ProgressionTemplate(MusicalMode.PhrygianDominant, "iv | bIII | bII | I | iv | bIII | bII | I")
        ],
        Forms =
        [
            [
                Section(Intro, 4, 0.45f, Chords),
                Section(Verse, 8, 0.65f, Chords | Lead | Drums | Bass),
                Section(Chorus, 8, 0.85f, Chords | Lead | Drums | Bass, B) with { Fill = true },
                Section(Solo, 8, 0.9f, Chords | Lead | Drums | Bass, C) with { Solo = true },
                Section(Chorus, 8, 1f, Chords | Lead | Drums | Bass, B) with { Fill = true },
                Section(Outro, 4, 0.45f, Chords)
            ]
        ],
        Chords = [NylonGuitar],
        CompingPatterns = ["XxxxX..xX..xX.X.", "X..X..X.X.X.xxxx / Xxxx..X...X.X...", "X...X.xxX...XxxX"],
        Strum = 0.014f, ChordLow = -2, ChordHigh = 16, Bass = [UprightBass],
        BassPatterns = ["R.......R.......", "R...R...5...R..."], Lead = [NylonGuitar],
        Melody = new MelodySettings
        {
            Hooks =
            [
                "1 . 2 1 . 7, 1 . 2 . 4 3 2 - 1 - | . . 1 2 3 2 1 2 1 - - - . . . .",
                "5 5 5 5 4 4 4 4 3 3 3 3 2 2 2 2 | 1 2 3 2 1 - 1 - . . . . . . . .",
                "4 - 3 4 5 4 3 2 3 - 2 3 4 3 2 1 | 2 - 1 2 3 2 1 - 1 - - - . . . ."
            ],
            Licks =
            [
                "1 2 3 4 5 4 3 2 3 4 5 6 5 4 3 2 | 4 3 2 1 3 2 1 7, 1 - - - . . . .",
                "1' 7 6 5 7 6 5 4 6 5 4 3 5 4 3 2 | 3 2 1 2 3 2 1 - 1 - . . . . . .",
                "5 1' 5 1' 5 2' 5 2' 5 3' 5 3' 5 2' 5 1' | 4 7 4 7 3 6 3 6 2 5 2 4 1 - . ."
            ],
            RangeLow = 12, RangeHigh = 29, Legato = 0.85f, Ornaments = 0.45f, Slides = 0.15f
        },
        Kit = DrumKits.Latin, Fill = DrumFillKind.None,
        Grooves =
        [
            new Groove(0f, "C:....x.....x.x..."),
            new Groove(0.8f, "C:..X..X..X.X.X...|B:X..x..x..x.x.x..")
        ],
        ReverbRoom = 0.55f, ReverbReturn = 0.2f, DelayReturn = 0f, Ending = EndingKind.Stinger,
        MasterTrimDecibels = 2f
    };
}
