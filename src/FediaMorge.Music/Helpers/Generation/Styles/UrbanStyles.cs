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

/// <summary>The street and the car: trap, drill, phonk and boom bap.</summary>
public static class UrbanStyles
{
    /// <summary>
    ///     Trap: long sliding 808s, a clap on three, hats that stutter into rolls and triplets, and a cold
    ///     minor-key bell or piano loop that never leaves.
    /// </summary>
    public static readonly MusicStyle Trap = new()
    {
        TempoMinimum = 132, TempoMaximum = 146, Humanize = 0f, TonicLow = 45, TonicHigh = 52,
        Progressions =
        [
            new ProgressionTemplate(MusicalMode.Aeolian, "i | % | bVI | %"),
            new ProgressionTemplate(MusicalMode.HarmonicMinor, "i | % | V | %"),
            new ProgressionTemplate(MusicalMode.Phrygian, "i | % | bII | %"),
            new ProgressionTemplate(MusicalMode.Aeolian, "i | bVI | i | V")
        ],
        Forms =
        [
            [
                Section(Intro, 4, 0.3f, Lead | Pad),
                Section(Verse, 8, 0.7f, Drums | Bass | Lead | Pad) with { Fill = true },
                Section(Chorus, 8, 0.95f, Drums | Bass | Lead | Pad | Arpeggio, B) with { Crash = true, Fill = true },
                Section(Verse, 8, 0.75f, Drums | Bass | Lead) with { Fill = true },
                Section(Breakdown, 4, 0.35f, Lead | Pad, B),
                Section(Chorus, 8, 1f, Drums | Bass | Lead | Pad | Arpeggio, B) with { Crash = true },
                Section(Outro, 4, 0.3f, Lead | Pad)
            ]
        ],
        Bass = [Bass808], BassLow = 26,
        BassPatterns =
        [
            "R-----..R---U--- / R-----....R-3-5-", "R--...R-----..R- / R--...R---5-U---",
            "R---------R-R-.. / R-----R-----3-2-"
        ],
        Pad = [], Lead = [Bell, Pizzicato, FeltPiano, BreathyFlute],
        Melody = new MelodySettings
        {
            Hooks =
            [
                "5 . 5 . 3 . 5 . 6 . 5 . 3 . . . | 5 . 5 . 3 . 2 . 1 . . . . . . .",
                "1' . 7 1' . 5 . . 1' . 7 1' . 6 . . | 1' . 7 1' . 5 . . 4 . 3 . 2 . . .",
                "1 5 3 5 1 5 3 5 1 6 3 6 1 6 3 6 | 7, 5 2 5 7, 5 2 5 1 4 3 2 1 . . .",
                "5 - - . 6 - 5 . 3 - - . 2 - - . | 1 - - . 2 - 3 . 2 - - - . . . ."
            ],
            RangeLow = 12, RangeHigh = 27, Legato = 0.7f
        },
        Arpeggio = [], ArpeggioMode = ArpeggioMode.None, ArpeggioStepTicks = 6,
        ArpeggioPatterns = ["0 2 1 2", "0 1 2 1 0 2"], Kit = DrumKits.Trap, Fill = DrumFillKind.None,
        FillPatterns =
        [
            "K:X.....X.........|C:........X.......|S:............xxXX", "C:........X...X.XX|H:XXXXXXXXXXXXXXXX"
        ],
        Grooves =
        [
            new Groove(0f, "K:X.........X.....|C:........X.......|H:x.x.x.x.x.x.x.x."),
            new Groove(0.6f,
                "K:X.....X...X.....|C:........X.......|H:X...X...X...X...X...X...XXXXXXX.X...X...X.X.X.X. / " +
                "K:X.....X.......x.|C:........X.......|H:X...X...X...X...X.X.X.X.X...X...X...X...XXXXXXXX"),
            new Groove(0.9f,
                "K:X.....X...X..x..|C:........X.......|S:........X.......|" +
                "H:X...X...XXXXXXX.X...X...X...X...X...X...X...X.X.|O:......X......... / K:X..X..X...X.....|" +
                "C:........X......x|S:........X.......|H:X...X...X...X...X.X.X.X.X...X...XXXXXX..X...X...|" +
                "O:..............X.")
        ],
        Sidechain = 0.2f, ReverbRoom = 0.7f, ReverbReturn = 0.22f, DelayBeats = 0.75f, DelayFeedback = 0.35f,
        DelayReturn = 0.2f, Ending = EndingKind.Echo
    };

