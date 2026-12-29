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

/// <summary>Broken beats and heavy sub: drum and bass, jungle and dubstep.</summary>
public static class BreakbeatStyles
{
    /// <summary>
    ///     Liquid drum and bass: a fast, sharp two-step break with ghost snares, a long gliding sub, lush
    ///     seventh chords and a soulful voice drifting above.
    /// </summary>
    public static readonly MusicStyle DrumAndBass = new()
    {
        TempoMinimum = 170, TempoMaximum = 176, Humanize = 0f, TonicLow = 48, TonicHigh = 55,
        ExtensionChance = 0.9f,
        Progressions =
        [
            new ProgressionTemplate(MusicalMode.Aeolian, "i9 | % | bVImaj7 | % | bIIImaj7 | % | bVII | %"),
            new ProgressionTemplate(MusicalMode.Ionian, "vi9 | % | IVmaj7 | % | Imaj7 | % | V | %"),
            new ProgressionTemplate(MusicalMode.Ionian, "ii9 | % | V9 | % | Imaj9 | % | vi9 | %"),
            new ProgressionTemplate(MusicalMode.Dorian, "i9 | % | IV9 | % | i9 | % | bVIImaj7 | %")
        ],
        Forms =
        [
            [
                Section(Intro, 8, 0.3f, Pad | Chords | Drums),
                Section(Build, 8, 0.55f, Pad | Chords | Drums | Lead) with { Riser = true },
                Section(Drop, 16, 1f, Drums | Bass | Chords | Pad | Lead) with { Crash = true, Fill = true },
                Section(Breakdown, 8, 0.35f, Pad | Chords | Lead, B),
                Section(Build, 8, 0.6f, Pad | Chords | Drums | Arpeggio, B) with { Riser = true },
                Section(Drop, 16, 1f, Drums | Bass | Chords | Pad | Lead | Arpeggio) with { Crash = true },
                Section(Outro, 8, 0.3f, Pad | Chords | Drums)
            ]
        ],
        Chords = [ElectricPiano], CompingPatterns = ["X-------x-------", "X-----X-----x---", "X---------------"],
        Bass = [SubBass],
        BassPatterns =
        [
            "R-----R---R----- / R-----R-5---7---", "R---------R-R--- / R---------5-O---",
            "R--R--R---5----- / R--R--R---7-O---"
        ],
        Pad = [], Lead = [Voice, Saxophone, Vibes],
        Melody = new MelodySettings
        {
            Hooks =
            [
                "5 - - - - - 3 - - - 1 - - - . . | . . . . 5 - 6 - 5 - - - . . . .",
                "1' - - 7 - - 5 - - - - - . . . . | 6 - - 5 - - 3 - - - - - . . . .",
                ". . 3 - 5 - 7 - - - 5 - - - . . | . . 3 - 5 - 6 - - - - - . . . ."
            ],
            RangeLow = 12, RangeHigh = 28, Legato = 0.9f, Slides = 0.2f
        },
        Arpeggio = [PluckSynth, Kalimba], ArpeggioMode = ArpeggioMode.Pattern,
        ArpeggioPatterns = ["0 1 2 3", "0 2 1 3"], Kit = DrumKits.Breakbeat, Fill = DrumFillKind.SnareRoll,
        FillPatterns =
        [
            "K:X.X.......X.X...|S:....X..x.xxxX.xx|H:x.x.x.x.........", "K:X.X.......X.....|S:....X..xXx.xX.X."
        ],
        Grooves =
        [
            new Groove(0f, "K:X.........X.....|H:x.x.x.x.x.x.x.x."),
            new Groove(0.5f, "K:X.........X.....|S:....X.......X...|H:x.x.x.x.x.x.x.x."),
            new Groove(0.9f,
                "K:X.X.......X.....|S:....X..x.x..X..x|H:x.x.x.x.x.x.x.x. / K:X.X.......XX....|" +
                "S:....X..x.x..X.x.|H:x.x.x.x.x.x.x.x.|O:..............x. / K:X.X.......X.....|" +
                "S:....X..x.x..X..x|H:x.x.x.x.x.x.x.x. / K:X.X..X....X..X..|S:....X..x.x..X.xx|" +
                "H:x.x.x.x.x.x.x.x.")
        ],
        Sidechain = 0.25f, FilterSweeps = true, ReverbRoom = 0.75f, ReverbReturn = 0.24f, DelayBeats = 0.75f,
        DelayFeedback = 0.4f, DelayReturn = 0.25f, Ending = EndingKind.Echo
    };