    /// <summary>
    ///     Drill: an 808 that glides up and down between notes, a hat pattern counted in threes, a snare that
    ///     drags to the end of every second bar and sinister strings or piano.
    /// </summary>
    public static readonly MusicStyle Drill = new()
    {
        TempoMinimum = 140, TempoMaximum = 146, Humanize = 0f, TonicLow = 45, TonicHigh = 51,
        Progressions =
        [
            new ProgressionTemplate(MusicalMode.Aeolian, "i | % | bVI | %"),
            new ProgressionTemplate(MusicalMode.HarmonicMinor, "i | % | V | %"),
            new ProgressionTemplate(MusicalMode.Phrygian, "i | bII | i | bII"),
            new ProgressionTemplate(MusicalMode.Aeolian, "i | % | iv | V")
        ],
        Forms =
        [
            [
                Section(Intro, 4, 0.35f, Lead | Pad),
                Section(Verse, 16, 0.8f, Drums | Bass | Lead | Pad) with { Fill = true },
                Section(Chorus, 8, 0.95f, Drums | Bass | Lead | Pad | Chords, B)
                    with
                    {
                        Crash = true, Fill = true
                    },
                Section(Verse, 16, 0.85f, Drums | Bass | Lead | Pad) with { Fill = true },
                Section(Breakdown, 4, 0.35f, Lead | Pad),
                Section(Chorus, 8, 1f, Drums | Bass | Lead | Pad | Chords, B) with { Crash = true },
                Section(Outro, 4, 0.3f, Lead | Pad)
            ]
        ],
        Chords = [GrandPiano, StringsStaccato, Pizzicato],
        CompingPatterns = ["X..X..X...X..X..", "X.....X..X......"], ChordLow = 5, ChordHigh = 24,
        Bass = [Bass808, DistortedSub], BassLow = 26,
        BassPatterns =
        [
            "R--...U-..R--5-. / U-..R---..O--7--", "R-----R-..3--2-. / R---..O---U---5-",
            "R---..R--.5---O- / R---..3---2---U-"
        ],
        Pad = [], Lead = [FeltPiano, Voice],
        Melody = new MelodySettings
        {
            Hooks =
            [
                "1' . . 7 . . 5 . . 6 . . 5 . . . | 1' . . 7 . . 5 . . 3 . . 2 . . .",
                "5 . . 5 6 . 5 . . 3 . . 2 - - . | 5 . . 5 6 . 5 . . 1' . . 7 - - .",
                "3' . 2' . 1' . . 7 . . 1' . 5 . . . | 3' . 2' . 1' . . 6 . . 5 . . . . .",
                "1 . 3 . 5 . 1' . 7 . 5 . 3 . 2 . | 1 . 3 . 6 . 5 . . . 3 . 2 . . ."
            ],
            RangeLow = 12, RangeHigh = 29, Legato = 0.8f
        },
        Kit = DrumKits.Trap, FillPatterns = ["K:X...............|S:......X...X.X.XX|H:X..X..X........."],
        Grooves =
        [
            new Groove(0f, "S:......X.........|H:x..x..x...x..x.. / S:....X...........|H:x..x..x...x..x.."),
            new Groove(0.6f,
                "K:X.........x.....|S:......X.......X.|H:X..X..X...X..X..|R:...x.....x.....x / " +
                "K:X..x......X.....|S:......X.........|H:X..X..X.X.X.XXX.|C:............X...")
        ],
        DrumReverb = 0.12f, ReverbRoom = 0.8f, ReverbReturn = 0.2f, DelayBeats = 0.75f, DelayFeedback = 0.3f,
        DelayReturn = 0.14f, Ending = EndingKind.Echo
    };