    /// <summary>
    ///     Neurofunk: the dark, technical side, with a snarling reese riff doing the talking and almost no
    ///     harmony.
    /// </summary>
    public static readonly MusicStyle Neurofunk = DrumAndBass with
    {
        TonicLow = 45, TonicHigh = 51, ExtensionChance = 0f,
        Progressions =
        [
            new ProgressionTemplate(MusicalMode.Aeolian, "i | % | % | %"),
            new ProgressionTemplate(MusicalMode.Phrygian, "i | % | bII | %"),
            new ProgressionTemplate(MusicalMode.Aeolian, "i | % | bVI | bVII")
        ],
        Forms =
        [
            [
                Section(Intro, 8, 0.3f, Pad | Drums | Texture),
                Section(Build, 8, 0.55f, Pad | Drums | Chords) with { Riser = true },
                Section(Drop, 16, 1f, Drums | Bass | Chords) with { Crash = true, Fill = true },
                Section(Breakdown, 8, 0.35f, Pad | Texture, B),
                Section(Build, 8, 0.6f, Pad | Drums | Chords, B) with { Riser = true },
                Section(Drop, 16, 1f, Drums | Bass | Chords, B) with { Crash = true },
                Section(Outro, 8, 0.3f, Pad | Drums)
            ]
        ],
        Chords = [DubStab], CompingPatterns = ["............x...", "......x.........", "X..............."],
        Bass = [ReeseBass, WobbleBass],
        BassPatterns =
        [
            "R--R--.OR---3-R- / R--R--.OR---7-O-", "R-.R-.R-..RO7-5- / R-.R-.R-..3-2-R-",
            "R---..O-R-..7-5- / R---..O-R-3-2-R-"
        ],
        WobblePatterns = ["2142", "1214", "4212"], Pad = [DarkPad], Lead = [], Arpeggio = []
    };

    /// <summary>
    ///     Jungle: chopped amen breaks that never repeat a bar, a deep dub reggae bass at half speed, ragga
    ///     stabs and rave echoes.
    /// </summary>
    public static readonly MusicStyle Jungle = DrumAndBass with
    {
        TempoMinimum = 160, TempoMaximum = 168, TonicLow = 45, TonicHigh = 52, ExtensionChance = 0.2f,
        Progressions =
        [
            new ProgressionTemplate(MusicalMode.Aeolian, "i | % | bVII | %"),
            new ProgressionTemplate(MusicalMode.Aeolian, "i | % | % | %"),
            new ProgressionTemplate(MusicalMode.Dorian, "i7 | % | IV7 | %"),
            new ProgressionTemplate(MusicalMode.Aeolian, "i | bVI | i | bVII")
        ],
        Forms =
        [
            [
                Section(Intro, 8, 0.4f, Drums | Pad),
                Section(Verse, 16, 0.9f, Drums | Bass) with { Crash = true, Fill = true },
                Section(Drop, 16, 1f, Drums | Bass | Chords | Lead, B) with { Crash = true, Fill = true },
                Section(Breakdown, 8, 0.35f, Pad | Chords | Lead),
                Section(Build, 4, 0.6f, Drums | Pad | Chords) with { Riser = true },
                Section(Drop, 16, 1f, Drums | Bass | Chords | Lead, B) with { Crash = true },
                Section(Outro, 8, 0.4f, Drums | Pad)
            ]
        ],
        Chords = [DubStab, SkankGuitar],
        CompingPatterns = ["....X.......X...", "....X..x........ / ..X...X.....X...", "......X..X......"],
        Bass = [SubBass],
        BassPatterns =
        [
            "R-----..R---5--- / R-----..3---5---", "R---R---..5---3- / R---R---........",
            "R-------....O-7- / 5-------....R---"
        ],
        Lead = [Voice, Melodica], Kit = DrumKits.Studio,
        FillPatterns =
        [
            "K:X.X.......X.....|S:....X..xxxxxX.X.", "K:X..X..X..X......|S:.x..x..x..x.XxXx"
        ],
        Grooves =
        [
            new Groove(0f, "K:X.X.......XX....|S:....X..x.x..X..x|Y:x.x.x.x.x.x.x.x."),
            new Groove(0.85f,
                "K:X.X.......XX....|S:....X..x.x..X..x|Y:x.x.x.x.x.x.x.x. / K:X.X.......X.....|" +
                "S:....X..x.x....X.|Y:x.x.x.x.x.x.x.x. / K:..X...X...XX....|S:x..xX..x.x..X..x|" +
                "Y:x.x.x.x.x.x.x.x. / K:X.X.......X.....|S:....X..x.xx.x.XX|Y:x.x.x.x...x.....|" +
                "O:..........X.....")
        ],
        DrumDelay = 0.05f, DelayFeedback = 0.5f, DelayReturn = 0.35f
    };