    /// <summary>
    ///     Drift phonk: a distorted 808 cowbell hammering out the tune, a blown-out sub locked to the kick, a
    ///     relentless clap and a car that is clearly sideways.
    /// </summary>
    public static readonly MusicStyle Phonk = new()
    {
        TempoMinimum = 140, TempoMaximum = 164, Humanize = 0f, TonicLow = 45, TonicHigh = 51,
        Progressions =
        [
            new ProgressionTemplate(MusicalMode.Phrygian, "i | % | bII | %"),
            new ProgressionTemplate(MusicalMode.Aeolian, "i | % | % | bVII"),
            new ProgressionTemplate(MusicalMode.Aeolian, "i | % | bVI | bVII"),
            new ProgressionTemplate(MusicalMode.Phrygian, "i | i | bII | bVII")
        ],
        Forms =
        [
            [
                Section(Intro, 8, 0.4f, Lead | Pad),
                Section(Build, 4, 0.6f, Drums | Lead | Pad) with { Riser = true },
                Section(Drop, 16, 1f, Drums | Bass | Lead) with { Crash = true, Fill = true },
                Section(Breakdown, 8, 0.4f, Lead | Pad, B),
                Section(Build, 4, 0.65f, Drums | Lead | Pad, B) with { Riser = true },
                Section(Drop, 16, 1f, Drums | Bass | Lead | Pad, B) with { Crash = true, Fill = true },
                Section(Outro, 4, 0.5f, Drums | Lead)
            ]
        ],
        Bass = [DistortedSub], BassLow = 26,
        BassPatterns = ["R...R..R..R.R...", "R..R..R.R..R..O.", "RR..R..R..R.R.U."], Pad = [],
        Lead = [CowbellLead],
        Melody = new MelodySettings
        {
            Hooks =
            [
                "1 . 1 . 3 . 1 . . 7, . 1 . . 5, . | 1 . 1 . 3 . 4 . . 3 . 1 . . 7, .",
                "5 . 5 5 . 4 . 3 . . 4 . 3 . 1 . | 5 . 5 5 . 4 . 3 . . 1 . 7, . 1 .",
                "1' . . 1' . . 7 . 5 . . 7 . 5 4 . | 1' . . 1' . . 3' . 1' . . 7 . 5 4 .",
                "1 1 . 1 . 3 . 4 . 4 . 3 . 1 . . | 1 1 . 1 . 3 . 5 . 5 . 4 . 3 . ."
            ],
            RangeLow = 12, RangeHigh = 28, Legato = 0.8f
        },
        Kit = DrumKits.Memphis, FillPatterns = ["C:....X...X.X.XXXX|K:X...X...X......."],
        Grooves =
        [
            new Groove(0f, "K:X...X...X...X...|H:..x...x...x...x."),
            new Groove(0.6f,
                "K:X...X...X...X...|C:....X.......X...|O:..X...X...X...X.|H:xxxxxxxxxxxxxxxx / " +
                "K:X...X..XX...X.X.|C:....X.......X...|O:..X...X...X...X.|H:xxxxxxxxxxxxxxxx")
        ],
        Sidechain = 0.55f, ReverbRoom = 0.7f, ReverbReturn = 0.16f, DelayBeats = 0.75f, DelayFeedback = 0.3f,
        DelayReturn = 0.12f, Ending = EndingKind.Stinger
    };

    /// <summary>
    ///     Memphis phonk: the slow, dusty original, half-time and wrapped in tape hiss, with a jazzy minor loop
    ///     under the cowbell.
    /// </summary>
    public static readonly MusicStyle MemphisPhonk = Phonk with
    {
        TempoMinimum = 68, TempoMaximum = 78, Swing = 0.3f, SwingPairTicks = 6, Humanize = 0.004f,
        ExtensionChance = 0.6f,
        Forms =
        [
            [
                Section(Intro, 4, 0.4f, Chords | Pad | Texture),
                Section(Verse, 16, 0.8f, Drums | Bass | Chords | Lead | Texture) with { Fill = true },
                Section(Chorus, 8, 0.95f, Drums | Bass | Chords | Lead | Pad | Texture, B)
                    with
                    {
                        Crash = true, Fill = true
                    },
                Section(Verse, 8, 0.8f, Drums | Bass | Chords | Texture) with { Fill = true },
                Section(Chorus, 8, 1f, Drums | Bass | Chords | Lead | Pad | Texture, B),
                Section(Outro, 4, 0.4f, Chords | Pad | Texture)
            ]
        ],
        Chords = [ElectricPiano, FeltPiano], CompingPatterns = ["X-------X-------", "X-----X-..x-...."],
        Bass = [Bass808], BassPatterns = ["R-....R-..R-....", "R--R----..O-5---"],
        Grooves =
        [
            new Groove(0f, "K:X.......X.x.....|C:....X.......X...|H:x.x.x.x.x.x.x.x."),
            new Groove(0.6f, "K:X..x....X.x..x..|C:....X.......X...|H:x.xxx.x.x.x.xxxx|O:......x.........")
        ],
        LoFi = true, LoFiCutoff = 5200, Sidechain = 0.25f
    };

    /// <summary>
    ///     Nineties boom bap: a dusty, swung break with a fat dragging snare, an upright bass loop, a chopped
    ///     two-bar piano sample and a muted horn hook on the chorus.
    /// </summary>
    public static readonly MusicStyle BoomBap = new()
    {
        TempoMinimum = 86, TempoMaximum = 96, Swing = 0.42f, SwingPairTicks = 6, Humanize = 0.004f,
        SnareDelay = 0.014f, TonicLow = 45, TonicHigh = 53, ExtensionChance = 0.9f,
        Progressions =
        [
            new ProgressionTemplate(MusicalMode.Dorian, "i7 | % | IV9 | %"),
            new ProgressionTemplate(MusicalMode.Aeolian, "i9 | bVImaj7 | iv7 | V7"),
            new ProgressionTemplate(MusicalMode.Ionian, "ii9 | V9 | Imaj7 | vi7"),
            new ProgressionTemplate(MusicalMode.Aeolian, "i7 | iv7 | i7 | bVII7")
        ],
        Forms =
        [
            [
                Section(Intro, 4, 0.4f, Drums | Chords),
                Section(Verse, 16, 0.65f, Drums | Bass | Chords),
                Section(Chorus, 8, 0.85f, Drums | Bass | Chords | Lead | Pad, B) with { Fill = true },
                Section(Verse, 16, 0.7f, Drums | Bass | Chords | Lead),
                Section(Chorus, 8, 0.9f, Drums | Bass | Chords | Lead | Pad, B) with { Fill = true },
                Section(Outro, 4, 0.4f, Drums | Chords)
            ]
        ],
        Chords = [GrandPiano, Vibes, ElectricPiano],
        CompingPatterns =
        [
            "X--.x--.....X-.. / X--.x--...x-x-..", "X-----..1.2.3... / X-----..3.2.1...",
            "..X-..X-....x... / X-..x-......1.2."
        ],
        ChordLow = 0, ChordHigh = 16, Bass = [RoundUprightBass],
        BassPatterns =
        [
            "R..R....O.7.5... / R..R....3.4.5...", "R-....R.5.R..... / R-....R.7.5.3...", "R..5..R...O.7.5."
        ],
        Pad = [Strings], Lead = [MutedTrumpet, Saxophone, Flute],
        Melody = new MelodySettings
        {
            Hooks =
            [
                "5 . . 5 6 . 5 . 3 . . . . . . . | 5 . . 5 6 . 1' . 6 . 5 . . . . .",
                "1' - . 7 5 - . . . . 3 5 . 4 . . | 3 - . 1 - . . . . . . . . . . .",
                ". . 3 . 5 . 6 5 . 3 . . 1 - . . | . . 3 . 5 . 6 1' - - . . . . . ."
            ],
            RangeLow = 12, RangeHigh = 27, Legato = 0.8f, Slides = 0.2f, CallAndResponse = 0.4f
        },
        Kit = DrumKits.Breakbeat, Fill = DrumFillKind.None,
        FillPatterns =
        [
            "K:X.x.......X.....|S:....X....x.xX.XX", "K:X.......X.X.X.X.|S:....X..........."
        ],
        Grooves =
        [
            new Groove(0f, "K:X......xX.......|S:....X.......X...|H:X.x.X.x.X.x.X.x."),
            new Groove(0.6f,
                "K:X......x..X.....|S:....X..o....X..o|H:X.x.X.xxX.x.X.x. / K:X.x.....X.X.....|" +
                "S:....X..o.o..X...|H:X.x.X.x.X.x.X...|O:..............x.")
        ],
        LoFi = true, LoFiCutoff = 7500, ReverbRoom = 0.45f, ReverbReturn = 0.1f, DelayBeats = 0.5f,
        DelayFeedback = 0.25f, DelayReturn = 0.15f, Ending = EndingKind.Echo, MasterTrimDecibels = 1f
    };
}