    /// <summary>
    ///     Dubstep: half-time drums at 140, a growling wobble bass whose filter opens and closes in time with
    ///     the beat     (twice as fast at the end of every phrase), dark pads and a bell motif in the
    ///     breakdowns.
    /// </summary>
    public static readonly MusicStyle Dubstep = new()
    {
        TempoMinimum = 138, TempoMaximum = 142, Humanize = 0f, TonicLow = 45, TonicHigh = 51,
        Progressions =
        [
            new ProgressionTemplate(MusicalMode.Aeolian, "i | % | bVI | bVII"),
            new ProgressionTemplate(MusicalMode.Phrygian, "i | % | bII | %"),
            new ProgressionTemplate(MusicalMode.Aeolian, "i | bVI | iv | bVII"),
            new ProgressionTemplate(MusicalMode.HarmonicMinor, "i | % | bVI | V")
        ],
        Forms =
        [
            [
                Section(Intro, 8, 0.3f, Pad | Lead | Texture),
                Section(Build, 8, 0.6f, Drums | Pad | Lead) with { Riser = true },
                Section(Drop, 16, 1f, Drums | Bass | Chords) with { Crash = true, Fill = true },
                Section(Breakdown, 8, 0.3f, Pad | Lead | Arpeggio, B),
                Section(Build, 8, 0.65f, Drums | Pad | Arpeggio, B) with { Riser = true },
                Section(Drop, 16, 1f, Drums | Bass | Chords | Lead) with { Crash = true },
                Section(Outro, 8, 0.3f, Pad | Texture)
            ]
        ],
        Chords = [DubStab], CompingPatterns = ["X...........x...", "............X..."], ChordMaximumNotes = 3,
        Bass = [WobbleBass],
        BassPatterns =
        [
            "R---------------", "R-----R-R------- / R-------O---R---", "R-------R---R---",
            "R---..R-R---..R- / R-------3---2---"
        ],
        WobblePatterns = ["12343322", "22361123", "11243364", "13236622"], Pad = [DarkPad], Lead = [Bell, Voice],
        Melody = new MelodySettings
        {
            Hooks =
            [
                "1' - - - 7 - 5 - | 6 - - - 5 - - -", "5 - - 4 3 - 2 - | 1 - - - - - . .",
                "3 - - 1 5 - - - | 4 - 3 - 2 - - -", ". 5 6 5 3 - - - | . 5 6 5 1' - - -"
            ],
            RangeLow = 12, RangeHigh = 27, Legato = 0.88f
        },
        Arpeggio = [Bell], ArpeggioMode = ArpeggioMode.UpDown, ArpeggioStepTicks = 6, Kit = DrumKits.Trap,
        Fill = DrumFillKind.SnareRoll,
        Grooves =
        [
            new Groove(0f, "K:X...............|S:........X.......|H:x...x...x...x..."),
            new Groove(0.8f,
                "K:X.....X.........|S:........X.......|C:........X.......|H:x.x.x.xxx.x.x.x.|" +
                "O:..............x. / K:X..X......X.....|S:........X......o|C:........X.......|" +
                "H:x.x.xxx.x.x.x.xx")
        ],
        Sidechain = 0.35f, FilterSweeps = true, ReverbRoom = 0.8f, ReverbReturn = 0.25f, DelayBeats = 0.75f,
        DelayFeedback = 0.4f, DelayReturn = 0.25f, Ending = EndingKind.Echo
    };
}
